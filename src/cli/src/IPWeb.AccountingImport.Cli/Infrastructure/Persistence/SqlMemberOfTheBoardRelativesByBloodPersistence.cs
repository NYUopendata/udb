using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlMemberOfTheBoardRelativesByBloodPersistence(IAccountingDbContextFactory factory, Func<DateTime>? clock = null) : IMemberOfTheBoardRelativesByBloodPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public MemberOfTheBoardRelativesByBloodPersistenceResult Commit(MemberOfTheBoardRelativesByBloodWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql) throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit nonpreview target.");
        using var context = factory.Create(); using var schema = MemberOfTheBoardRelativesByBloodDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
    CASE WHEN t.name='varchar' THEN COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0) ELSE 0 END,COALESCE(pk.key_ordinal,0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
    ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
    WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
   WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != 10) throw Failure("TargetSchemaMismatch", "校16須符合10欄identity overlay。");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i]; var integer = expected.DataType == typeof(int);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : "varchar") || actual.Length != (integer ? 4 : expected.MaxLength) || actual.Precision != (integer ? 10 : 0) || actual.Scale != 0 || actual.Nullable || actual.Identity != (i == 0) || actual.CodePage != (integer ? 0 : 950) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0)) throw Failure("TargetSchemaMismatch", "校16須符合lowercase10欄CP950、单rpt_seq identity PK；正式nonidentity不支援。");
        }
        var identities = context.Connection.Query<(long SeedValue, long IncrementValue, long? LastValue)>("""
   SELECT CONVERT(bigint,seed_value),CONVERT(bigint,increment_value),CONVERT(bigint,last_value)
   FROM sys.identity_columns WHERE object_id=OBJECT_ID(@TableName) AND name='rpt_seq'
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (identities.Length != 1 || identities[0].SeedValue != 1 || identities[0].IncrementValue != 1) throw Failure("IdentityConfigurationMismatch", "Only the explicit identity(1,1) overlay is supported.");
        var last = identities[0].LastValue;
        if (last is < 1 or > int.MaxValue) throw Failure("IdentityStateInvalid", "Identity last_value must be null or a positive Int32.");
        var next = last is null ? 1L : last.Value + 1L;
        if (plan.Rows.Count > 0 && next + (long)plan.Rows.Count - 1 > int.MaxValue) throw Failure("IdentityExhausted", "Whole workbook exceeds remaining identity capacity.");
        var existing = context.Connection.Query<int>("SELECT rpt_seq FROM dbo.sird_member_of_the_board_relatives_by_blood", transaction: context.Transaction);
        if (existing.Any(x => x <= 0)) throw Failure("ExistingReportSequenceInvalid", "Persisted identity values must be positive; no repair is allowed.");
        // Source/JSON/DataTable keep batch-local 0..N-1. Existing shared bulk omits KeepIdentity, so SQL owns the generated values.
        // Identity allocation can leave gaps after rollback; no reseed or global sequence mutation is performed here.
        var time = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var models = plan.Rows.Select(x => new MemberOfTheBoardRelativesByBloodDataModel(x.RptSeq, x.SerialNumber, x.DataSource, x.Year, x.UniversityKey, x.Count, x.Active, time, x.TrxUser, x.TrxUserSerialKey)).ToArray();
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (var x in models)
            foreach (var (value, length) in new[] { (x.data_source, 25), (x.university_key, 25), (x.active, 1), (x.trx_date, 19), (x.trx_user, 12) })
            { var bytes = encoding.GetBytes(value); if (encoding.GetString(bytes) != value) throw Failure("UnrepresentableVarchar", "CP950 target must preserve exact Unicode roundtrip."); if (bytes.Length > length) throw Failure("VarcharByteLengthExceeded", "Encoded CP950 bytes exceed target VARCHAR length."); }
        using var table = MemberOfTheBoardRelativesByBloodDataTable.Create(models);
        if (table.Rows.Count > 0) context.BulkInsert(table);
        context.Commit(); return new("mssql", plan.Rows.Count, plan.Rows.Count, null, plan.Rows.Count > 0);
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
