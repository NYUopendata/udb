using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsEducationSystemDto(string Key, string Id, string Name);

public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsReportMasterKeyDto(string Key);

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService
{
    SirdContinuingEducationAndExchangeStudentsStatisticsEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName);
    SirdContinuingEducationAndExchangeStudentsStatisticsReportMasterKeyDto? GetReportMasterKey(int year, int semester);
}

public sealed class DapperSirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService(IDbConnectionFactory connectionFactory) : ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName)
    {
        using var connection = connectionFactory.CreateConnection();
        if (!string.IsNullOrWhiteSpace(educationSystemCode))
        {
            var byCode = connection.QueryFirstOrDefault<SirdContinuingEducationAndExchangeStudentsStatisticsEducationSystemDto>(
                """
                SELECT TOP 1
                    SYSTEM_DET_KEY AS [Key],
                    SCHOOL_SYSTEM AS [Id],
                    SYSTEM_NAME AS [Name]
                FROM SYS_SYSTEM_DET
                WHERE LTRIM(RTRIM(SCHOOL_SYSTEM)) = @Code
                ORDER BY SYSTEM_DET_KEY
                """,
                new { Code = educationSystemCode.Trim() });

            if (byCode is not null &&
                !string.IsNullOrWhiteSpace(byCode.Key))
            {
                return byCode;
            }
        }

        var byName = connection.QueryFirstOrDefault<SirdContinuingEducationAndExchangeStudentsStatisticsEducationSystemDto>(
            """
            SELECT TOP 1
                SYSTEM_DET_KEY AS [Key],
                SCHOOL_SYSTEM AS [Id],
                SYSTEM_NAME AS [Name]
            FROM SYS_SYSTEM_DET
            WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name
            ORDER BY SYSTEM_DET_KEY
            """,
            new { Name = educationSystemName.Trim() });

        if (byName is not null &&
            !string.IsNullOrWhiteSpace(byName.Key))
        {
            return byName;
        }
        return null;
    }

    public SirdContinuingEducationAndExchangeStudentsStatisticsReportMasterKeyDto? GetReportMasterKey(int year, int semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
            SELECT TOP 1 RPT_MST_KEY
            FROM SYS_RPT_MST
            WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'
            ORDER BY RPT_MST_KEY
            """,
            new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
}
