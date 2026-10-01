using Dapper;
namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record SirdGraudatedMasterAndDoctorateThesisEducationSystemDto(string Key, string Id, string Name);
public interface ISirdGraudatedMasterAndDoctorateThesisReferenceQueryService
{
    SirdGraudatedMasterAndDoctorateThesisEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName);
}
public sealed class DapperSirdGraudatedMasterAndDoctorateThesisReferenceQueryService(IDbConnectionFactory connectionFactory) : ISirdGraudatedMasterAndDoctorateThesisReferenceQueryService
{
    public SirdGraudatedMasterAndDoctorateThesisEducationSystemDto? GetEducationSystem(string? educationSystemCode, string educationSystemName)
    {
        using var connection = connectionFactory.CreateConnection();
        var byName = connection.QueryFirstOrDefault<SirdGraudatedMasterAndDoctorateThesisEducationSystemDto>(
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
        if (byName is not null && !string.IsNullOrWhiteSpace(byName.Key))
        {
            return byName;
        }
        if (!string.IsNullOrWhiteSpace(educationSystemCode))
        {
            var byCode = connection.QueryFirstOrDefault<SirdGraudatedMasterAndDoctorateThesisEducationSystemDto>(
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
            if (byCode is not null && !string.IsNullOrWhiteSpace(byCode.Key))
            {
                return byCode;
            }
        }
        return null;
    }
}
