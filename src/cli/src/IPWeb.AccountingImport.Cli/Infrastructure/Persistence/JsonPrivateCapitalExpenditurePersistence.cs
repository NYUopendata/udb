using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonPrivateCapitalExpenditurePersistence : IPrivateCapitalExpenditurePersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public PrivateCapitalExpenditurePersistenceResult Commit(PrivateCapitalExpenditureWritePlan writePlan, ImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new AccountingImportException(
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

        var result = new PrivateCapitalExpenditurePersistenceResult("json", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, outputPath, false);
        var artifact = new PrivateCapitalExpenditureJsonArtifact("ipweb.accounting.private-capital-expenditure.persistence-artifact.v1", result, writePlan);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
