using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlForeignLanguageTeacherAndStudentPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence, Func<DateTime>? clock = null) : IForeignLanguageTeacherAndStudentPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public ForeignLanguageTeacherAndStudentPersistenceResult Commit(ForeignLanguageTeacherAndStudentWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires an explicit non-preview target.");
        using var context = factory.Create();
        using var schema = ForeignLanguageTeacherAndStudentDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
     CASE WHEN t.name='varchar' THEN COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0) ELSE 0 END,COALESCE(pk.key_ordinal,0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
     ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
     WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
   WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != schema.Columns.Count) throw Failure("TargetSchemaMismatch", "校15須符合19欄mixed/nonidentity及單欄PK schema。");
        var databaseOwnsReportSequence = columns[0].Identity;
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i]; var integer = expected.DataType == typeof(int); var date = expected.DataType == typeof(DateTime); var unicode = expected.ColumnName == "DATA_SOURCE";
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : date ? "datetime" : unicode ? "nvarchar" : "varchar") || actual.Length != (integer ? 4 : date ? 8 : expected.MaxLength * (unicode ? 2 : 1)) || actual.Precision != (integer ? 10 : date ? 23 : 0) || actual.Scale != (date ? 3 : 0) || actual.Nullable || (actual.Identity && i != 0) || actual.CodePage != (integer || date || unicode ? 0 : 950) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "校15須符合19欄mixed/CP950/DATETIME（identity或離線nonidentity）及單欄PK schema。");
        }

        var current = context.Connection.ExecuteScalar<long?>($"SELECT NOW_VALUE FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null) throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current < 0 || current > int.MaxValue) throw Failure("SequenceExhausted", "Current allocator Int32 domain is exhausted.");
        if (current.Value + (long)plan.Rows.Count > 2147483648L) throw Failure("SequenceExhausted", "Batch exceeds the final legal allocator key.");
        // Legacy consumed keys without persisting them. This approved offline overlay only stores key-minus-one as RPT_SEQ.
        var existing = context.Connection.Query<int>("SELECT RPT_SEQ FROM dbo.SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC", transaction: context.Transaction);
        long required = 0;
        foreach (var rpt in existing)
        {
            if (rpt < 0) throw Failure("ExistingReportSequenceInvalid", "Persisted offline RPT_SEQ must be nonnegative.");
            required = Math.Max(required, (long)rpt + 1);
        }
        if (!databaseOwnsReportSequence && current < required) throw Failure("SequenceNotReady", "NOW_VALUE is below max RPT_SEQ plus one for this nonidentity overlay; no repair is allowed.");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw Failure("SequenceAllocationMismatch", "Allocated count differs from the complete workbook plan.");
        for (var i = 0; i < keys.Length; i++)
            if (!TryKey(keys[i], out var number) || number != current.Value + i + 1L)
                throw Failure("SequenceAllocationMismatch", "Allocated keys must be legal, unique and contiguous from current NOW_VALUE.");
        var models = plan.Rows.Select((row, i) =>
        {
            var now = _clock(); var wholeSecond = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Kind);
            return new ForeignLanguageTeacherAndStudentDataModel(checked((int)(Convert.ToInt64(keys[i], 16) - 1)), row.DataSource, row.ReportMasterKey, row.UniversityKey, row.TeachingUnitChineseName, row.IscedId, row.EduSystemId, row.TeachingLanguage, row.DomesticStudentMaleCount, row.DomesticStudentFemaleCount, row.ForeignStudentMaleCount, row.ForeignStudentFemaleCount, row.FullTimeTeacher, row.PartTimeTeacher, row.HaveData, row.Active, wholeSecond, row.TrxUserKey, row.TrxUserSerialKey);
        });
        using var table = ForeignLanguageTeacherAndStudentDataTable.Create(models);
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (System.Data.DataRow row in table.Rows)
            foreach (System.Data.DataColumn column in table.Columns)
            {
                if (column.DataType != typeof(string) || column.ColumnName == "DATA_SOURCE") continue;
                var value = (string)row[column]; var bytes = encoding.GetBytes(value); var projected = encoding.GetString(bytes);
                var approved = column.ColumnName == "TEACHING_UNIT_CHINESE_NAME" ? value.Replace('\uF9E4', '\u7406').Replace('\uF969', '\u6578') : value;
                if (projected != approved) throw Failure("UnrepresentableVarchar", "CP950 projection differs from the reviewed two department codepoints.");
                if (bytes.Length > column.MaxLength) throw Failure("VarcharByteLengthExceeded", "CP950 byte length exceeds destination VARCHAR length.");
            }
        // Every raw string remains in the DataTable; the driver performs only the independently verified destination projection.
        // Production identity is generated by SQL Server; the offline overlay retains its explicit RPT_SEQ.
        if (databaseOwnsReportSequence) table.Columns.Remove("RPT_SEQ");
        context.BulkInsert(table);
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
