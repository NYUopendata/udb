using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(IDbConnectionFactory connectionFactory)
    : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
{
    public string Mode => "Dapper";

    public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
    {
        try
        {
            using var connection = connectionFactory.CreateConnection();
            if (!string.IsNullOrWhiteSpace(educationSystemCode))
            {
                var byCode = connection.QueryFirstOrDefault<ResolvedEduSystem>(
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
                    return byCode with
                    {
                        Key = byCode.Key.Trim(),
                        Id = byCode.Id.Trim(),
                        Name = byCode.Name.Trim(),
                    };
                }
            }

            var byName = connection.QueryFirstOrDefault<ResolvedEduSystem>(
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
                return byName with
                {
                    Key = byName.Key.Trim(),
                    Id = byName.Id.Trim(),
                    Name = byName.Name.Trim(),
                };
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName.ToString()),
            ]);
        }

        var token = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{token}'.", sourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName.ToString()),
        ]);
    }
}
