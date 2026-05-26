using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonStudentInternshipInstitutionPersistence : IStudentInternshipInstitutionPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public StudentInternshipInstitutionPersistenceResult Commit(
        StudentInternshipInstitutionWritePlan writePlan,
        StudentInternshipInstitutionImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("MissingOutputPath", "--output is required when --target json is used.", null, null),
            ]);
        }

        var outputPath = Path.GetFullPath(request.OutputPath);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var preparedRowCount = writePlan.InstitutionRows.Count + writePlan.EquityRows.Count;
        var result = new StudentInternshipInstitutionPersistenceResult(
            Provider: "json",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new StudentInternshipInstitutionJsonArtifact(
            Schema: "ipweb.student.student-internship-institution.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
