using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherEmploymentCounselorExistingProjection
{
    public string DataSource { get; set; } = "";
    public string PeriodKey { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string ServiceKind { get; set; } = "";
    public string HaveLicense { get; set; } = "";
    public int? Counselor { get; set; }
    public int? EmploymentCounselor { get; set; }
}

public interface ITeacherEmploymentCounselorTableGateway
{
    IReadOnlyList<TeacherEmploymentCounselorExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherEmploymentCounselorTableGateway : ITeacherEmploymentCounselorTableGateway
{
    public const string ExistingSql = """
        SELECT DATA_SOURCE AS DataSource, RPT_MST_KEY AS PeriodKey,
               UNIVERSITY_KEY AS UniversityKey, SERVICE_KIND AS ServiceKind,
               HAVE_LICENSE AS HaveLicense, COUNSELOR AS Counselor,
               EMPLOYMENT_COUNSELOR AS EmploymentCounselor
        FROM dbo.SIRD_EMPLOYMENT_COUNSELOR WITH (TABLOCKX, HOLDLOCK)
        WHERE DATA_SOURCE IN ('TVEDB','HEDB')
          AND RPT_MST_KEY IN @PeriodKeys AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherEmploymentCounselorExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows)
        => context.Connection.Query<TeacherEmploymentCounselorExistingProjection>(ExistingSql,
            new
            {
                PeriodKeys = rows.Select(x => x.Target.PeriodKey).Distinct().ToArray(),
                UniversityKeys = rows.Select(x => x.Target.UniversityKey).Distinct().ToArray()
            }, context.Transaction).ToArray();

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教8配號數或交易日期不符合契約。");
        var table = new DataTable("dbo.SIRD_EMPLOYMENT_COUNSELOR");
        table.Columns.Add("EMPLOYMENT_COUNSELOR_KEY", typeof(string));
        table.Columns.Add("EMPLOYMENT_COUNSELOR_SERIAL_KEY", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("RPT_MST_KEY", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("SERVICE_KIND", typeof(string));
        table.Columns.Add("HAVE_LICENSE", typeof(string));
        table.Columns.Add("COUNSELOR", typeof(int));
        table.Columns.Add("EMPLOYMENT_COUNSELOR", typeof(int));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i].Target;
            if (keys[i].Length != 12 || row.PeriodKey.Length != 12 || row.UniversityKey.Length != 12
                || row.DataSource is not ("TVEDB" or "HEDB") || row.ServiceKind is not ("Full" or "Part")
                || row.HaveLicense is not ("Y" or "N") || row.Counselor < 0 || row.EmploymentCounselor < 0)
                throw new InvalidDataException($"教8第 {row.OriginalRowNumber} 列寫入計畫無效。");
            table.Rows.Add(keys[i], 1, row.DataSource, row.PeriodKey, row.UniversityKey,
                row.ServiceKind, row.HaveLicense, row.Counselor, row.EmploymentCounselor,
                "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed class SqlTeacherEmploymentCounselorPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherEmploymentCounselorTableGateway table,
    TeacherEmploymentCounselorContractBoundary boundary,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public IReadOnlyList<TeacherEmploymentCounselorProcessRow> Commit(
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows)
    {
        if (rows.Count == 0) return [];
        boundary.ValidatePreparedNaturalKeys(rows.Select(x => x.Target).ToArray());
        using var context = factory.Create();
        var existing = table.ReadExisting(context, rows);
        var incoming = rows.Select(x => new TeacherEmploymentCounselorProcessRow(
            x.Source, "ready", "", x.Target)).ToArray();
        var stored = existing.Select(x => new TeacherEmploymentCounselorTargetRow(
            0, x.DataSource, x.PeriodKey, x.UniversityKey, x.ServiceKind, x.HaveLicense,
            x.Counselor ?? int.MinValue, x.EmploymentCounselor ?? int.MinValue)).ToArray();
        var plan = boundary.PlanAgainstExisting(incoming, stored);
        if (plan.Rows.Count != rows.Count || plan.Written + plan.Ignored != rows.Count)
            throw new InvalidDataException("教8新增／忽略筆數不守恆。");
        try
        {
            if (plan.Written > 0)
            {
                var byRow = rows.ToDictionary(x => (x.Source.DataSource, x.Source.OriginalRowNumber));
                var inserts = plan.Rows.Where(x => x.Status == "written")
                    .Select(x => byRow[(x.Original.DataSource, x.Original.OriginalRowNumber)]).ToArray();
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length)
                    throw new InvalidOperationException("教8 SEQ_RPT 配號數不符。");
                var date = _clock().ToString("yyyy/MM/dd HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture);
                table.Insert(context, inserts, keys, date);
            }
            context.Commit();
            return plan.Rows;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            // Context disposal rolls back the transaction; carry exact ignored rows to the batch result.
            throw new TeacherEmploymentCounselorSqlFaultException(
                "SQL 寫入失敗", plan.Rows, error);
        }
    }
}
