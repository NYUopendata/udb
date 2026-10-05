using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdAssistancesForStudentPersistence : ISirdAssistancesForStudentPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath", "--output is required for JSON persistence.", null, null)]);
        var outputPath = Path.GetFullPath(request.OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var result = new SirdAssistancesForStudentPersistenceResult("json", plan.Rows.Count, plan.Rows.Count, false, outputPath);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new
        {
            schema = "ipweb.student.sird-assistances-for-student.persistence-artifact.v1",
            persistence = result,
            writePlan = plan
        }, JsonOptions));
        return result;
    }
}
