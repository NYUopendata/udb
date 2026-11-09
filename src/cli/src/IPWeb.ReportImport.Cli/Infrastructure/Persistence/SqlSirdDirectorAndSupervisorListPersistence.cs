using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdDirectorAndSupervisorListPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence, Func<DateTime>? clock = null) : ISirdDirectorAndSupervisorListPersistence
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
        if (columns.Length != schema.Columns.Count) throw Failure("TargetSchemaMismatch", "校13須符合18欄NVARCHAR（identity或離線nonidentity）及單欄PK schema。");
        var databaseOwnsReportSequence = columns[0].Identity;
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i]; var actual = columns[i]; var integer = expected.DataType == typeof(int);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : "nvarchar") || actual.Length != (integer ? 4 : expected.MaxLength * 2) || actual.Precision != (integer ? 10 : 0) || actual.Scale != 0 || actual.Nullable != expected.AllowDBNull || (actual.Identity && i != 0) || actual.PrimaryKeyOrdinal != (i == 0 ? 1 : 0))
                throw Failure("TargetSchemaMismatch", "校13須符合18欄NVARCHAR（identity或離線nonidentity）及單欄PK schema。");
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
