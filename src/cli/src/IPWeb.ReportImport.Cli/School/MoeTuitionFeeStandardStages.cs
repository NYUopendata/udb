using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.School;
[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoeTuitionFeeStandardReadSourceStage(IUniversityQueryService universities, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MoeTuitionFeeStandardSource>
{
    private static readonly string[] FlatHeaders = ["原始列號", "學年度", "學校代碼", "來源分類欄名", "費用"];

    public MoeTuitionFeeStandardSource Execute(ImportRequest input)
    {
        (string Original, Dictionary<int, string> Headers, List<MoeTuitionFeeStandardSourceRow> Rows) normalized;
        try { normalized = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "正規化輸入、mapping、manifest 與原列對帳不一致。"); }
        // Every format/provenance/ledger check completes before any reference query.
        var cache = new Dictionary<string, string>(StringComparer.Ordinal);
        var rows = new List<MoeTuitionFeeStandardSourceRow>();
        var missingUniversity = new List<ValidationIssue>();
        foreach (var row in normalized.Rows)
        {
            var code = row.Cells.Single(c => c.Column == 1).Value.Trim().Replace('\u00a0', ' ');
            if (!cache.TryGetValue(code, out var key))
            {
                try { cache[code] = key = universities.GetUniversityKey(code)?.UNIVERSITY_KEY ?? ""; }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                { throw Fail("UniversityLookupUnavailable", "學校參照不可用或有歧義。"); }
            }
            if (string.IsNullOrWhiteSpace(key))
                missingUniversity.Add(new("UniversityLookupNotFound", "學校代碼查無有效學校（ACTIVE 且非舊校），不可寫入空的學校 key。", row.RowNumber, "學校代碼"));
            rows.Add(row with { UniversityKey = key });
        }
        if (missingUniversity.Count > 0) throw new AccountingImportException(missingUniversity);
        return new(normalized.Original, normalized.Headers, rows, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
    }

    private static (string Original, Dictionary<int, string> Headers, List<MoeTuitionFeeStandardSourceRow> Rows) ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        var original = root.GetProperty("sourcePath").GetString()!;
        var output = root.GetProperty("outputPath").GetString()!;
        var configPath = root.GetProperty("configPath").GetString()!;
        if (root.GetProperty("schema").GetString() != "ipweb.school.normalized-sheet.v1" || root.GetProperty("normalizationMode").GetString() != "unpivot" ||
            new[] { original, output, configPath, input.SourceManifestPath! }.Any(p => !Path.IsPathFullyQualified(p) || HasSymlink(p)) || original == output ||
            Path.GetFullPath(input.FilePath) != output || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) ||
            !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !HashMatches(configPath, root.GetProperty("configSha256").GetString()))
            throw new InvalidDataException("Unverified source/config/output binding.");
        using var config = JsonDocument.Parse(File.ReadAllText(configPath));
        var id = root.GetProperty("configId").GetString();
        if (config.RootElement.GetProperty("schema").GetString() != "ipweb.school.normalization-config.v1" ||
            id is not ("school-moe-tuition-fee-standard-hedb" or "school-moe-tuition-fee-standard-moe-technical"))
            throw new InvalidDataException("Unknown normalized profile.");
        var mappings = config.RootElement.GetProperty("mappings").EnumerateArray().Where(m => m.GetProperty("id").GetString() == id).ToArray();
        if (mappings.Length != 1 || !JsonElement.DeepEquals(mappings[0], root.GetProperty("configMapping")))
            throw new InvalidDataException("Mapping differs.");
        var mapping = mappings[0];
        var sheetName = root.GetProperty("outputSheet").GetString();
        if (sheetName != root.GetProperty("sourceSheet").GetString() || sheetName != mapping.GetProperty("sheetName").GetString() ||
            (input.SheetName is not null && input.SheetName != sheetName) ||
            !Strings(root.GetProperty("headers")).SequenceEqual(FlatHeaders) || !Strings(mapping.GetProperty("headers")).SequenceEqual(FlatHeaders))
            throw new InvalidDataException("Fixed worksheet/header binding differs.");
        var policy = mapping.GetProperty("unpivot");
        var ids = policy.GetProperty("idColumns").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        var valueColumns = policy.GetProperty("valueColumns").EnumerateArray().Select(x => x.GetInt32()).ToHashSet();
        var rawHeaders = Strings(mapping.GetProperty("sourceHeaders")[0]);
        if (ids.Length != 2 || ids.Distinct().Count() != 2 || valueColumns.Count == 0 || ids.Any(valueColumns.Contains) ||
            ids.Concat(valueColumns).Any(c => c < 1 || c > rawHeaders.Length) ||
            policy.GetProperty("formulaPolicy").GetString() != "reject" || policy.GetProperty("mergedPolicy").GetString() != "reject" ||
            policy.GetProperty("blankTailPolicy").GetString() != "stop-when-blank-column-index-exceeds-physical-cell-count")
            throw new InvalidDataException("Unpivot policy differs.");
        using var doc = SpreadsheetDocument.Open(input.FilePath, false);
        var book = doc.WorkbookPart ?? throw new InvalidDataException("Missing workbook.");
        var selected = book.Workbook.Sheets!.Elements<Sheet>().Single(s => s.Name?.Value == sheetName);
        var sheet = (WorksheetPart)book.GetPartById(selected.Id!.Value!);
        if (sheet.Worksheet.Descendants<MergeCell>().Any() || sheet.Worksheet.Descendants<CellFormula>().Any())
            throw new InvalidDataException("Only plain normalized text cells are allowed.");
        var physical = sheet.Worksheet.Descendants<Row>().ToArray();
        if (physical.Length != root.GetProperty("dataRowCount").GetInt32() + 1)
            throw new InvalidDataException("Normalized row count differs.");
        var shared = book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x => x.InnerText).ToArray() ?? [];
        var flat = new List<string[]>();
        for (var rowIndex = 0; rowIndex < physical.Length; rowIndex++)
        {
            var row = physical[rowIndex];
            var cells = row.Elements<Cell>().ToArray();
            if (row.RowIndex?.Value != rowIndex + 1 || cells.Length != 5)
                throw new InvalidDataException("Rows must be contiguous with five cells.");
            var values = new string[5];
            for (var column = 0; column < 5; column++)
            {
                var cell = cells[column];
                if (cell.CellReference?.Value != $"{(char)('A' + column)}{rowIndex + 1}")
                    throw new InvalidDataException("Cell coordinates differ.");
                values[column] = cell.DataType?.Value == CellValues.InlineString ? cell.InlineString?.InnerText ?? ""
                    : cell.DataType?.Value == CellValues.SharedString ? shared[int.Parse(cell.CellValue!.InnerText, CultureInfo.InvariantCulture)]
                    : cell.DataType?.Value == CellValues.String ? cell.CellValue?.InnerText ?? ""
                    : throw new InvalidDataException("Normalized cells must be text; numeric display is Python-owned.");
            }
            flat.Add(values);
        }
        if (!flat[0].SequenceEqual(FlatHeaders)) throw new InvalidDataException("Unexpected fixed headers.");
        // These indices identify fixed business names, never source Excel coordinates.
        var headers = new Dictionary<int, string> { [0] = "學年度", [1] = "學校代碼" };
        foreach (var header in MoeTuitionFeeStandardApplyBusinessRulesStage.Classifications.Keys)
            headers.Add(headers.Count, header);
        var semanticColumns = headers.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);
        var inventory = root.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        if (inventory.Length == 0 || inventory.Length != root.GetProperty("sourceRowCount").GetInt32())
            throw new InvalidDataException("Original row inventory differs.");
        var rows = new List<MoeTuitionFeeStandardSourceRow>();
        var nextOutput = 2;
        var previousSource = 1;
        foreach (var originalRow in inventory)
        {
            var number = originalRow.GetProperty("sourceRow").GetInt32();
            var idValues = Strings(originalRow.GetProperty("idValues"));
            var originalCells = originalRow.GetProperty("sourceCells").EnumerateArray().ToDictionary(c => c.GetProperty("column").GetInt32());
            if (number != previousSource + 1 || idValues.Length != 2 ||
                !ids.Select(c => originalCells.TryGetValue(c, out var cell) ? cell.GetProperty("value").GetString() : "").SequenceEqual(idValues))
                throw new InvalidDataException("Original row/identity binding differs.");
            previousSource = number;
            var businessCells = new List<MoeTuitionFeeStandardCell> { new(0, idValues[0]), new(1, idValues[1]) };
            var usedColumns = new HashSet<int>();
            var originalCoordinates = originalCells.Values.ToDictionary(c => c.GetProperty("coordinate").GetString()!, c => c.GetProperty("column").GetInt32(), StringComparer.Ordinal);
            var coveredCoordinates = new HashSet<string>(StringComparer.Ordinal);
            foreach (var emitted in originalRow.GetProperty("outputs").EnumerateArray())
            {
                var outputRow = emitted.GetProperty("outputRow").GetInt32();
                var sourceColumn = emitted.GetProperty("sourceColumn").GetInt32();
                var header = emitted.GetProperty("sourceHeader").GetString()!;
                var fee = emitted.GetProperty("value").GetString()!;
                if (outputRow != nextOutput || outputRow > flat.Count || !valueColumns.Contains(sourceColumn) || !usedColumns.Add(sourceColumn) ||
                    !originalCells.TryGetValue(sourceColumn, out var originalCell) || originalCell.GetProperty("value").GetString() != fee ||
                    rawHeaders[sourceColumn - 1].Trim() != header || !semanticColumns.ContainsKey(header) ||
                    !flat[outputRow - 1].SequenceEqual(new[] { number.ToString(CultureInfo.InvariantCulture), idValues[0], idValues[1], header, fee }))
                    throw new InvalidDataException("Flat row must have exactly one matching original cell.");
                if (!coveredCoordinates.Add(originalCell.GetProperty("coordinate").GetString()!))
                    throw new InvalidDataException("Original cell is emitted more than once.");
                nextOutput++;
                businessCells.Add(new(semanticColumns[header], fee));
            }
            foreach (var omitted in originalRow.GetProperty("omittedCells").EnumerateArray())
            {
                var coordinate = omitted.GetProperty("coordinate").GetString()!;
                if (!originalCoordinates.TryGetValue(coordinate, out var column) || !coveredCoordinates.Add(coordinate))
                    throw new InvalidDataException("Original cell partition overlaps or references a missing cell.");
                var reason = omitted.GetProperty("reason").GetString();
                if (reason == "identity-column" ? !ids.Contains(column)
                    : reason == "not-selected-value-column" ? ids.Contains(column) || valueColumns.Contains(column)
                    : reason != "after-physical-blank-tail-break")
                    throw new InvalidDataException("Undeclared cell omission reason.");
            }
            if (coveredCoordinates.Count != originalCoordinates.Count)
                throw new InvalidDataException("Every original physical cell needs exactly one disposition.");
            rows.Add(new(number, businessCells, ""));
        }
        if (nextOutput != flat.Count + 1) throw new InvalidDataException("Unaccounted normalized rows.");
        return (original, headers, rows);
    }

    private static string[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null) return true;
        return false;
    }
    private static bool HashMatches(string path, string? expected) => expected is { Length: 64 } && string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);
    ErrorCollection<MoeTuitionFeeStandardSource> IStage<ImportRequest, ErrorCollection<MoeTuitionFeeStandardSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class MoeTuitionFeeStandardValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeTuitionFeeStandardSource, MoeTuitionFeeStandardValidated>
{
    public MoeTuitionFeeStandardValidated Execute(MoeTuitionFeeStandardSource input)
    {
        var headers = input.Headers.Values.ToArray();
        if (headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || !headers.Contains("學年度") || !headers.Contains("學校代碼") || !headers.Any(MoeTuitionFeeStandardApplyBusinessRulesStage.Classifications.ContainsKey))
            throw MoeTuitionFeeStandardReadSourceStage.Fail("InvalidHeaders", "表頭缺漏、重複或沒有已知分類。");
        return new(input);
    }

    ErrorCollection<MoeTuitionFeeStandardValidated> IStage<MoeTuitionFeeStandardSource, ErrorCollection<MoeTuitionFeeStandardValidated>>.Execute(MoeTuitionFeeStandardSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class MoeTuitionFeeStandardApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MoeTuitionFeeStandardValidated, MoeTuitionFeeStandardRuled>
{
    public static IReadOnlyDictionary<string, string> Classifications { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["日間學制學士班學雜費收費基準醫學系"] = "DB1",
        ["日間學制學士班學雜費收費基準牙醫學系"] = "DB2",
        ["日間學制學士班學雜費收費基準醫學院"] = "DB3",
        ["日間學制學士班學雜費收費基準工學院"] = "DB4",
        ["日間學制學士班學雜費收費基準理農學院"] = "DB5",
        ["日間學制學士班學雜費收費基準商學院"] = "DB6",
        ["日間學制學士班學雜費收費基準文法學院"] = "DB7",
        ["日間學制學士班學雜費收費基準其他"] = "DB8",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)工業類"] = "D21",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)商管類"] = "D22",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)醫護類"] = "D23",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)其他"] = "D24",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)護理類"] = "D25",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)衛生類"] = "D26",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)家事類"] = "D27",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)商業類"] = "D28",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)農業與食品類"] = "D29",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)餐旅類"] = "D30",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)藝術與設計類"] = "D31",
    };

    public MoeTuitionFeeStandardRuled Execute(MoeTuitionFeeStandardValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, code)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT"),
            ("教育部", "MOE")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = code;
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<MoeTuitionFeeStandardBusinessRow>();
        foreach (var row in source.Rows)
        {
            var yearRaw = "";
            var fees = new List<KeyValuePair<string, string>>();
            foreach (var cell in row.Cells)
            {
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw MoeTuitionFeeStandardReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Replace('\u00a0', ' ').Trim();
                if (header == "學年度")
                    yearRaw = value;
                if (Classifications.TryGetValue(header, out var code))
                    fees.Add(new(code, value));
            }

            if (!int.TryParse(yearRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
                throw MoeTuitionFeeStandardReadSourceStage.Fail("InvalidYear", "學年度必須可轉為 Int32。", row.RowNumber, "學年度");
            rows.Add(new(year, row.UniversityKey.Replace('\u00a0', ' '), fees));
        }

        return new(source.OriginalPath, origin, source.AuditDate, rows);
    }

    ErrorCollection<MoeTuitionFeeStandardRuled> IStage<MoeTuitionFeeStandardValidated, ErrorCollection<MoeTuitionFeeStandardRuled>>.Execute(MoeTuitionFeeStandardValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class MoeTuitionFeeStandardShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MoeTuitionFeeStandardRuled, MoeTuitionFeeStandardShaped>
{
    public MoeTuitionFeeStandardShaped Execute(MoeTuitionFeeStandardRuled input) => new(input.OriginalPath, input.AuditDate, input.Rows.SelectMany(r => r.Fees.Select(f => new MoeTuitionFeeStandardTargetRow(r.Year, input.DataSource, r.UniversityKey, f.Key, f.Value))).ToArray());
    ErrorCollection<MoeTuitionFeeStandardShaped> IStage<MoeTuitionFeeStandardRuled, ErrorCollection<MoeTuitionFeeStandardShaped>>.Execute(MoeTuitionFeeStandardRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class MoeTuitionFeeStandardPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MoeTuitionFeeStandardShaped, MoeTuitionFeeStandardWritePlan>
{
    public MoeTuitionFeeStandardWritePlan Execute(MoeTuitionFeeStandardShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new MoeTuitionFeeStandardPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.Classification, r.Fee, "Y", "N", input.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<MoeTuitionFeeStandardWritePlan> IStage<MoeTuitionFeeStandardShaped, ErrorCollection<MoeTuitionFeeStandardWritePlan>>.Execute(MoeTuitionFeeStandardShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoeTuitionFeeStandardCommitStage(IMoeTuitionFeeStandardPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MoeTuitionFeeStandardWritePlan, MoeTuitionFeeStandardCommitResult>
{
    public MoeTuitionFeeStandardCommitResult Execute(MoeTuitionFeeStandardWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<MoeTuitionFeeStandardCommitResult> IStage<MoeTuitionFeeStandardWritePlan, ErrorCollection<MoeTuitionFeeStandardCommitResult>>.Execute(MoeTuitionFeeStandardWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MoeTuitionFeeStandardProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MoeTuitionFeeStandardCommitResult, MoeTuitionFeeStandardOutcome>
{
    public MoeTuitionFeeStandardOutcome Execute(MoeTuitionFeeStandardCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
