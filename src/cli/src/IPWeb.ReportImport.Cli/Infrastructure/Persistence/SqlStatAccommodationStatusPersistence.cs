using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;
public sealed class SqlStatAccommodationStatusPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : IStatAccommodationStatusPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StatAccommodationStatusPersistenceResult Commit(StatAccommodationStatusWritePlan plan, StatAccommodationStatusImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        using var context = contextFactory.Create();
        using var schema = StatAccommodationStatusDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int PrimaryKeyOrdinal)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,COALESCE(pk.key_ordinal,0)
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
              ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
              WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
            WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != schema.Columns.Count)
            throw Failure("TargetSchemaMismatch", "住宿目標須符合21欄nonidentity離線schema。");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i];
            var actual = columns[i];
            var integer = expected.DataType == typeof(int);
            var dec = expected.DataType == typeof(decimal);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : dec ? "decimal" : "varchar") || actual.Length != (integer ? 4 : dec ? 9 : expected.MaxLength) || actual.Precision != (integer || dec ? 10 : 0) || actual.Scale != (dec ? 4 : 0) || actual.Nullable != expected.AllowDBNull || actual.Identity || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "住宿目標須符合21欄nonidentity離線schema。");
        }

        var current = context.Connection.ExecuteScalar<long?>($"SELECT NOW_VALUE FROM {DapperSysSequenceService.TableFor(sysSequenceService)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null)
            throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue)
            throw Failure("SequenceExhausted", "SEQ_RPT is outside the existing allocator Int32 domain; terminal allocation cannot continue.");
        var maximum = context.Connection.ExecuteScalar<int?>("SELECT MAX(RPT_SEQ) FROM dbo.STAT_ACCOMMODATION_STATUS", transaction: context.Transaction);
        if (current <= (maximum ?? -1))
            throw Failure("SequenceNotReady", "NOW_VALUE must exceed MAX(RPT_SEQ); automatic repair is not permitted.");
        // Preserve the existing allocator's final 0x80000000 key and terminal Int32.MinValue NOW representation.
        if (current.Value + (long)plan.Rows.Count > 2147483648L)
            throw Failure("SequenceExhausted", "Requested batch exceeds the last legal report sequence.");
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count)
            throw Failure("SequenceAllocationMismatch", "Allocated key count differs from the combined plan.");
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = plan.Rows.Select((row, index) => new StatAccommodationStatusDataModel(RPT_SEQ: ReportSequence(keys[index]), ACCOMMODATION_KEY: keys[index], ACCOMMODATION_SERIAL_KEY: row.SerialKey, DATA_SOURCE: row.DataSource, RPT_MST_KEY: row.ReportMasterKey, UNIVERSITY_KEY: row.UniversityKey, COUNTY_ID: row.CountyId, NUMBER_OF_APPLICANTS: row.NumberOfApplicants, OWNERS_RESIDENCE_MALE: row.OwnersResidenceMale, OWNERS_RESIDENCE_FEMALE: row.OwnersResidenceFemale, RENT_RESIDENCE_MALE: row.RentResidenceMale, RENT_RESIDENCE_FEMALE: row.RentResidenceFemale, RESIDENCE_PERCENT: row.ResidencePercent, HAVE_DATA: row.HaveData, ACTIVE: row.Active, TRX_DATE: trxDate, TRX_USER_KEY: row.TransactionUserKey, TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey, GRADE: row.Grade, OUTSIDE_RESIDENCE_MALE: row.OutsideResidenceMale, OUTSIDE_RESIDENCE_FEMALE: row.OutsideResidenceFemale));
        context.BulkInsert(StatAccommodationStatusDataTable.Create(rows));
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }

    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
    private static int ReportSequence(string key)
    {
        var sequence = checked((int)(Convert.ToInt64(key, 16) - 1));
        if (sequence < 0)
            throw new InvalidOperationException("Allocated key must produce a nonnegative report sequence.");
        return sequence;
    }
}
