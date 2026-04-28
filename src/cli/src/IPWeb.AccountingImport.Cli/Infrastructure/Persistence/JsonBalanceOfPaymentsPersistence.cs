using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonBalanceOfPaymentsPersistence : IBalanceOfPaymentsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public BalanceOfPaymentsPersistenceResult Commit(BalanceOfPaymentsWritePlan writePlan, ImportRequest request)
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

        var result = new BalanceOfPaymentsPersistenceResult("json", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, outputPath, false);
        var artifact = new BalanceOfPaymentsJsonArtifact("ipweb.accounting.balance-of-payments.persistence-artifact.v1", result, writePlan);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
