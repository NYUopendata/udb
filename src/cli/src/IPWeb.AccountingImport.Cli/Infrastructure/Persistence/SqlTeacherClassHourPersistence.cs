using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public interface ITeacherClassHourTableGateway
{
    bool BatchExists(IAccountingDbContext context, string year, string semester, string dataSource);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherClassHourTargetRow> rows, string[] keys, string trxDate);
}

public sealed class SqlTeacherClassHourPersistence(
    IAccountingDbContextFactory factory,
    ISysSequenceService sequence,
    ITeacherClassHourTableGateway table,
    Func<DateTime>? clock = null) : ITeacherClassHourPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public int Commit(TeacherClassHourWritePlan plan)
    {
        if (plan.TableName != "SIRD_TEACHER_STATISTICS" || plan.Rows.Count == 0)
            throw new InvalidDataException("Invalid class hour write plan.");
        var reportKey = plan.Rows[0].RptMstKey;
        if (string.IsNullOrWhiteSpace(reportKey)
            || plan.Rows.Any(r => r.RptMstKey != reportKey || r.DataSource != plan.DataSource
                || r.Year != plan.Year || r.Semester != plan.Semester || r.Columns?.Count != 45))
            throw new InvalidDataException("Class hour write plan contains incomplete or mixed target rows.");
        using var context = factory.Create();
        if (table.BatchExists(context, plan.Year, plan.Semester, plan.DataSource))
            throw new InvalidDataException("This class hour year, semester and source batch already exists.");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw new InvalidOperationException("SEQ_RPT returned an unexpected key count.");
        var date = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        table.Insert(context, plan.Rows, keys, date);
        context.Commit();
        return plan.Rows.Count;
    }
}
