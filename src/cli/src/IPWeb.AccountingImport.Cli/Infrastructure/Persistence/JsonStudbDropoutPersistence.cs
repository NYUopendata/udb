using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class JsonStudbDropoutPersistence : IStudbDropoutPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    public StudbDropoutPersistenceResult Commit(StudbDropoutWritePlan plan, StudbDropoutImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath", "--output is required for JSON persistence.", null, null)]);
        var outputPath = Path.GetFullPath(request.OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var result = new StudbDropoutPersistenceResult("json", plan.Rows.Count, plan.Rows.Count, false, outputPath);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new {
            schema = "ipweb.student.stat-accommodation-status.persistence-artifact.v1",
            persistence = result, writePlan = plan }, JsonOptions));
        return result;
    }
}
