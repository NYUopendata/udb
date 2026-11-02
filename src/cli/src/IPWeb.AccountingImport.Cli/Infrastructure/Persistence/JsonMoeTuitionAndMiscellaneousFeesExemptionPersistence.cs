using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonMoeTuitionAndMiscellaneousFeesExemptionPersistence : IMoeTuitionAndMiscellaneousFeesExemptionPersistence
{
    public MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Commit(MoeTuitionAndMiscellaneousFeesExemptionWritePlan plan, ImportRequest request)
    {
        if (!plan.DryRun || request.Target != ReportPersistenceTarget.Json)
            throw new AccountingImportException([new("PersistenceTargetMismatch", "JSON requires a preview plan.", null, null)]);
        if (string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath", "JSON output required.", null, null)]);
        var path = Path.GetFullPath(request.OutputPath);
        if (new[]
        {
            plan.OriginalPath,
            request.FilePath,
            request.SourceManifestPath
        }.Where(p => !string.IsNullOrWhiteSpace(p)).Any(p => string.Equals(Path.GetFullPath(p!), path, StringComparison.Ordinal)) || File.Exists(path) || Directory.Exists(path) || new FileInfo(path).LinkTarget is not null)
            throw new AccountingImportException([new("OutputInputCollision", "Output must be a new path.", null, null)]);
        var result = new MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult("json", plan.Rows.Count, 0, path, false);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new { schema = "ipweb.school.tuition-and-miscellaneous-fees-exemption.persistence-artifact.v1", persistence = result, writePlan = plan }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        return result;
    }
}
