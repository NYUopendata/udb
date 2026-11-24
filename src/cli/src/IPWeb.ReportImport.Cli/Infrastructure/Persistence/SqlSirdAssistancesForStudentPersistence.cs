using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdAssistancesForStudentPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null, IReportBatchService? batch = null) : ISirdAssistancesForStudentPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        if (request.DataSource is not ("HEDB" or "TVEDB") || plan.Rows.Any(r => r.DataSource != request.DataSource))
            throw Failure("InvalidDataSource", "Persisted sector must be HEDB or TVEDB and agree with the request.");
        using var context = contextFactory.Create();
        using var schema = SirdAssistancesForStudentDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CASE WHEN t.name='varchar' THEN COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0) ELSE 0 END,COALESCE(pk.key_ordinal,0)
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
              ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
              WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
            WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        // 表冊批次：最後一欄必須正好是 BATCH_ID bigint NULL（非 identity、非 PK）；尚未遷移的表維持原行為。
        var hasBatchColumn = columns.Length > 0 && columns[^1].Name == "BATCH_ID";
        if (hasBatchColumn)
        {
            var b = columns[^1];
            if (b.Type != "bigint" || !b.Nullable || b.Identity)
                throw Failure("TargetSchemaMismatch", "批次欄須為最後一欄 BATCH_ID bigint NULL。");
            columns = columns[..^1];
        }
        if (columns.Length != schema.Columns.Count)
            throw Failure("TargetSchemaMismatch", "助學目標須符合16欄正式identity schema。");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i];
            var actual = columns[i];
            var integer = expected.DataType == typeof(int);
            var dec = expected.DataType == typeof(decimal);
            if (actual.CodePage != (integer || dec ? 0 : 950)) throw Failure("TargetCodePageMismatch", "VARCHAR requires CP950.");
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : dec ? "decimal" : "varchar") || actual.Length != (integer ? 4 : dec ? 9 : expected.MaxLength) || actual.Precision != (integer ? 10 : dec ? 18 : 0) || actual.Scale != (dec ? 2 : 0) || actual.Nullable != expected.AllowDBNull || actual.Identity != (i == 0) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "助學目標須符合16欄正式identity schema。");
        }

        var unique = context.Connection.Query<(string Name, int Ordinal, bool Disabled, bool Filtered, bool IgnoreDuplicate, bool IsConstraint)>("""
            SELECT c.name,ic.key_ordinal,ix.is_disabled,ix.has_filter,ix.ignore_dup_key,ix.is_unique_constraint
            FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
            JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
            WHERE ix.object_id=OBJECT_ID(@TableName) AND ix.is_unique_constraint=1 AND ic.key_ordinal>0
            ORDER BY ix.index_id,ic.key_ordinal
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        // 表冊批次：已遷移的表 UK 尾端多一欄 BATCH_ID。
        string[] uniqueColumns = hasBatchColumn
            ? ["DATA_SOURCE", "RPT_MST_KEY", "UNIVERSITY_KEY", "MEASURES_KIND", "GENDER", "BATCH_ID"]
            : ["DATA_SOURCE", "RPT_MST_KEY", "UNIVERSITY_KEY", "MEASURES_KIND", "GENDER"];
        if (unique.Length != uniqueColumns.Length || unique.Where((u, i) => u.Name != uniqueColumns[i] || u.Ordinal != i + 1 || u.Disabled || u.Filtered || u.IgnoreDuplicate || !u.IsConstraint).Any())
            throw Failure("TargetUniqueKeyMismatch", "The formal enabled, unfiltered, non-ignoring five-column unique constraint is required.");
        var seed = context.Connection.ExecuteScalar<long?>("SELECT CONVERT(bigint,seed_value) FROM sys.identity_columns WHERE object_id=OBJECT_ID(@TableName) AND name='RPT_SEQ'", new { TableName = schema.TableName }, context.Transaction);
        var increment = context.Connection.ExecuteScalar<long?>("SELECT CONVERT(bigint,increment_value) FROM sys.identity_columns WHERE object_id=OBJECT_ID(@TableName) AND name='RPT_SEQ'", new { TableName = schema.TableName }, context.Transaction);
        var last = context.Connection.ExecuteScalar<long?>("SELECT CONVERT(bigint,last_value) FROM sys.identity_columns WHERE object_id=OBJECT_ID(@TableName) AND name='RPT_SEQ'", new { TableName = schema.TableName }, context.Transaction);
        if (seed != 1 || increment != 1 || last is < 0 or > int.MaxValue || (last ?? 0) + (long)plan.Rows.Count > int.MaxValue)
            throw Failure("IdentityNotReady", "Identity(1,1) must have capacity; gaps are preserved and never reseeded.");
            var periodCache = new Dictionary<string, (int Year, int? Semester)>(StringComparer.Ordinal);
        ReportBatchStart? batchStart = null;
        if (hasBatchColumn)
        {
            if (batch is null) throw Failure("BatchServiceRequired", "目標表已有BATCH_ID，必須由批次服務配號。");
            // 表冊分流：A 類（弱勢助學金）→ 弱勢表冊；其他類別（自籌）→ 自籌表冊；混雜則拒絕。
            var scope = batch.SelectScope("SIRD_ASSISTANCES_FOR_STUDENT", plan.Rows.Select(r => r.MeasuresKind));
            batchStart = ReportBatchScope.Prepare(batch, context, "SIRD_ASSISTANCES_FOR_STUDENT", plan.Rows.Count,
                // 期別鍵可能來自 IP（Ulist）庫，與 HEIP 的鍵不同：優先用取得鍵時的學年學期，沒有才查 HEIP。
                plan.Rows.Select(r => r.PeriodYear is int y ? (y, r.PeriodSemester) : periodCache.TryGetValue(r.ReportMasterKey, out var cached) ? cached : (periodCache[r.ReportMasterKey] = batch.ResolveReportPeriod(context, r.ReportMasterKey))), plan.Rows.Select(r => r.DataSource), request.SourceManifestPath,
                scope: scope);
        }

        var current = context.Connection.ExecuteScalar<long?>($"SELECT NOW_VALUE FROM {DapperSysSequenceService.TableFor(sysSequenceService)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null)
            throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue)
            throw Failure("SequenceExhausted", "SEQ_RPT is outside the existing allocator Int32 domain; terminal allocation cannot continue.");
        var existingKeys = context.Connection.Query<string>("SELECT ASSISTANCES_KEY FROM dbo.SIRD_ASSISTANCES_FOR_STUDENT", transaction: context.Transaction);
        foreach (var key in existingKeys)
            if (key.Length != 12 || key.Any(c => !(c is >= '0' and <= '9' or >= 'A' and <= 'F')) ||
                !long.TryParse(key, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out var value) ||
                value <= 0 || value > 2147483648L || value > current.Value)
                throw Failure("SequenceNotReady", "Existing business keys must be valid and not ahead of SEQ_RPT; identity is independent.");
        if (plan.Rows.Count == 0) { context.Commit(); return new("mssql", 0, 0, false); }
        // Preserve the existing allocator's final 0x80000000 key and terminal Int32.MinValue NOW representation.
        if (current.Value + (long)plan.Rows.Count > 2147483648L)
            throw Failure("SequenceExhausted", "Requested batch exceeds the last legal report sequence.");
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count)
            throw Failure("SequenceAllocationMismatch", "Allocated key count differs from the combined plan.");
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = plan.Rows.Select((row, index) =>
        {
            var rptSeq = checked((int)(Convert.ToInt64(keys[index], 16) - 1));
            if (rptSeq < 0) throw new InvalidOperationException("Allocated report sequence must be nonnegative.");
            return new SirdAssistancesForStudentDataModel(
            RPT_SEQ: rptSeq,
            ASSISTANCES_KEY: keys[index],
            ASSISTANCES_SERIAL_KEY: row.SerialKey,
            DATA_SOURCE: row.DataSource,
            RPT_MST_KEY: row.ReportMasterKey,
            UNIVERSITY_KEY: row.UniversityKey,
            MEASURES_KIND: row.MeasuresKind,
            GENDER: row.Gender,
            COUNT: row.Count,
            MOE_DOLLAR: row.MoeDollar,
            SCHOOL_DOLLAR: row.SchoolDollar,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey);
        });
        var materialized = rows.ToArray();
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (var row in materialized)
        {
            foreach (var (value, length) in new[] { (row.ASSISTANCES_KEY,12), (row.DATA_SOURCE,12), (row.RPT_MST_KEY,12), (row.UNIVERSITY_KEY,12), (row.MEASURES_KIND,100), (row.GENDER,40), (row.HAVE_DATA,1), (row.ACTIVE,1), (row.TRX_DATE,19), (row.TRX_USER_KEY,12) })
                if (value is not null) { var bytes = encoding.GetBytes(value); if (bytes.Length > length || encoding.GetString(bytes) != value) throw Failure("TargetValueMismatch", "Target CP950 value must roundtrip within its byte length."); }
            foreach (var value in new[] { row.MOE_DOLLAR, row.SCHOOL_DOLLAR })
                if (value is not null && (decimal.Abs(value.Value) >= 10000000000000000m || decimal.Round(value.Value, 2) != value.Value))
                    throw Failure("TargetValueMismatch", "Money must fit DECIMAL(18,2) without rounding.");
        }
        using var table = SirdAssistancesForStudentDataTable.Create(materialized);
        var batchHandle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, batchHandle, plan.Rows.Count);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
