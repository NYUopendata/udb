using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherPrivateInsideSalaryExistingProjection
{
    public string UniversityKey { get; set; } = "";
    public string ContractRank { get; set; } = "";
    public string AvgSalary { get; set; } = "";
    public string AvgRatio { get; set; } = "";
}

public interface ITeacherPrivateInsideSalaryTableGateway
{
    IReadOnlyList<TeacherPrivateInsideSalaryExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherPrivateInsideSalaryTableGateway : ITeacherPrivateInsideSalaryTableGateway
{
    public const string ExistingSql = """
        SELECT UNIVERSITY_KEY AS UniversityKey, CONTRACT_RANK AS ContractRank,
               AVG_SALARY AS AvgSalary, AVG_RATIO AS AvgRatio
        FROM dbo.MOE_TEACHER_AVG_SALARY WITH (TABLOCKX, HOLDLOCK)
        WHERE YEAR = 114 AND DATA_SOURCE = 'MOE' AND OFFICIAL_POST = 'In'
          AND TEACHER_KIND = 'Normal' AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherPrivateInsideSalaryExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> rows)
        => context.Connection.Query<TeacherPrivateInsideSalaryExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教9配號數或交易日期不符合契約。");
        var table = new DataTable("dbo.MOE_TEACHER_AVG_SALARY");
        table.Columns.Add("NON_REGULAR_AVG_SALARY_KEY", typeof(string));
        table.Columns.Add("NON_REGULAR_AVG_SALARY_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("OFFICIAL_POST", typeof(string));
        table.Columns.Add("TEACHER_KIND", typeof(string));
        table.Columns.Add("CONTRACT_RANK", typeof(string));
        table.Columns.Add("AVG_SALARY", typeof(string));
        table.Columns.Add("AVG_RATIO", typeof(string));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (keys[i].Length != 12 || row.UniversityKey.Length != 12
                || !TeacherPrivateInsideSalaryContractBoundary.Ranks.Contains(row.ContractRank)
                || row.AvgSalary.Length > 10 || row.AvgRatio.Length > 10)
                throw new InvalidDataException($"教9第 {row.OriginalRowNumber} 列寫入計畫無效。");
            table.Rows.Add(keys[i], 1, 114, "MOE", row.UniversityKey, "In", "Normal",
                row.ContractRank, row.AvgSalary, row.AvgRatio, "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed class SqlTeacherPrivateInsideSalaryPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherPrivateInsideSalaryTableGateway table,
    TeacherPrivateInsideSalaryContractBoundary boundary,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> Commit(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows)
    {
        boundary.ValidatePreparedNaturalKeys(rows);
        var candidates = rows.Where(x => x.Status == "ready").SelectMany(x => x.Targets).ToArray();
        if (candidates.Length == 0) return rows;
        using var context = factory.Create();
        TeacherPrivateInsideSalaryWritePlan? plan = null;
        try
        {
            var existing = table.ReadExisting(context, candidates).Select(x =>
                new TeacherPrivateInsideSalaryTargetRow(0, "", x.UniversityKey,
                    x.ContractRank, x.AvgSalary ?? "", x.AvgRatio ?? "")).ToArray();
            plan = boundary.PlanAgainstExisting(rows, existing);
            if (plan.Rows.Count != rows.Count || plan.Written + plan.Ignored + plan.Rejected != rows.Count * 4)
                throw new InvalidDataException("教9新增／忽略／拒絕職級數不守恆。");
            var inserts = plan.Rows.SelectMany(x => x.RankResults ?? [])
                .Where(x => x.Status == "written").Select(x => x.Target).ToArray();
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length)
                    throw new InvalidOperationException("教9 SEQ_RPT 配號數不符。");
                var date = _clock().ToString("yyyy/MM/dd HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture);
                table.Insert(context, inserts, keys, date);
            }
            context.Commit();
            return plan.Rows;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            throw new TeacherPrivateInsideSalarySqlFaultException("SQL 寫入失敗", plan?.Rows ?? rows, error);
        }
    }
}
