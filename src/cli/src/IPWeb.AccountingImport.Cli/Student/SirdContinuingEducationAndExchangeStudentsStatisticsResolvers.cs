using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(IDbConnectionFactory connectionFactory)
    : ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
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
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var token = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{token}'.", sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory)
    : ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
{
    public string Mode => "Dapper";

    public string Resolve(int year, int semester, int sourceRowNumber)
    {
        try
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

            if (!string.IsNullOrWhiteSpace(key))
            {
                return key.Trim();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year.ToString()),
        ]);
    }
}
