using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlTeacherTeachingRatioPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null) : ITeacherTeachingRatioPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherTeachingRatioPersistenceResult Commit(
        TeacherTeachingRatioWritePlan writePlan,
        TeacherTeachingRatioImportRequest request)
    {
        if (request.Target != TeacherTeachingRatioPersistenceTarget.Mssql || request.DryRun || writePlan.DryRun)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit nonpreview request and write plan.");
        using var context = contextFactory.Create();
        using var ratioSchema = TeacherTeachingRatioDataTables.CreateRatio([]);
        using var detailSchema = TeacherTeachingRatioDataTables.CreateAllocation([]);
        CheckReadiness(context, ratioSchema, writePlan.RatioRows.Count);
        CheckReadiness(context, detailSchema, writePlan.AllocationRows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var ratioRows = writePlan.RatioRows.Select(row => new TeacherTeachingRatioDataModel(
            rpt_seq: row.RptSeq,
            serial_number: row.SerialNumber,
            id: row.Id,
            data_source: row.DataSource,
            period_key: row.PeriodKey,
            university_key: row.UniversityKey,
            full_time_teacher_teaching_ratio: row.FullTimeTeacherTeachingRatio,
            part_time_teacher_teaching_ratio: row.PartTimeTeacherTeachingRatio,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));
        var allocationRows = writePlan.AllocationRows.Select(row => new CourseTeachingAllocationDataModel(
            rpt_seq: row.RptSeq,
            serial_number: row.SerialNumber,
            teacher_course_id: row.TeacherCourseId,
            teacher_type: row.TeacherType,
            course_type: row.CourseType,
            allocation: row.Allocation,
            active: row.Active,
            trx_date: trxDate,
            trx_user: row.TransactionUser,
            trx_user_serial_key: row.TransactionUserSerialKey));

        // Materialize and validate both tables before the first side effect. Shared bulk does not KeepIdentity.
        using var ratioTable = TeacherTeachingRatioDataTables.CreateRatio(ratioRows);
        using var allocationTable = TeacherTeachingRatioDataTables.CreateAllocation(allocationRows);
        CheckValues(ratioTable);
        CheckValues(allocationTable);
        if (ratioTable.Rows.Count > 0) context.BulkInsert(ratioTable);
        if (allocationTable.Rows.Count > 0) context.BulkInsert(allocationTable);
        context.Commit();

        var preparedRowCount = writePlan.RatioRows.Count + writePlan.AllocationRows.Count;
        return new TeacherTeachingRatioPersistenceResult(
            Provider: "mssql",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: null,
            HasDatabaseSideEffects: preparedRowCount > 0);
    }

    private static void CheckReadiness(IAccountingDbContext context, DataTable schema, int count)
    {
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
              CASE WHEN t.name='varchar' THEN COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0) ELSE 0 END,COALESCE(pk.key_ordinal,0)
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
              ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
              WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
            WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != schema.Columns.Count) throw Failure("TargetSchemaMismatch", "Expected the exact school17 table shape.");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i];
            var integer = expected.DataType == typeof(int); var number = expected.DataType == typeof(decimal);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : number ? "decimal" : "varchar") || actual.Length != (integer ? 4 : number ? 9 : expected.MaxLength) || actual.Precision != (integer || number ? 10 : 0) || actual.Scale != (number ? 2 : 0) || actual.Nullable || actual.Identity != (i == 0) || actual.CodePage != (integer || number ? 0 : 950) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0)) throw Failure("TargetSchemaMismatch", "Expected exact lowercase CP950 schema with rpt_seq identity single PK.");
        }
        var identities = context.Connection.Query<(long SeedValue, long IncrementValue, long? LastValue)>("""
            SELECT CONVERT(bigint,seed_value),CONVERT(bigint,increment_value),CONVERT(bigint,last_value)
            FROM sys.identity_columns WHERE object_id=OBJECT_ID(@TableName) AND name='rpt_seq'
            """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (identities.Length != 1 || identities[0].SeedValue != 1 || identities[0].IncrementValue != 1) throw Failure("IdentityConfigurationMismatch", "Only identity(1,1) is supported; formal identity metadata remains unverified.");
        var last = identities[0].LastValue;
        if (last is < 1 or > int.MaxValue) throw Failure("IdentityStateInvalid", "Identity last_value must be null or positive Int32.");
        var next = last is null ? 1L : last.Value + 1L;
        if (count > 0 && next + (long)count - 1 > int.MaxValue) throw Failure("IdentityExhausted", "The entire table batch exceeds remaining identity capacity.");
        // Only these fixed internal table names are allowed here; values and catalog lookup remain parameterized.
        var sql = schema.TableName == TeacherTeachingRatioDataTables.RatioTableName
            ? "SELECT rpt_seq FROM dbo.SIRD_REGULAR_ADJUNCT_TEACHER_RATIO"
            : "SELECT rpt_seq FROM dbo.SIRD_REGULAR_COURSE_TEACHING_ALLOCATION";
        if (context.Connection.Query<int>(sql, transaction: context.Transaction).Any(x => x <= 0)) throw Failure("ExistingReportSequenceInvalid", "Existing identity rows must have positive keys; no reseed or repair is performed.");
    }
    private static void CheckValues(DataTable table)
    {
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (DataRow row in table.Rows)
            foreach (DataColumn column in table.Columns)
            {
                if (column.DataType == typeof(string))
                {
                    var value = (string)row[column]; var bytes = encoding.GetBytes(value);
                    if (encoding.GetString(bytes) != value) throw Failure("UnrepresentableVarchar", "Every target VARCHAR must roundtrip exactly through CP950.");
                    if (bytes.Length > column.MaxLength) throw Failure("VarcharByteLengthExceeded", "Encoded CP950 bytes exceed target VARCHAR capacity.");
                }
                else if (column.DataType == typeof(decimal))
                {
                    var value = (decimal)row[column];
                    if (value < -99999999.99m || value > 99999999.99m || decimal.Round(value, 2) != value) throw Failure("DecimalPrecisionMismatch", "Target decimal(10,2) must fit without SQL rounding.");
                }
            }
    }
    private static SchoolImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
