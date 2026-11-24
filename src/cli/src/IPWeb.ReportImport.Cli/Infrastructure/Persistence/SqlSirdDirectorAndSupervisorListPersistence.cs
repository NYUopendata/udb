using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdDirectorAndSupervisorListPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence, Func<DateTime>? clock = null, IReportBatchService? batch = null) : ISirdDirectorAndSupervisorListPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public SirdDirectorAndSupervisorListPersistenceResult Commit(SirdDirectorAndSupervisorListWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        using var context = factory.Create();
        using var schema = SirdDirectorAndSupervisorListDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int PrimaryKeyOrdinal)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
     COALESCE(pk.key_ordinal,0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
     ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
     WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
   WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        // 表冊批次：第 19 欄必須正好是 BATCH_ID bigint NULL（非 identity、非 PK）；尚未遷移的 18 欄表維持原行為。
        var hasBatchColumn = columns.Length == schema.Columns.Count + 1;
        if (hasBatchColumn)
        {
            var b = columns[^1];
            if (b.Name != "BATCH_ID" || b.Type != "bigint" || b.Length != 8 || b.Precision != 19 || b.Scale != 0 || !b.Nullable || b.Identity || b.PrimaryKeyOrdinal != 0)
                throw Failure("TargetSchemaMismatch", "校13批次欄須為第19欄BATCH_ID bigint NULL。");
            columns = columns[..^1];
        }
        if (columns.Length != schema.Columns.Count) throw Failure("TargetSchemaMismatch", "校13須符合18欄NVARCHAR（identity或離線nonidentity）及單欄PK schema。");
        var databaseOwnsReportSequence = columns[0].Identity;
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i]; var integer = expected.DataType == typeof(int);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : "nvarchar") || actual.Length != (integer ? 4 : expected.MaxLength * 2) || actual.Precision != (integer ? 10 : 0) || actual.Scale != 0 || actual.Nullable != expected.AllowDBNull || (actual.Identity && i != 0) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "校13須符合18欄NVARCHAR（identity或離線nonidentity）及單欄PK schema。");
        }
        ReportBatchStart? batchStart = null;
        if (hasBatchColumn)
        {
            if (batch is null) throw Failure("BatchServiceRequired", "目標表已有BATCH_ID，必須由批次服務配號。");
            if (plan.Rows.Count > 0) batchStart = BatchStart(plan, request);
        }
        var current = context.Connection.ExecuteScalar<long?>($"SELECT NOW_VALUE FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null) throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue) throw Failure("SequenceExhausted", "Current allocator Int32 domain is exhausted.");
        if (current.Value + (long)plan.Rows.Count > 2147483648L) throw Failure("SequenceExhausted", "Batch exceeds the final legal allocator key.");
        // Offline nonidentity overlay uses the global business key minus one for the single RPT_SEQ primary key.
        var existing = context.Connection.Query<(int RptSeq, string Key)>("SELECT RPT_SEQ,DIRECTOR_AND_SUPERVISOR_KEY FROM dbo.SIRD_DIRECTOR_AND_SUPERVISOR_LIST", transaction: context.Transaction);
        long maximum = 0;
        foreach (var row in existing)
        {
            if (!TryKey(row.Key, out var number)) throw Failure("ExistingBusinessKeyInvalid", "Persisted business key is not a legal 12-character hexadecimal allocator key.");
            if (!databaseOwnsReportSequence && row.RptSeq != number - 1) throw Failure("ExistingReportSequenceMismatch", "Persisted RPT_SEQ differs from decoded business key minus one.");
            maximum = Math.Max(maximum, number);
        }
        if (current < maximum) throw Failure("SequenceNotReady", "NOW_VALUE is below an existing business key; automatic repair is forbidden.");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw Failure("SequenceAllocationMismatch", "Allocated count differs from the complete workbook plan.");
        for (var i = 0; i < keys.Length; i++)
            if (!TryKey(keys[i], out var number) || number != current.Value + i + 1L)
                throw Failure("SequenceAllocationMismatch", "Allocated keys must be legal, unique and contiguous from current NOW_VALUE.");
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
        var models = plan.Rows.Select((row, i) => new SirdDirectorAndSupervisorListDataModel(checked((int)(Convert.ToInt64(keys[i], 16) - 1)), keys[i], row.DirectorAndSupervisorSerialKey, row.Year, row.DataSource, row.UniversityKey, row.CorporateName, row.Status, row.Gender, row.Name, row.Period, row.BeginDate, row.EndDate, row.HaveData, row.Active, trxDate, row.TrxUserKey, row.TrxUserSerialKey));
        // Materialize all values before the first bulk operation; context disposal rolls sequence and bulk back together.
        using var table = SirdDirectorAndSupervisorListDataTable.Create(models);
        // Production identity is generated by SQL Server; the offline overlay retains its explicit RPT_SEQ.
        if (databaseOwnsReportSequence) table.Columns.Remove("RPT_SEQ");
        ReportBatchHandle? handle = null;
        if (batchStart is not null)
        {
            // 同一交易：配批號、建 Draft 批次列與 Create 事件，再把批號蓋到每一列。
            handle = batch!.Begin(context, batchStart);
            var column = table.Columns.Add("BATCH_ID", typeof(long));
            foreach (DataRow row in table.Rows) row[column] = handle.BatchId;
        }
        context.BulkInsert(table);
        if (handle is not null) batch!.Complete(context, handle, plan.Rows.Count);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, null, true);
    }
    private static ReportBatchStart BatchStart(SirdDirectorAndSupervisorListWritePlan plan, ImportRequest request)
    {
        var years = plan.Rows.Select(r => r.Year).Distinct(StringComparer.Ordinal).ToArray();
        var sources = plan.Rows.Select(r => r.DataSource).Distinct(StringComparer.Ordinal).ToArray();
        if (years.Length != 1 || sources.Length != 1 || !int.TryParse(years[0], NumberStyles.None, CultureInfo.InvariantCulture, out var year))
            throw Failure("BatchScopeMixed", "一批只能有單一年度與單一資料來源。");
        var (name, sha) = ReportBatchSourceManifest.Read(request.SourceManifestPath);
        return new(SirdDirectorAndSupervisorListDataTable.TableName["dbo.".Length..], year, null, sources[0], name, sha);
    }
    private static bool TryKey(string? key, out long value)
    {
        value = 0;
        return key is { Length: 12 } && key.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F') && long.TryParse(key, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value) && value is >= 1 and <= 2147483648L;
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
