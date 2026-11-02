using Dapper;
namespace IPWeb.AccountingImport.Cli.Queries;

public interface IForeignLanguageTeacherAndStudentQueryService { string GetUniversityKey(string id); string GetSystemKeyByCode(string code); string GetSystemKeyByName(string name); string GetReportMasterKey(string year, string semester); }
public sealed class DapperForeignLanguageTeacherAndStudentQueryService(IDbConnectionFactory universityFactory, IDbConnectionFactory reportFactory) : IForeignLanguageTeacherAndStudentQueryService
{
    public string GetUniversityKey(string id) { using var connection = universityFactory.CreateConnection(); return connection.ExecuteScalar<string?>("SELECT UNIVERSITY_KEY FROM SYS_B_UNIVERSITY WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id", new { Id = id })?.Trim() ?? ""; }
    public string GetSystemKeyByCode(string code) { using var connection = universityFactory.CreateConnection(); return connection.ExecuteScalar<string?>("SELECT SYSTEM_DET_KEY FROM SYS_SYSTEM_DET WHERE SCHOOL_SYSTEM=@Code", new { Code = code })?.Trim() ?? ""; }
    public string GetSystemKeyByName(string name) { using var connection = universityFactory.CreateConnection(); return connection.ExecuteScalar<string?>("SELECT SYSTEM_DET_KEY FROM SYS_SYSTEM_DET WHERE SYSTEM_NAME=@Name", new { Name = name })?.Trim() ?? ""; }
    public string GetReportMasterKey(string year, string semester) { using var connection = reportFactory.CreateConnection(); return connection.ExecuteScalar<string?>("SELECT RPT_MST_KEY FROM SYS_RPT_MST WHERE ACTIVE='Y' AND YEAR=@Year AND SEMESTER=@Semester", new { Year = year, Semester = semester }) ?? ""; }
}
