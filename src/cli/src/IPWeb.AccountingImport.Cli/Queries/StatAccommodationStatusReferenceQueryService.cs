using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;
public sealed record StatAccommodationStatusReportMasterKeyDto(string Key);
public sealed record StatAccommodationStatusCountyIdDto(string Id);
public interface IStatAccommodationStatusReferenceQueryService
{
    StatAccommodationStatusReportMasterKeyDto? GetReportMasterKey(string year, string semester);
    StatAccommodationStatusCountyIdDto? GetCountyId(string name);
}

public sealed class DapperStatAccommodationStatusReferenceQueryService(IDbConnectionFactory connectionFactory) : IStatAccommodationStatusReferenceQueryService
{
    public StatAccommodationStatusReportMasterKeyDto? GetReportMasterKey(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            "SELECT TOP 1 RPT_MST_KEY FROM SYS_RPT_MST WHERE ACTIVE='Y' AND YEAR=@Year AND SEMESTER=@Semester",
            new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
    public StatAccommodationStatusCountyIdDto? GetCountyId(string name)
    {
        using var connection = connectionFactory.CreateConnection();
        var id = connection.QuerySingleOrDefault<string>(
            "SELECT TOP 1 DATA_ID FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' AND DATA_NAME=@Name", new { Name = name });
        return id is null ? null : new(id);
    }
}
