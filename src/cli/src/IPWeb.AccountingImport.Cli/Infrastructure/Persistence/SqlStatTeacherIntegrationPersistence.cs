using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlStatTeacherIntegrationPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence, Func<DateTime>? clock = null) : IStatTeacherIntegrationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StatTeacherIntegrationPersistenceResult Commit(StatTeacherIntegrationWritePlan plan, ImportRequest request)
    {
        using var context = factory.Create();
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var date = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        var rows = plan.Rows.Select((r, i) => new StatTeacherIntegrationDataModel(r.RptSeq, keys[i], r.Serial,
            r.Data.PeriodKey, r.Data.DataSource, r.Data.UniversityKey, r.Data.DepartmentId, r.Data.DepartmentName,
            r.Data.NationId, r.Data.Appointment, r.Data.Age, r.Data.Employment, r.Data.Education, r.Data.TeacherType,
            r.Data.Rank, r.Data.Gender, r.Data.Count, r.HaveData, r.Active, date, r.User, r.UserSerial));
        using var table = StatTeacherIntegrationDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
}
