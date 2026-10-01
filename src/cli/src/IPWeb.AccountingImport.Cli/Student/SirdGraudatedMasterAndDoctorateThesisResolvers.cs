using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(ISirdGraudatedMasterAndDoctorateThesisReferenceQueryService queryService)
    : ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver
{
    public DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(IDbConnectionFactory connectionFactory)
        : this(new DapperSirdGraudatedMasterAndDoctorateThesisReferenceQueryService(connectionFactory)) { }

    public string Mode => "Dapper";

    public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
    {
        try
        {
            var resolved = queryService.GetEducationSystem(educationSystemCode, educationSystemName);
            if (resolved is not null && !string.IsNullOrWhiteSpace(resolved.Key))
            {
                return new ResolvedEduSystem(resolved.Key.Trim(), resolved.Id.Trim(), resolved.Name.Trim());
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
