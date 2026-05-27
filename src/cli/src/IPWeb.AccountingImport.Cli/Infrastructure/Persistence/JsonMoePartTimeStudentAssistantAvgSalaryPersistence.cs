using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonMoePartTimeStudentAssistantAvgSalaryPersistence : IMoePartTimeStudentAssistantAvgSalaryPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public MoePartTimeStudentAssistantAvgSalaryPersistenceResult Commit(
        MoePartTimeStudentAssistantAvgSalaryWritePlan writePlan,
        MoePartTimeStudentAssistantAvgSalaryImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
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

        var result = new MoePartTimeStudentAssistantAvgSalaryPersistenceResult(
            Provider: "json",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new MoePartTimeStudentAssistantAvgSalaryJsonArtifact(
            Schema: "ipweb.student.student-moe-part-time-student-assistant-avg-salary.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
