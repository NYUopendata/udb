using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoEducationSystemDto(string Key, string Id, string Name);

public interface ISirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService
{
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName);
}

public sealed class DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService(IDbConnectionFactory connectionFactory) : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName)
    {
        using var connection = connectionFactory.CreateConnection();
        if (!string.IsNullOrWhiteSpace(educationSystemCode))
        {
            var byCode = connection.QueryFirstOrDefault<SirdCollegeGrandPeopleStatisticsAndDegreeInfoEducationSystemDto>(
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

        var byName = connection.QueryFirstOrDefault<SirdCollegeGrandPeopleStatisticsAndDegreeInfoEducationSystemDto>(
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
}
