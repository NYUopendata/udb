using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence, Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null) : IMoeTuitionAndMiscellaneousFeesExemptionPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Commit(MoeTuitionAndMiscellaneousFeesExemptionWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        using var context = factory.Create();
        using var schema = MoeTuitionAndMiscellaneousFeesExemptionDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
     COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0),COALESCE(pk.key_ordinal,0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
     ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
     WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
   WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        // 表冊批次：允許尾端多一欄 BATCH_ID（bigint、可為 NULL）；有此欄即走批次（2026-11-24）。
        var hasBatchColumn = columns.Length == schema.Columns.Count + 1 && columns[^1].Name == "BATCH_ID" && columns[^1].Type == "bigint" && columns[^1].Nullable;
        if (hasBatchColumn) columns = columns[..^1];
        if (columns.Length != schema.Columns.Count) throw Failure("TargetSchemaMismatch", "校12須符合13欄（僅RPT_SEQ可為IDENTITY）、可選尾端BATCH_ID及三欄PK schema。");
        // 正式庫 RPT_SEQ 為 IDENTITY：只允許第 0 欄（RPT_SEQ）為自動編號，由資料庫編號（大量寫入未啟用 KeepIdentity）；
        // 此時寫入計畫與 JSON 預覽中的 RPT_SEQ 只是計畫序號，實際值以資料庫編號為準。
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i]; var integer = expected.DataType == typeof(int);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : "varchar") || actual.Length != (integer ? 4 : expected.MaxLength) || actual.Precision != (integer ? 10 : 0) || actual.Scale != 0 || actual.Nullable != expected.AllowDBNull || (actual.Identity && i != 0) || actual.CodePage != (integer ? 0 : 950) || actual.PrimaryKeyOrdinal != (i < 3 ? i + 1 : 0))
                throw Failure("TargetSchemaMismatch", "校12須符合13欄（僅RPT_SEQ可為IDENTITY）、可選尾端BATCH_ID及三欄PK schema。");
        }
        IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart? batchStart = null;
        if (hasBatchColumn)
        {
            if (batch is null) throw Failure("BatchServiceRequired", "目標表已有BATCH_ID，必須由批次服務配號。");
            batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context, "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION", plan.Rows.Count,
                // 期別鍵可能來自 IP（Ulist）庫，與 HEIP 的鍵不同：優先用取得鍵時的學年學期，沒有才查 HEIP。
                plan.Rows.Select(r => r.ReportMasterKey).Distinct(StringComparer.Ordinal).Select(k => plan.ReportMasterPeriods is not null && plan.ReportMasterPeriods.TryGetValue(k, out var p) ? (p.Year, (int?)p.Semester) : batch.ResolveReportPeriod(context, k)),
                plan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        }
        var current = context.Connection.ExecuteScalar<long?>($"SELECT NOW_VALUE FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null) throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue) throw Failure("SequenceExhausted", "Current allocator Int32 domain is exhausted.");
        if (current.Value + (long)plan.Rows.Count > 2147483648L) throw Failure("SequenceExhausted", "Batch exceeds the final legal allocator key.");
        // RPT_SEQ restarts at zero for each batch. Only the globally allocated business key is a readiness bound.
        var existing = context.Connection.Query<string>("SELECT FEES_EXEMPTION_KEY FROM dbo.MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION", transaction: context.Transaction);
        long maximum = 0;
        foreach (var key in existing)
        {
            if (!TryKey(key, out var number)) throw Failure("ExistingBusinessKeyInvalid", "Persisted business key is not a legal 12-character hexadecimal allocator key.");
            maximum = Math.Max(maximum, number);
        }
        if (current < maximum) throw Failure("SequenceNotReady", "NOW_VALUE is below an existing business key; automatic repair is forbidden.");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw Failure("SequenceAllocationMismatch", "Allocated count differs from the complete workbook plan.");
        for (var i = 0; i < keys.Length; i++)
            if (!TryKey(keys[i], out var number) || number != current.Value + i + 1L)
                throw Failure("SequenceAllocationMismatch", "Allocated keys must be legal, unique and contiguous from current NOW_VALUE.");
        var models = plan.Rows.Select((row, i) => new MoeTuitionAndMiscellaneousFeesExemptionDataModel(row.RptSeq, keys[i], row.FeesExemptionSerialKey, row.ReportMasterKey, row.DataSource, row.UniversityKey, row.Kind, row.Count, row.HaveData, row.Active, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture), row.TrxUserKey, row.TrxUserSerialKey));
        // Materialize all values before the first bulk operation; context disposal rolls sequence and bulk back together.
        using var table = MoeTuitionAndMiscellaneousFeesExemptionDataTable.Create(models);
        var batchHandle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, batchHandle, plan.Rows.Count);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, null, true);
    }
    private static bool TryKey(string? key, out long value)
    {
        value = 0;
        return key is { Length: 12 } && key.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F') && long.TryParse(key, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value) && value is >= 1 and <= 2147483648L;
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
