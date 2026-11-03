using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>一個連線／交易包含配號、17表、來源結果、row map、報告及選定批次。舊資料不刪除、不發布。</summary>
public sealed class SqlImportBatchStore(string connectionString, Func<string, CancellationToken, Task>? afterTable = null) : IImportBatchStore
{
    private static readonly string[] Targets = ["SYS_B_UNIVERSITY", "SYS_B_UNIVERSITY_DETAIL", "SYS_B_UNIVERSITY_AREA", "SYS_B_UNIT",
        "SYS_B_COLLEGE", "SYS_B_DEPARTMENT", "SYS_B_COLLEGE_GROUP", "SYS_B_DEP_DET", "SYS_B_TEACHER", "SYS_B_UNI_TEA", "SYS_B_COL_TEA", "SYS_B_DEP_TEA",
        "SYS_B_COLLEGE_WRONG", "SYS_B_DEPARTMENT_WRONG", "SYS_B_DEP_DET_WRONG", "SYS_B_TEACHER_WRONG", "SBR_IMPORT_ERROR"];
    private static void ValidateRequest(ImportCommitRequest request)
    {
        var scope = request.Scope;
        if (scope.BatchId.Length is < 1 or > 128 || scope.BatchId != scope.BatchId.Trim() || scope.BatchId.Any(char.IsControl) ||
            scope.Section is not ("first" or "second" or "third") || scope.Year < 0 || scope.Semester is not (1 or 2) ||
            request.Providers.Count == 0 || request.Providers.Any(p => p is not ("HEDB" or "TVEDB")) || request.Providers.Distinct().Count() != request.Providers.Count ||
            (request.ReplaceBatchId is not null && (request.ReplaceBatchId.Length is < 1 or > 128 || request.ReplaceBatchId != request.ReplaceBatchId.Trim() || request.ReplaceBatchId.Any(char.IsControl))) ||
            !IsHash(request.InputFingerprint) || !IsHash(request.RequestFingerprint)) throw new ArgumentException("InvalidCommitRequest");
    }
    private static bool IsHash(string hash) => hash.Length == 64 && hash.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public async Task<StoredImport?> FindAsync(ImportCommitRequest request, CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return await ReadAsync(connection, null, request, cancellationToken);
    }
    private static async Task<StoredImport?> ReadAsync(SqlConnection connection, SqlTransaction? transaction, ImportCommitRequest request, CancellationToken ct)
    {
        await SqlBatchLifecycleStore.EnsureNotRemovedAsync(connection,transaction,request.Scope.BatchId,ct);
        await using var query = new SqlCommand("SELECT REQUEST_FINGERPRINT,RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256 FROM dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID=@batch", connection, transaction);
        query.Parameters.Add("@batch", SqlDbType.NVarChar, 128).Value = request.Scope.BatchId;
        await using var reader = await query.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        if (reader.GetString(0) != request.RequestFingerprint) throw new ImportConflictException("BatchContentConflict");
        ImportCommitReceipt receipt;
        try
        {
            receipt = JsonSerializer.Deserialize<ImportCommitReceipt>(reader.GetString(1)) ?? throw new ImportCommitUnknownException();
            if (receipt.Scope != request.Scope || receipt.InputFingerprint != request.InputFingerprint || receipt.RequestFingerprint != request.RequestFingerprint)
                throw new ImportCommitUnknownException();
        }
        catch (JsonException) { throw new ImportCommitUnknownException(); }
        // A damaged archive cannot invalidate a durable commit. Publication checks the hash
        // and reports CommittedReportPending, rather than falsely claiming rollback.
        var archive = (byte[])reader.GetValue(2); var hash = reader.GetString(3);
        return new(receipt, archive, hash, true);
    }
    public async Task<StoredImport> CommitAsync(PreparedImport prepared, ImportCommitRequest request,
        Func<ImportCommitReceipt, IReadOnlyList<ImportRowMap>, CancellationToken, Task<byte[]>> buildReport,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);
        if (prepared.Package.Scope != request.Scope || prepared.Plan.Scope != request.Scope || prepared.Package.ContentFingerprint != request.InputFingerprint ||
            !prepared.Package.Origins.Values.Select(o => o.Provider).Distinct().Order().SequenceEqual(request.Providers.Order()))
            throw new ArgumentException("PreparedImportScopeMismatch");
        var plan = prepared.Plan;
        var storage = new ImportStorageContract();
        if (plan.Candidates.Any(c => !Targets.Contains(c.Table) || storage.Validate(c).Count != 0)) throw new ArgumentException("InvalidImportCandidate");
        var tokens = plan.Candidates.Select(c => c.Key).ToHashSet();
        if (plan.Candidates.Any(c => !Equals(c.Values.GetValueOrDefault(c.KeyColumn), c.Key)) ||
            tokens.Count != plan.Candidates.Count || plan.Candidates.SelectMany(c => c.Values.Values.OfType<CandidateKey>()).Any(k => !tokens.Contains(k)))
            throw new ArgumentException("InvalidCandidateReferences");
        if (plan.Dispositions.Select(d => d.SourceRowId).Distinct().Count() != prepared.Package.Origins.Count ||
            !plan.Dispositions.Select(d => d.SourceRowId).ToHashSet().SetEquals(prepared.Package.Origins.Keys)) throw new ArgumentException("InvalidSourceConservation");
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var commitAttempted = false;
        try
        {
            await using (var gate = new SqlCommand("""
                SET XACT_ABORT ON;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=N'Ulist.Import.Commit.v1',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=30000;
                IF @result < 0 THROW 51010,'ImportLockUnavailable',1;
                """, connection, transaction)) await gate.ExecuteNonQueryAsync(cancellationToken);
            var existing = await ReadAsync(connection, transaction, request, cancellationToken);
            if (existing is not null) { await transaction.RollbackAsync(cancellationToken); return existing; }
            await CheckSelectionAsync(connection, transaction, request, cancellationToken);
            var keys = await new SqlReportKeyAllocator().ReserveAsync(connection, transaction, plan.Candidates.Count, cancellationToken);
            var allocated = plan.Candidates.Select((c, i) => (c.Key, Value: keys[i])).ToDictionary(x => x.Key, x => x.Value);
            var map = plan.Candidates.Select(c => new ImportRowMap(c.SourceRowId, prepared.Package.Origins[c.SourceRowId].Provider,
                c.Table, c.KeyColumn, allocated[c.Key], c.Key.Token)).ToArray();
            var receipt = new ImportCommitReceipt(request.Scope, request.InputFingerprint, request.RequestFingerprint,
                DateTimeOffset.UtcNow.ToString("O"), prepared.Package.Origins.Count, plan.Issues.Count,
                plan.Candidates.GroupBy(c => c.Table).ToDictionary(g => g.Key, g => g.Count()),
                plan.Dispositions.GroupBy(d => d.Status).ToDictionary(g => g.Key, g => g.Count()),
                ImportCommitIdentity.Hash(prepared.References), ImportCommitIdentity.Hash(prepared.Campuses),
                Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(typeof(IPWeb.Ulist.Domain.Rules.TeacherImportQuality).Assembly.Location, cancellationToken))));
            var archive = await buildReport(receipt, Array.AsReadOnly(map), cancellationToken);
            var archiveHash = Convert.ToHexStringLower(SHA256.HashData(archive));
            await InsertBatchAsync(connection, transaction, receipt, archive, archiveHash, cancellationToken);
            foreach (var table in Targets)
            {
                var group = plan.Candidates.Where(c => c.Table == table).ToArray();
                if (group.Length == 0) continue;
                using var data = CandidateTable(table, group, allocated);
                await BulkAsync(connection, transaction, data, cancellationToken);
                if (afterTable is not null) await afterTable(table, cancellationToken);
            }
            await WriteTraceAsync(connection, transaction, prepared, map, cancellationToken);
            foreach (var provider in request.Providers)
            {
                await using var selection = ScopeCommand("""
                    DELETE dbo.ULIST_IMPORT_SELECTION WHERE [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section AND PROVIDER=@provider;
                    INSERT dbo.ULIST_IMPORT_SELECTION([YEAR],SEMESTER,SECTION,PROVIDER,BATCH_ID) VALUES(@year,@semester,@section,@provider,@batch);
                    """, connection, transaction, request, provider);
                await selection.ExecuteNonQueryAsync(cancellationToken);
            }
            commitAttempted = true;
            await transaction.CommitAsync(cancellationToken);
            return new(receipt, archive, archiveHash, false);
        }
        catch
        {
            if (transaction.Connection is not null)
                try { await transaction.RollbackAsync(CancellationToken.None); } catch (Exception e) when (e is SqlException or InvalidOperationException) { }
            if (commitAttempted)
            {
                // Lost acknowledgment is not proof of rollback. Reconnect and inspect the durable receipt.
                try
                {
                    var recovered = await FindAsync(request, CancellationToken.None);
                    if (recovered is not null) return recovered;
                }
                catch { throw new ImportCommitUnknownException(); }
            }
            throw;
        }
    }
    private static SqlCommand ScopeCommand(string sql, SqlConnection c, SqlTransaction t, ImportCommitRequest r, string provider)
    {
        var command = new SqlCommand(sql, c, t);
        command.Parameters.Add("@year", SqlDbType.Int).Value = r.Scope.Year;
        command.Parameters.Add("@semester", SqlDbType.Int).Value = r.Scope.Semester;
        command.Parameters.Add("@section", SqlDbType.VarChar, 6).Value = r.Scope.Section;
        command.Parameters.Add("@provider", SqlDbType.VarChar, 8).Value = provider;
        command.Parameters.Add("@batch", SqlDbType.NVarChar, 128).Value = r.Scope.BatchId;
        return command;
    }
    private static async Task CheckSelectionAsync(SqlConnection c, SqlTransaction t, ImportCommitRequest request, CancellationToken ct)
    {
        var found = false;
        foreach (var provider in request.Providers)
        {
            await using var command = ScopeCommand("SELECT BATCH_ID FROM dbo.ULIST_IMPORT_SELECTION WHERE [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section AND PROVIDER=@provider", c, t, request, provider);
            var current = (string?)await command.ExecuteScalarAsync(ct);
            if (current is null) continue;
            found = true;
            if (current != request.ReplaceBatchId) throw new ImportConflictException("ExplicitBatchReplacementRequired");
        }
        if (request.ReplaceBatchId is not null && !found) throw new ImportConflictException("ReplacementBatchNotSelected");
    }
    private static async Task InsertBatchAsync(SqlConnection c, SqlTransaction t, ImportCommitReceipt receipt, byte[] archive, string archiveHash, CancellationToken ct)
    {
        await using var command = new SqlCommand("""
            INSERT dbo.ULIST_IMPORT_BATCH(BATCH_ID,[YEAR],SEMESTER,SECTION,INPUT_FINGERPRINT,REQUEST_FINGERPRINT,RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256,COMMITTED_AT_UTC)
            VALUES(@batch,@year,@semester,@section,@input,@request,@receipt,@archive,@hash,@time)
            """, c, t) { CommandTimeout = 120 };
        command.Parameters.Add("@batch", SqlDbType.NVarChar, 128).Value = receipt.Scope.BatchId;
        command.Parameters.Add("@year", SqlDbType.Int).Value = receipt.Scope.Year;
        command.Parameters.Add("@semester", SqlDbType.Int).Value = receipt.Scope.Semester;
        command.Parameters.Add("@section", SqlDbType.VarChar, 6).Value = receipt.Scope.Section;
        command.Parameters.Add("@input", SqlDbType.Char, 64).Value = receipt.InputFingerprint;
        command.Parameters.Add("@request", SqlDbType.Char, 64).Value = receipt.RequestFingerprint;
        command.Parameters.Add("@receipt", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(receipt);
        command.Parameters.Add("@archive", SqlDbType.VarBinary, -1).Value = archive;
        command.Parameters.Add("@hash", SqlDbType.Char, 64).Value = archiveHash;
        command.Parameters.Add("@time", SqlDbType.DateTimeOffset).Value = DateTimeOffset.Parse(receipt.CommittedAtUtc, System.Globalization.CultureInfo.InvariantCulture);
        await command.ExecuteNonQueryAsync(ct);
    }
    private static DataTable CandidateTable(string table, DatabaseCandidate[] candidates, IReadOnlyDictionary<CandidateKey, string> keys)
    {
        var data = new DataTable(table);
        foreach (var column in candidates.SelectMany(c => c.Values.Keys).Distinct(StringComparer.Ordinal))
        {
            var sample = candidates.Select(c => c.Values.GetValueOrDefault(column)).FirstOrDefault(v => v is not null);
            data.Columns.Add(column, sample switch { int => typeof(int), decimal => typeof(decimal), _ => typeof(string) });
        }
        foreach (var candidate in candidates)
        {
            var row = data.NewRow();
            foreach (var (column, value) in candidate.Values) row[column] = value is CandidateKey key ? keys[key] : value ?? DBNull.Value;
            data.Rows.Add(row);
        }
        return data;
    }
    private static async Task BulkAsync(SqlConnection c, SqlTransaction t, DataTable data, CancellationToken ct)
    {
        using var bulk = new SqlBulkCopy(c, SqlBulkCopyOptions.KeepNulls | SqlBulkCopyOptions.CheckConstraints, t)
            { DestinationTableName = "dbo.[" + data.TableName + "]", BatchSize = 10000, BulkCopyTimeout = 120 };
        foreach (DataColumn column in data.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        await bulk.WriteToServerAsync(data, ct);
    }
    private static DataTable TraceTable(string name, params (string Name, Type Type)[] columns)
    {
        var table = new DataTable(name);
        foreach (var (column, type) in columns) table.Columns.Add(column, type);
        return table;
    }
    private static async Task WriteTraceAsync(SqlConnection c, SqlTransaction t, PreparedImport prepared, ImportRowMap[] map, CancellationToken ct)
    {
        var batch = prepared.Package.Scope.BatchId;
        using var mappings = TraceTable("ULIST_IMPORT_ROW_MAP", ("BATCH_ID", typeof(string)), ("SOURCE_ROW_ID", typeof(string)), ("PROVIDER", typeof(string)),
            ("TARGET_TABLE", typeof(string)), ("KEY_COLUMN", typeof(string)), ("TARGET_KEY", typeof(string)), ("TOKEN", typeof(string)));
        foreach (var row in map) mappings.Rows.Add(batch, row.SourceRowId, row.Provider, row.Table, row.KeyColumn, row.TargetKey, row.Token);
        await BulkAsync(c, t, mappings, ct);
        using var sources = TraceTable("ULIST_IMPORT_SOURCE_RESULT", ("BATCH_ID", typeof(string)), ("SOURCE_ROW_ID", typeof(string)), ("PROVIDER", typeof(string)),
            ("SOURCE_ID", typeof(string)), ("SOURCE_SHEET", typeof(string)), ("SOURCE_ROW", typeof(int)), ("STANDARD_SHEET", typeof(string)), ("STANDARD_ROW", typeof(int)),
            ("DISPOSITION", typeof(string)), ("REPRESENTATIVE_SOURCE_ROW_ID", typeof(string)));
        foreach (var row in prepared.Plan.Dispositions)
        {
            var origin = prepared.Package.Origins[row.SourceRowId];
            sources.Rows.Add(batch, row.SourceRowId, origin.Provider, origin.SourceId, origin.SourceSheet, origin.SourceRow, origin.StandardSheet,
                (object?)origin.StandardRow ?? DBNull.Value, row.Status, (object?)row.RepresentativeSourceRowId ?? DBNull.Value);
        }
        await BulkAsync(c, t, sources, ct);
        using var issues = TraceTable("ULIST_IMPORT_ISSUE", ("BATCH_ID", typeof(string)), ("ISSUE_NUMBER", typeof(int)), ("SOURCE_ROW_ID", typeof(string)),
            ("CODE", typeof(string)), ("COLUMN_NAME", typeof(string)), ("MESSAGE", typeof(string)), ("DISPOSITION", typeof(string)), ("LEGACY_TABLE", typeof(string)),
            ("LEGACY_FORM", typeof(string)), ("LEGACY_KIND", typeof(string)), ("CHECK_ID", typeof(string)), ("REPORT_ELIGIBILITY", typeof(string)));
        var number = 0;
        foreach (var issue in prepared.Plan.Issues) issues.Rows.Add(batch, ++number, issue.SourceRowId, issue.Code, issue.Column, issue.Message, issue.Disposition,
            (object?)issue.LegacyTable ?? DBNull.Value, (object?)issue.LegacyForm ?? DBNull.Value, (object?)issue.LegacyKind ?? DBNull.Value,
            (object?)issue.CheckId ?? DBNull.Value, (object?)issue.ReportEligibility ?? DBNull.Value);
        await BulkAsync(c, t, issues, ct);
    }
}
