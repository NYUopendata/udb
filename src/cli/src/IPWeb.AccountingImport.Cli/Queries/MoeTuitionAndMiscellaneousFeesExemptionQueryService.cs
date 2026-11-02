using Dapper;
namespace IPWeb.AccountingImport.Cli.Queries;

public interface IMoeTuitionAndMiscellaneousFeesExemptionQueryService
{
    string GetUniversityKey(string id);
    string GetReportMasterKey(string year, string semester);
}
public sealed class DapperMoeTuitionAndMiscellaneousFeesExemptionQueryService(IDbConnectionFactory universityFactory, IDbConnectionFactory reportFactory) : IMoeTuitionAndMiscellaneousFeesExemptionQueryService
{
    public string GetUniversityKey(string id)
    {
        using var connection = universityFactory.CreateConnection();
        return connection.ExecuteScalar<string?>("SELECT UNIVERSITY_KEY FROM SYS_B_UNIVERSITY WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id", new { Id = id })?.Trim() ?? "";
    }
    public string GetReportMasterKey(string year, string semester)
    {
        using var connection = reportFactory.CreateConnection();
        return connection.ExecuteScalar<string?>("SELECT RPT_MST_KEY FROM SYS_RPT_MST WHERE ACTIVE='Y' AND YEAR=@Year AND SEMESTER=@Semester", new { Year = year, Semester = semester }) ?? "";
    }
}
