using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(IDbConnectionFactory connectionFactory)
    : ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver
{
    public string Mode => "Dapper";

    public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
    {
        try
        {
            using var connection = connectionFactory.CreateConnection();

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
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName.ToString()),
            ]);
        }

        var token = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemName.Trim()} / {educationSystemCode.Trim()}"
            : educationSystemName.Trim();
        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{token}'.", sourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName.ToString()),
        ]);
    }
}
