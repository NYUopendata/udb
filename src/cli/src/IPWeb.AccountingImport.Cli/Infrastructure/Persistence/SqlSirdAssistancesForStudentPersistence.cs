using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdAssistancesForStudentPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : ISirdAssistancesForStudentPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        using var context = contextFactory.Create();
        using var schema = SirdAssistancesForStudentDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int PrimaryKeyOrdinal)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,COALESCE(pk.key_ordinal,0)
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
              ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
              WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
            WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != schema.Columns.Count)
            throw Failure("TargetSchemaMismatch", "助學目標須符合16欄nonidentity離線schema。");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i];
            var actual = columns[i];
            var integer = expected.DataType == typeof(int);
            var dec = expected.DataType == typeof(decimal);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : dec ? "decimal" : "varchar") || actual.Length != (integer ? 4 : dec ? 9 : expected.MaxLength) || actual.Precision != (integer ? 10 : dec ? 18 : 0) || actual.Scale != (dec ? 2 : 0) || actual.Nullable != expected.AllowDBNull || actual.Identity || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "助學目標須符合16欄nonidentity離線schema。");
        }

        var current = context.Connection.ExecuteScalar<long?>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null)
            throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue)
            throw Failure("SequenceExhausted", "SEQ_RPT is outside the existing allocator Int32 domain; terminal allocation cannot continue.");
        var maximum = context.Connection.ExecuteScalar<int?>("SELECT MAX(RPT_SEQ) FROM dbo.SIRD_ASSISTANCES_FOR_STUDENT", transaction: context.Transaction);
        if (current <= (maximum ?? -1))
            throw Failure("SequenceNotReady", "NOW_VALUE must exceed MAX(RPT_SEQ); automatic repair is not permitted.");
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
        context.BulkInsert(SirdAssistancesForStudentDataTable.Create(rows));
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
