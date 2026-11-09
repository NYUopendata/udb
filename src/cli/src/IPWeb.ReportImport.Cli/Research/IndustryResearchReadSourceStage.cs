using System.Collections.Frozen;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IP.Report.Domain.Shared;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ReportImport.Cli.Research;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class IndustryResearchReadSourceStage(IUniversityQueryService universities, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, IndustryResearchSource>
{
    public IndustryResearchSource Execute(ImportRequest request)
    {
        if(request.Target==ReportPersistenceTarget.Json && !string.IsNullOrWhiteSpace(request.OutputPath) &&
            (File.Exists(request.OutputPath) || Directory.Exists(request.OutputPath) || new FileInfo(request.OutputPath).LinkTarget is not null))
            throw Failure("OutputInputCollision","JSON output must be a new path; existing files, directories and links cannot be overwritten.");
        var sourceIdentity=ReadSourceIdentity(request);
        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbook = document.WorkbookPart ?? throw Failure("InvalidWorkbook", "Workbook part is missing.");
        var sheets = workbook.Workbook?.Sheets?.Elements<Sheet>().ToArray() ?? [];
        var sheet = request.SheetName is null ? sheets.FirstOrDefault() : sheets.SingleOrDefault(s => s.Name?.Value == request.SheetName);
        if (sheet?.Id?.Value is null) throw Failure("SheetNotFound", "Expected worksheet was not found.");
        var worksheet = (WorksheetPart)workbook.GetPartById(sheet.Id.Value);
        var physicalRows = worksheet.Worksheet?.Descendants<Row>().ToArray() ?? [];
        if (physicalRows.Length == 0) throw Failure("MissingHeaderRow", "Header row is missing.");
        var headers = ReadCells(workbook, physicalRows[0]);
        // Protect reference lookup before the pure Validate stage; no business parsing here.
        if (!headers.SequenceEqual(IndustryResearchValidateStage.Headers))
            throw Failure("InvalidHeaders", "Expected sixteen legacy columns in declared order.");
        var rows = new List<WorksheetRow>();
        foreach (var physicalRow in physicalRows.Skip(1))
        {
            if (physicalRow.Elements<Cell>().All(IsPhysicalBlank)) break;
            var cells = ReadCells(workbook, physicalRow);
            if (cells.Count > 16) throw Failure("InvalidRowWidth", "Unexpected trailing cells.");
            var padded = Enumerable.Range(0,16).Select(i => i < cells.Count ? cells[i] : string.Empty).ToArray();
            rows.Add(new((int)(physicalRow.RowIndex?.Value ?? 0), Array.AsReadOnly(padded)));
        }
        var keys = new Dictionary<string,string?>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var code = UniversityCode.FromText(row.Cells[1]).Value;
            if (keys.ContainsKey(code)) continue;
            try { keys.Add(code, universities.GetUniversityKey(code)?.UNIVERSITY_KEY); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Failure("UniversityLookupUnavailable", "School lookup failed or returned ambiguous candidates."); }
        }
        return new(sourceIdentity.Path, headers, rows.AsReadOnly(), keys.ToFrozenDictionary(StringComparer.Ordinal))
        {
            SourceSheet = sourceIdentity.Sheet,
            NormalizedPath = Path.GetFullPath(request.FilePath),
            NormalizedSheet = sheet.Name?.Value,
            DeclaredSourceRows = sourceIdentity.Rows,
        };
    }

    private sealed record SourceIdentity(string Path, string? Sheet, IReadOnlyDictionary<int, IReadOnlyList<int>> Rows);

    private static SourceIdentity ReadSourceIdentity(ImportRequest request)
    {
        try
        {
            if(string.IsNullOrWhiteSpace(request.SourceManifestPath)) throw new InvalidDataException();
            using var manifest=JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            var root=manifest.RootElement;
            var source=root.GetProperty("sourcePath").GetString();
            if(string.IsNullOrWhiteSpace(source) || !Path.IsPathFullyQualified(source)) throw new InvalidDataException();
            if(!MatchesHash(source,root.GetProperty("sourceSha256").GetString()) ||
               !MatchesHash(request.FilePath,root.GetProperty("outputSha256").GetString())) throw new InvalidDataException();
            var sourceSheet = root.TryGetProperty("sourceSheet", out var sheet) && sheet.ValueKind == JsonValueKind.String
                ? sheet.GetString() : null;
            return new(source, sourceSheet, ReadDeclaredRows(root));
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException or ArgumentException or OverflowException or FormatException)
        { throw Failure("InvalidSourceManifest","Manifest must bind readable original source and normalized output with matching SHA-256 hashes."); }
    }

    private static IReadOnlyDictionary<int, IReadOnlyList<int>> ReadDeclaredRows(JsonElement root)
    {
        var result = new Dictionary<int, IReadOnlyList<int>>();
        if (!root.TryGetProperty("sourceRowMapping", out var mapping)) return result.ToFrozenDictionary();
        var kind = mapping.GetProperty("kind").GetString();
        if (kind == "unknown") return result.ToFrozenDictionary();
        if (kind == "contiguous")
        {
            var outputStart = mapping.GetProperty("outputStartRow").GetInt32();
            var sourceStart = mapping.GetProperty("sourceStartRow").GetInt32();
            var count = mapping.GetProperty("count").GetInt32();
            if (outputStart < 1 || sourceStart < 1 || count < 0) throw new InvalidDataException();
            for (var i = 0; i < count; i++)
                result.Add(checked(outputStart + i), Array.AsReadOnly(new[] { checked(sourceStart + i) }));
        }
        else if (kind == "explicit")
        {
            foreach (var entry in mapping.GetProperty("rows").EnumerateArray())
            {
                var outputRow = entry.GetProperty("outputRow").GetInt32();
                var sourceRows = entry.GetProperty("sourceRows").EnumerateArray().Select(v => v.GetInt32()).ToArray();
                if (outputRow < 1 || sourceRows.Length == 0 || sourceRows.Any(n => n < 1) || sourceRows.Distinct().Count() != sourceRows.Length)
                    throw new InvalidDataException();
                result.Add(outputRow, Array.AsReadOnly(sourceRows));
            }
        }
        else throw new InvalidDataException();
        return result.ToFrozenDictionary();
    }

    private static bool MatchesHash(string path,string? expected)
    {
        using var stream=File.OpenRead(path);
        return string.Equals(Convert.ToHexString(SHA256.HashData(stream)),expected,StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPhysicalBlank(Cell cell)
        => cell.CellValue is null && cell.InlineString is null && cell.CellFormula is null;

    private static IReadOnlyList<string> ReadCells(WorkbookPart workbook, Row row)
    {
        var cells = new SortedDictionary<int,string>();
        foreach (var cell in row.Elements<Cell>())
        {
            var index = 0;
            foreach (var c in (cell.CellReference?.Value ?? "A").TakeWhile(char.IsLetter)) index = checked(index * 26 + char.ToUpperInvariant(c) - 'A' + 1);
            var text = cell.CellValue?.InnerText ?? string.Empty;
            if (cell.DataType?.Value == CellValues.SharedString)
                text = workbook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().ElementAt(int.Parse(text,CultureInfo.InvariantCulture)).InnerText ?? string.Empty;
            else if (cell.DataType?.Value == CellValues.InlineString) text = cell.InlineString?.InnerText ?? string.Empty;
            else if (cell.DataType?.Value == CellValues.Boolean) text = text == "1" ? "TRUE" : "FALSE";
            else if (cell.DataType is null && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)) text = number.ToString(CultureInfo.CurrentCulture);
            cells[Math.Max(index - 1,0)] = text;
        }
        return Array.AsReadOnly(Enumerable.Range(0,cells.Count == 0 ? 0 : cells.Keys.Max()+1).Select(i => cells.GetValueOrDefault(i,string.Empty)).ToArray());
    }

    private static AccountingImportException Failure(string code, string message) => new([new(code,message,null,null)]);

    ErrorCollection<IndustryResearchSource> IStage<ImportRequest,ErrorCollection<IndustryResearchSource>>.Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource",Execute,input,context ?? throw new InvalidOperationException("Context required."), _=>1,x=>x.Rows.Count,
            x=>context!.SetSourceRowCount(x.Rows.Count));
}
