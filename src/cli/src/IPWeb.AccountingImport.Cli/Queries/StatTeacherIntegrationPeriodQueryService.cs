using Dapper;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.Cli.Queries;

public interface IStatTeacherIntegrationPeriodQueryService
{
    IReadOnlyList<StatTeacherIntegrationPeriod> ReadPeriods();
}

public sealed class StatTeacherIntegrationPeriodQueryService(IDbConnectionFactory factory) : IStatTeacherIntegrationPeriodQueryService
{
    public const string Sql = "SELECT PERIOD_KEY AS PeriodKey, CONVERT(varchar(11), [YEAR]) AS Year, CONVERT(varchar(11), SEMESTER) AS Semester FROM sys_b_period ORDER BY PERIOD_KEY";
    public IReadOnlyList<StatTeacherIntegrationPeriod> ReadPeriods()
    {
        using var connection = factory.CreateConnection();
        return Array.AsReadOnly(connection.Query<StatTeacherIntegrationPeriod>(Sql).ToArray());
    }
}
