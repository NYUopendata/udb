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
using System.Text.RegularExpressions;

namespace IPWeb.AccountingImport.Cli.Teacher;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatTeacherIntegrationReadSourceStage(StatTeacherIntegrationWorksheetReader reader, IUniversityQueryService university, IStatTeacherIntegrationPeriodQueryService periods, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, StatTeacherIntegrationSource>
{
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "科系代號", "系所名稱", "專兼任", "國籍代碼", "國籍", "編制內外", "年齡組", "學歷別", "教師類別", "聘書職級", "性別", "人數"];

    public StatTeacherIntegrationSource Execute(ImportRequest request)
    {
        if (request.Target == ReportPersistenceTarget.Json)
        {
            if (string.IsNullOrWhiteSpace(request.OutputPath))
                throw new AccountingImportException([new("MissingOutputPath", "A new JSON output path is required.", null, null)]);
            if (Path.Exists(request.OutputPath))
                throw new AccountingImportException([new("OutputPathAlreadyExists", "JSON output must be a new path.", null, null)]);
        }
        var (originalPath, expectedRows, sourceSheet) = VerifiedOriginalPath(request);
        var workbook = reader.Read(request);
        if (!string.Equals(workbook.SheetName, sourceSheet, StringComparison.Ordinal)
            || !workbook.Headers.SequenceEqual(Headers, StringComparer.Ordinal)
            || workbook.Rows.Count != expectedRows)
            throw new AccountingImportException([new("NormalizedFormatMismatch", "Normalized workbook differs from the teacher manifest contract.", null, null)]);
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
    private static (string SourcePath, int DataRows, string SourceSheet) VerifiedOriginalPath(ImportRequest request)
    {
        if (!File.Exists(request.SourceManifestPath))
            throw new AccountingImportException([new("SourceManifestUnavailable", "A readable normalization manifest is required.", null, null)]);
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            var root = document.RootElement;
            var schema = root.GetProperty("schema").GetString();
            var configId = root.GetProperty("configId").GetString();
            var sourceSheet = root.GetProperty("sourceSheet").GetString();
            var path = root.GetProperty("sourcePath").GetString();
            var outputPath = root.GetProperty("outputPath").GetString();
            var dataRows = root.GetProperty("dataRowCount").GetInt32();
            var rowMapping = root.GetProperty("sourceRowMapping");
            var headerRows = root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var headers = root.GetProperty("headers").EnumerateArray().Select(x => x.GetString()).ToArray();
            var columns = root.GetProperty("columnMapping").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var allowed = root.GetProperty("allowedDataRowTransforms").EnumerateArray().ToArray();
            var applied = root.GetProperty("appliedDataRowTransforms").EnumerateArray().ToArray();
            var configHash = root.GetProperty("configSha256").GetString();
            var sourceChecksum = root.GetProperty("sourceDataChecksum").GetString();
            var dataChecksum = root.GetProperty("dataChecksum").GetString();
            var expectedChecksum = root.GetProperty("expectedDataChecksum").GetString();
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !File.Exists(path) || !File.Exists(request.FilePath)
                || schema != "ipweb.teacher.normalized-sheet.v1"
                || configId != "stat-teacher-integration-114"
                || string.IsNullOrWhiteSpace(sourceSheet)
                || (!string.IsNullOrWhiteSpace(request.SheetName) && request.SheetName != sourceSheet)
                || outputPath is null || !Path.IsPathFullyQualified(outputPath)
                || !string.Equals(Path.GetFullPath(outputPath), Path.GetFullPath(request.FilePath), StringComparison.Ordinal)
                || string.Equals(Path.GetFullPath(path), Path.GetFullPath(outputPath), StringComparison.Ordinal)
                || dataRows < 1
                || root.GetProperty("sourceDataStartRow").GetInt32() != 2
                || root.GetProperty("sourceDataEndRow").GetInt32() != dataRows + 1
                || rowMapping.GetProperty("kind").GetString() != "contiguous"
                || rowMapping.GetProperty("outputStartRow").GetInt32() != 2
                || rowMapping.GetProperty("sourceStartRow").GetInt32() != 2
                || rowMapping.GetProperty("count").GetInt32() != dataRows
                || !headerRows.SequenceEqual([1])
                || !headers.SequenceEqual(Headers, StringComparer.Ordinal)
                || !columns.SequenceEqual(Enumerable.Range(1, Headers.Length))
                || allowed.Length != 0 || applied.Length != 0
                || !IsSha256(configHash) || !IsSha256(sourceChecksum)
                || sourceChecksum != dataChecksum || dataChecksum != expectedChecksum
                || !string.Equals(Hash(path), root.GetProperty("sourceSha256").GetString(), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(Hash(request.FilePath), root.GetProperty("outputSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException();
            VerifyValidationReport(request.SourceManifestPath!, root, path, sourceSheet, configHash!);
            return (path, dataRows, sourceSheet);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException or ArgumentException or FormatException)
        {
            throw new AccountingImportException([new("SourceProvenanceMismatch", "Source and normalized workbook hashes must match the normalization manifest.", null, null)]);
        }
    }
    private static void VerifyValidationReport(string manifestPath, JsonElement manifest, string sourcePath, string sourceSheet, string configHash)
    {
        var reportPath = manifestPath.EndsWith(".manifest.json", StringComparison.Ordinal)
            ? manifestPath[..^".manifest.json".Length] + ".validation-report.json"
            : Path.Combine(Path.GetDirectoryName(manifestPath) ?? "", "validation-report.json");
        // Hash and parse the same bytes so the validated report is the report we inspect.
        var bytes = File.ReadAllBytes(reportPath);
        if (!string.Equals(Convert.ToHexString(SHA256.HashData(bytes)),
                manifest.GetProperty("validationReportSha256").GetString(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
        using var document = JsonDocument.Parse(bytes);
        var report = document.RootElement;
        if (report.GetProperty("schema").GetString() != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || !SameAbsolutePath(report.GetProperty("manifestPath").GetString(), manifestPath)
            || !SameAbsolutePath(report.GetProperty("sourcePath").GetString(), sourcePath)
            || report.GetProperty("sourceSheet").GetString() != sourceSheet
            || !string.Equals(report.GetProperty("configSha256").GetString(), configHash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
        var required = new HashSet<string>(StringComparer.Ordinal)
        {
            "source_file_unchanged", "data_row_count_preserved", "data_cell_checksum_preserved",
            "source_data_rows_match_allowed_transforms", "source_data_checksum_recorded",
            "single_header_row", "definition_sections_removed"
        };
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var check in report.GetProperty("checks").EnumerateArray())
        {
            var name = check.GetProperty("name").GetString();
            if (string.IsNullOrWhiteSpace(name) || !seen.Add(name) || !check.GetProperty("passed").GetBoolean())
                throw new InvalidDataException();
        }
        if (!required.IsSubsetOf(seen)) throw new InvalidDataException();
    }
    private static bool SameAbsolutePath(string? actual, string expected)
        => !string.IsNullOrWhiteSpace(actual) && Path.IsPathFullyQualified(actual)
            && string.Equals(Path.GetFullPath(actual), Path.GetFullPath(expected), StringComparison.Ordinal);
    private static bool IsSha256(string? value) => value is not null && Regex.IsMatch(value, "^[0-9a-fA-F]{64}$");
    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
    ErrorCollection<StatTeacherIntegrationSource> IStage<ImportRequest, ErrorCollection<StatTeacherIntegrationSource>>.Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), _ => 1, s => s.Workbook.Rows.Count, s => context!.SetSourceRowCount(s.Workbook.Rows.Count));
}
