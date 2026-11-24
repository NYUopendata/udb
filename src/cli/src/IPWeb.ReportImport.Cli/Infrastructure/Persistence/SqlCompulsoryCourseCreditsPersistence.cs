using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;
public sealed class SqlCompulsoryCourseCreditsPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence, IReportBatchService? batch = null) : ICompulsoryCourseCreditsPersistence
{
    public CompulsoryCourseCreditsPersistenceResult Commit(CompulsoryCourseCreditsWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires explicit non-preview target.");
        using var context = contextFactory.Create();
        using var schema = CompulsoryCourseCreditsDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
          COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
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
            throw Failure("TargetSchemaMismatch", "校2目標必須符合18欄ERD、NVARCHAR/numeric(10,2)及DB-owned identity。");
        for (int i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i];
            var actual = columns[i];
            var integer = expected.DataType == typeof(int);
            var numeric = expected.DataType == typeof(decimal);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : numeric ? "numeric" : "nvarchar") || actual.Nullable != expected.AllowDBNull || actual.Identity != (i == 0) || actual.Length != (integer ? 4 : numeric ? 9 : expected.MaxLength * 2) || actual.Precision != (integer || numeric ? 10 : 0) || actual.Scale != (numeric ? 2 : 0))
                throw Failure("TargetSchemaMismatch", "校2目標必須符合18欄ERD、NVARCHAR/numeric(10,2)及DB-owned identity。");
        }

        var current = context.Connection.ExecuteScalar<int?>($"SELECT CAST(NOW_VALUE AS int) FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID = @SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null)
            throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current.Value < 0)
            throw Failure("InvalidSequence", "SEQ_RPT must be nonnegative.");
        if (plan.Rows.Count > int.MaxValue - current.Value)
            throw Failure("SequenceExhausted", "SEQ_RPT cannot allocate this batch within Int32.");
        ReportBatchStart? batchStart = null;
        if (hasBatchColumn)
        {
            if (batch is null) throw Failure("BatchServiceRequired", "目標表已有BATCH_ID，必須由批次服務配號。");
            batchStart = ReportBatchScope.Prepare(batch, context, "SIRD_COMPULSORY_COURSE_CREDITS", plan.Rows.Count,
                plan.Rows.Select(r => r.ReportMasterKey).Distinct(StringComparer.Ordinal).Select(k => batch.ResolveReportPeriod(context, k)), plan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        }
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count)
            throw Failure("SequenceAllocationMismatch", "Sequence allocation count mismatch.");
        using var table = CompulsoryCourseCreditsDataTable.Create(plan.Rows.Select((row, i) => CompulsoryCourseCreditsDataModel.FromPlan(row, keys[i])));
        var batchHandle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, batchHandle, plan.Rows.Count);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, null, true);
    }

    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
