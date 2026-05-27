using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonMoePartTimeStudentAssistantImplementationPersistence : IMoePartTimeStudentAssistantImplementationPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public MoePartTimeStudentAssistantImplementationPersistenceResult Commit(
        MoePartTimeStudentAssistantImplementationWritePlan writePlan,
        MoePartTimeStudentAssistantImplementationImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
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

        var result = new MoePartTimeStudentAssistantImplementationPersistenceResult(
            Provider: "json",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new MoePartTimeStudentAssistantImplementationJsonArtifact(
            Schema: "ipweb.student.student-moe-part-time-student-assistant-implementation.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
