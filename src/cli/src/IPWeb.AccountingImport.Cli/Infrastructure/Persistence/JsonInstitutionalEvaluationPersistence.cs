using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Evaluation;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonInstitutionalEvaluationPersistence : IInstitutionalEvaluationPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public InstitutionalEvaluationPersistenceResult Commit(
        InstitutionalEvaluationWritePlan writePlan,
        InstitutionalEvaluationImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new InstitutionalEvaluationImportException(
            [new InstitutionalEvaluationValidationIssue("MissingOutputPath", "--output is required when --target json is used.", null, null)]);
        }

        var outputPath = Path.GetFullPath(request.OutputPath);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
        var result = new InstitutionalEvaluationPersistenceResult("json", writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Count, outputPath, false);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new InstitutionalEvaluationJsonArtifact(
            "ipweb.evaluation.institutional-evaluation.persistence-artifact.v1", result, writePlan), JsonOptions));
        return result;
    }
}
