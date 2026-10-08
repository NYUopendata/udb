using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherNonRegularSalaryExistingProjection
{
    public string UniversityKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string TeacherKind { get; set; } = "";
    public string ContractRank { get; set; } = "";
    public string AvgSalary { get; set; } = "";
    public string AvgRatio { get; set; } = "";
}

public interface ITeacherNonRegularSalaryTableGateway
{
    IReadOnlyList<TeacherNonRegularSalaryExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherNonRegularSalaryTargetRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherNonRegularSalaryTargetRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherNonRegularSalaryTableGateway : ITeacherNonRegularSalaryTableGateway
{
    public const string ExistingSql = """
        SELECT UNIVERSITY_KEY AS UniversityKey, DATA_SOURCE AS DataSource,
               TEACHER_KIND AS TeacherKind, CONTRACT_RANK AS ContractRank,
               AVG_SALARY AS AvgSalary, AVG_RATIO AS AvgRatio
        FROM dbo.MOE_TEACHER_AVG_SALARY WITH (TABLOCKX, HOLDLOCK)
        WHERE YEAR = 114 AND OFFICIAL_POST = 'Out'
          AND DATA_SOURCE = @DataSource AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherNonRegularSalaryExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherNonRegularSalaryTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherNonRegularSalaryExistingProjection>(ExistingSql,
            new { DataSource = rows[0].DataSource,
                UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherNonRegularSalaryTargetRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherNonRegularSalaryTargetRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教10配號數或交易日期不符合契約。");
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
                || row.DataSource is not ("TVEDB" or "HEDB")
                || row.TeacherKind is not ("Project" or "Technical" or "TechnicalTeacher")
                || !TeacherNonRegularSalaryContractBoundary.Ranks.Contains(row.ContractRank)
                || row.AvgSalary.Length > 10 || row.AvgRatio.Length > 10)
                throw new InvalidDataException($"教10來源第 {row.OriginalRowNumber} 列寫入計畫無效。");
            table.Rows.Add(keys[i], 1, 114, row.DataSource, row.UniversityKey, "Out",
                row.TeacherKind, row.ContractRank, row.AvgSalary, row.AvgRatio,
                "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed class SqlTeacherNonRegularSalaryPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherNonRegularSalaryTableGateway table,
    TeacherNonRegularSalaryContractBoundary boundary,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public IReadOnlyList<TeacherNonRegularSalaryProcessRow> Commit(
        IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows)
    {
        boundary.ValidatePreparedNaturalKeys(rows);
        var candidates = rows.Where(x => x.Status == "ready").SelectMany(x => x.Targets).ToArray();
        if (candidates.Length == 0) return rows;
        using var context = factory.Create();
        TeacherNonRegularSalaryWritePlan? plan = null;
        try
        {
            var existing = table.ReadExisting(context, candidates).Select(x =>
                new TeacherNonRegularSalaryTargetRow(0, "", x.UniversityKey,
                    x.DataSource, x.TeacherKind, x.ContractRank, x.AvgSalary ?? "", x.AvgRatio ?? "")).ToArray();
            plan = boundary.PlanAgainstExisting(rows, existing);
            var inserts = plan.Rows.SelectMany(row => row.Ranks
                .Where(rank => rank.Status == "written")
                .Select(rank => row.Targets.Single(target => target.ContractRank == rank.Rank))).ToArray();
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length) throw new InvalidOperationException("教10 SEQ_RPT 配號數不符。");
                var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture);
                table.Insert(context, inserts, keys, trxDate);
            }
            context.Commit();
            return plan.Rows;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new TeacherNonRegularSalarySqlFaultException("SQL 寫入失敗", plan?.Rows ?? rows, ex);
        }
    }
}

public sealed class TeacherNonRegularSalarySqlFaultException(
    string message, IReadOnlyList<TeacherNonRegularSalaryProcessRow> plannedRows,
    Exception inner) : Exception(message, inner)
{
    public IReadOnlyList<TeacherNonRegularSalaryProcessRow> PlannedRows { get; } = plannedRows;
}
