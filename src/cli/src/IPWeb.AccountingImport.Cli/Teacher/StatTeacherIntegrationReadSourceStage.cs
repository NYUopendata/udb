using IPWeb.AccountingImport.Contracts.Teacher;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using System.Security.Cryptography;
using System.Text.Json;
using System.Collections.ObjectModel;

namespace IPWeb.AccountingImport.Cli.Teacher;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatTeacherIntegrationReadSourceStage(StatTeacherIntegrationWorksheetReader reader, IUniversityQueryService university, IStatTeacherIntegrationPeriodQueryService periods, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, StatTeacherIntegrationSource>
{
    public StatTeacherIntegrationSource Execute(ImportRequest request)
    {
        var originalPath = VerifiedOriginalPath(request);
        if (request.Target == ReportPersistenceTarget.Json)
        {
            if (string.IsNullOrWhiteSpace(request.OutputPath))
                throw new AccountingImportException([new("MissingOutputPath", "A new JSON output path is required.", null, null)]);
            if (Path.Exists(request.OutputPath))
                throw new AccountingImportException([new("OutputPathAlreadyExists", "JSON output must be a new path.", null, null)]);
        }
        var workbook = reader.Read(request);
        var keys = new Dictionary<string, string?>(StringComparer.Ordinal);
        var schoolIndex = workbook.Headers.ToList().FindIndex(h => h.Trim() == "學校代碼");
        if (schoolIndex >= 0)
            foreach (var row in workbook.Rows)
            {
                var code = (schoolIndex < row.Cells.Count ? row.Cells[schoolIndex].Trim() : "").PadLeft(4, '0');
                if (!keys.ContainsKey(code)) keys.Add(code, university.GetUniversityKey(code)?.UNIVERSITY_KEY);
            }
        return new(workbook, originalPath, new ReadOnlyDictionary<string, string?>(keys), Array.AsReadOnly(periods.ReadPeriods().ToArray()));
    }
    private static string VerifiedOriginalPath(ImportRequest request)
    {
        if (!File.Exists(request.SourceManifestPath))
            throw new AccountingImportException([new("SourceManifestUnavailable", "A readable normalization manifest is required.", null, null)]);
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            var root = document.RootElement;
            var path = root.GetProperty("sourcePath").GetString();
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !File.Exists(path) || !File.Exists(request.FilePath)
                || !string.Equals(Hash(path), root.GetProperty("sourceSha256").GetString(), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(Hash(request.FilePath), root.GetProperty("outputSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException();
            return path;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new AccountingImportException([new("SourceProvenanceMismatch", "Source and normalized workbook hashes must match the normalization manifest.", null, null)]);
        }
    }
    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
    ErrorCollection<StatTeacherIntegrationSource> IStage<ImportRequest, ErrorCollection<StatTeacherIntegrationSource>>.Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), _ => 1, s => s.Workbook.Rows.Count, s => context!.SetSourceRowCount(s.Workbook.Rows.Count));
}
