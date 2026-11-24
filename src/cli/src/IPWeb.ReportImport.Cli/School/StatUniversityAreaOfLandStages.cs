using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.School;
[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatUniversityAreaOfLandReadSourceStage(IStatUniversityLibearyQueryService universities, IStatAccommodationStatusReferenceQueryService counties, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, StatUniversityAreaOfLandSource>
{
    public StatUniversityAreaOfLandSource Execute(ImportRequest input)
    {
        StatUniversityAreaOfLandSource source;
        try { source = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "校7必須使用共用Python固定12欄及完整來源追溯。"); }
        var rows = new List<StatUniversityAreaOfLandSourceRow>();
        foreach (var row in source.Rows)
        {
            var universityKey = ""; var countyId = ""; var auditDates = new Dictionary<int, string>();
            try
            {
                foreach (var cell in row.Cells)
                {
                    var header = source.Headers[cell.Column];
                    if (header == "學校代碼") universityKey = universities.GetUniversityKey(cell.Value.Trim().PadLeft(4, '0'));
                    if (header == "縣市別") countyId = counties.GetCountyId(System.Text.RegularExpressions.Regex.Replace(cell.Value.Trim(), @"[\d-]", "").Trim())?.Id ?? "";
                    if (StatUniversityAreaOfLandApplyBusinessRulesStage.ItemMappings.ContainsKey(header))
                        auditDates[cell.Column] = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
                }
                rows.Add(row with { UniversityKey = universityKey, CountyId = countyId, AuditDates = auditDates });
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校7參照或時鐘不可用。", row.RowNumber); }
        }
        return source with { Rows = rows };
    }

    private static readonly string[] Fields = ["學年度", "學校代碼", "縣市別", "校舍總樓地板面積", "校地面積總計", "校舍基地", "露天運動場地", "其他校地", "無法使用校地"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private StatUniversityAreaOfLandSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        var original = root.GetProperty("sourcePath").GetString()!;
        var output = root.GetProperty("outputPath").GetString()!;
        var configPath = root.GetProperty("configPath").GetString()!;
        if (root.GetProperty("schema").GetString() != "ipweb.school.normalized-sheet.v1" || root.GetProperty("normalizationMode").GetString() != "physicalProjection" ||
            new[] { original, output, configPath, input.SourceManifestPath! }.Any(p => !Path.IsPathFullyQualified(p) || HasSymlink(p)) || original == output ||
            Path.GetFullPath(input.FilePath) != output || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) ||
            !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !HashMatches(configPath, root.GetProperty("configSha256").GetString()))
            throw new InvalidDataException("Unverified source/config/output binding.");
        using var config = JsonDocument.Parse(File.ReadAllText(configPath));
        var id = root.GetProperty("configId").GetString();
        if (config.RootElement.GetProperty("schema").GetString() != "ipweb.school.normalization-config.v1" ||
            id is not ("school-stat-university-area-of-land-stat-114"))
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
        var policy = mapping.GetProperty("physicalProjection");
        if (policy.GetProperty("numericFormats").EnumerateObject().Count() != 1 || policy.GetProperty("numericFormats").GetProperty("0").GetString() != "finite-int32-integer")
            throw new InvalidDataException("General Int32 numeric policy required.");
        if (policy.GetProperty("rowInventoryPolicy").GetString() != "physical-rows" || policy.GetProperty("sourceRowOrdinalHeader").GetString() != FlatHeaders[1])
            throw new InvalidDataException("Original physical row inventory and ordinal policy required.");
        var mapped = policy.GetProperty("columns").EnumerateArray().ToDictionary(x => x.GetProperty("sourceColumn").GetInt32(), x => x.GetProperty("targetHeader").GetString()!);
        if (mapped.Values.Distinct().Count() != mapped.Count || mapped.Values.Any(h => !Fields.Contains(h)) ||
            policy.GetProperty("sourceRowHeader").GetString() != FlatHeaders[0] || policy.GetProperty("presenceHeader").GetString() != FlatHeaders[^1] ||
            policy.GetProperty("formulaPolicy").GetString() != "reject" || policy.GetProperty("mergedPolicy").GetString() != "reject" ||
            policy.GetProperty("blankRowPolicy").GetString() != "stop-and-report-remainder" ||
            policy.GetProperty("blankTailPolicy").GetString() != "stop-when-blank-column-index-exceeds-physical-cell-count")
            throw new InvalidDataException("Projection policy differs.");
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
            if (row.RowIndex?.Value != rowIndex + 1 || cells.Length != FlatHeaders.Length)
                throw new InvalidDataException("Rows must be contiguous with fixed text cells.");
            var values = new string[FlatHeaders.Length];
            for (var column = 0; column < FlatHeaders.Length; column++)
            {
                var cell = cells[column];
                if (cell.CellReference?.Value != $"{ExcelColumnName(column)}{rowIndex + 1}")
                    throw new InvalidDataException("Cell coordinates differ.");
                values[column] = cell.DataType?.Value == CellValues.InlineString ? cell.InlineString?.InnerText ?? ""
                    : cell.DataType?.Value == CellValues.SharedString ? shared[int.Parse(cell.CellValue!.InnerText, CultureInfo.InvariantCulture)]
                    : cell.DataType?.Value == CellValues.String ? cell.CellValue?.InnerText ?? ""
                    : throw new InvalidDataException("Normalized cells must be text; numeric display is Python-owned.");
            }
            flat.Add(values);
        }
        if (!flat[0].SequenceEqual(FlatHeaders)) throw new InvalidDataException("Unexpected fixed headers.");
        var headers = Fields.Select((h,i) => (h,i)).ToDictionary(x => x.i, x => x.h);
        var indices = headers.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);
        var inventory = root.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        var excluded = root.GetProperty("excludedRows").EnumerateArray().ToDictionary(x => x.GetProperty("sourceRow").GetInt32());
        if (inventory.Length == 0 || inventory.Length != root.GetProperty("sourceRowCount").GetInt32()) throw new InvalidDataException("Inventory count differs.");
        var physicalRows = root.GetProperty("sourcePhysicalRowNumbers").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        var lastRow = root.GetProperty("sourceLastRowNumber").GetInt32();
        if (physicalRows.Length != inventory.Length + 1 || physicalRows[0] != 1 || lastRow != physicalRows[^1] ||
            !physicalRows.SequenceEqual(physicalRows.Distinct().Order())) throw new InvalidDataException("Original worksheet extent differs.");
        var rows = new List<StatUniversityAreaOfLandSourceRow>();
        var sourceOrdinal = -1;
        var nextOutput = 2;
        var previous = 1;
        foreach (var entry in inventory)
        {
            var number = entry.GetProperty("sourceRow").GetInt32();
            sourceOrdinal++;
            if (number <= previous || number != physicalRows[sourceOrdinal+1] || entry.GetProperty("sourceRowOrdinal").GetInt32() != sourceOrdinal)
                throw new InvalidDataException("Original physical row/ordinal binding differs.");
            previous = number;
            var cells = entry.GetProperty("sourceCells").EnumerateArray().ToDictionary(c => c.GetProperty("coordinate").GetString()!, StringComparer.Ordinal);
            var covered = new HashSet<string>(StringComparer.Ordinal);
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();
            var business = new List<StatUniversityAreaOfLandCell>();
            string[] presence = [];
            var isExcluded = excluded.TryGetValue(number, out var exclusion);
            if (isExcluded)
            {
                if (outputs.Length != 0 || exclusion.GetProperty("sourceRowOrdinal").GetInt32() != sourceOrdinal || exclusion.GetProperty("reason").GetString() != "after-first-physical-blank-row" ||
                    !JsonElement.DeepEquals(exclusion.GetProperty("sourceCells"), entry.GetProperty("sourceCells")) ||
                    !JsonElement.DeepEquals(exclusion.GetProperty("sourceValues"), entry.GetProperty("sourceValues"))) throw new InvalidDataException("Excluded original row differs.");
            }
            else
            {
                if (nextOutput > flat.Count || flat[nextOutput-1][0] != number.ToString(CultureInfo.InvariantCulture) || flat[nextOutput-1][1] != sourceOrdinal.ToString(CultureInfo.InvariantCulture)) throw new InvalidDataException("Original row binding differs.");
                presence = JsonSerializer.Deserialize<string[]>(flat[nextOutput-1][^1]) ?? throw new InvalidDataException("Presence required.");
                if (presence.Distinct().Count() != presence.Length || presence.Any(h => !indices.ContainsKey(h)) ||
                    !outputs.Select(o => o.GetProperty("targetHeader").GetString()).SequenceEqual(presence) ||
                    Fields.Where(h => !presence.Contains(h)).Any(h => flat[nextOutput-1][indices[h]+2] != "")) throw new InvalidDataException("Presence differs.");
            }
            foreach (var outputCell in outputs)
            {
                var coordinate = outputCell.GetProperty("sourceCoordinate").GetString()!;
                var h = outputCell.GetProperty("targetHeader").GetString()!;
                var value = outputCell.GetProperty("value").GetString()!;
                if (!covered.Add(coordinate) || !cells.TryGetValue(coordinate,out var originalCell) ||
                    !mapped.TryGetValue(originalCell.GetProperty("column").GetInt32(), out var mappedHeader) || h != mappedHeader ||
                    originalCell.GetProperty("value").GetString() != value || outputCell.GetProperty("outputRow").GetInt32() != nextOutput ||
                    flat[nextOutput-1][indices[h]+2] != value) throw new InvalidDataException("Output must bind one original cell.");
                business.Add(new(indices[h],value));
            }
            foreach (var omission in entry.GetProperty("omittedCells").EnumerateArray())
            {
                var coordinate = omission.GetProperty("coordinate").GetString()!;
                if (!covered.Add(coordinate) || !cells.TryGetValue(coordinate,out var cell)) throw new InvalidDataException("Overlapping original cell dispositions.");
                var reason = omission.GetProperty("reason").GetString();
                if (reason == "not-selected-column" ? mapped.ContainsKey(cell.GetProperty("column").GetInt32())
                    : reason == "after-first-physical-blank-row" ? !isExcluded
                    : reason != "after-physical-blank-tail-break") throw new InvalidDataException("Unknown omission reason.");
            }
            if (covered.Count != cells.Count) throw new InvalidDataException("Unaccounted original cells.");
            var omittedCoordinates = entry.GetProperty("omittedCells").EnumerateArray().Select(x => x.GetProperty("coordinate").GetString()!).ToHashSet(StringComparer.Ordinal);
            if (!entry.GetProperty("sourceCells").EnumerateArray().Select(x => x.GetProperty("coordinate").GetString()).Where(c => !omittedCoordinates.Contains(c!))
                .SequenceEqual(outputs.Select(x => x.GetProperty("sourceCoordinate").GetString())))
                throw new InvalidDataException("Semantic presence order must preserve original physical cell order.");

            if (!isExcluded)
            {
                nextOutput++;
                rows.Add(new(number,business,"","",new Dictionary<int,string>()));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        return new(original,headers,rows);
    }

    private static string ExcelColumnName(int zeroBased)
    {
        var name = "";
        for (var index = zeroBased + 1; index > 0; index /= 26)
        { index--; name = (char)('A' + index % 26) + name; }
        return name;
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);

    ErrorCollection<StatUniversityAreaOfLandSource> IStage<ImportRequest, ErrorCollection<StatUniversityAreaOfLandSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class StatUniversityAreaOfLandValidateStage(AccountingSeedPipelineContext context) : IValidateStage<StatUniversityAreaOfLandSource, StatUniversityAreaOfLandValidated>
{
    public StatUniversityAreaOfLandValidated Execute(StatUniversityAreaOfLandSource input)
    {
        var required = new[]
        {
            "學年度",
            "學校代碼",
            "縣市別"
        }.Concat(StatUniversityAreaOfLandApplyBusinessRulesStage.ItemMappings.Keys).ToArray();
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || !headers.SequenceEqual(required))
            throw StatUniversityAreaOfLandReadSourceStage.Fail("InvalidHeaders", "校7完整6項來源表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (!input.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityAreaOfLandReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }

            if (required.Any(h => !present.Contains(h)))
                throw StatUniversityAreaOfLandReadSourceStage.Fail("IncompleteItemProfile", "每列必須含年度、學校碼及6項實體儲存格，不補零。", row.RowNumber);
        }

        return new(input);
    }

    ErrorCollection<StatUniversityAreaOfLandValidated> IStage<StatUniversityAreaOfLandSource, ErrorCollection<StatUniversityAreaOfLandValidated>>.Execute(StatUniversityAreaOfLandSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class StatUniversityAreaOfLandApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<StatUniversityAreaOfLandValidated, StatUniversityAreaOfLandRuled>
{
    internal static readonly IReadOnlyDictionary<string, string> ItemMappings = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["校舍總樓地板面積"] = "A",
        ["校地面積總計"] = "E",
        ["校舍基地"] = "F",
        ["露天運動場地"] = "G",
        ["其他校地"] = "H",
        ["無法使用校地"] = "I"
    };
    public StatUniversityAreaOfLandRuled Execute(StatUniversityAreaOfLandValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, value)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = value;
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<StatUniversityAreaOfLandBusinessRow>();
        foreach (var row in source.Rows)
        {
            var year = 0;
            var items = new List<StatUniversityAreaOfLandItem>();
            foreach (var cell in row.Cells)
            {
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityAreaOfLandReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                if (header == "學年度")
                    year = Count(cell.Value.Trim(), row.RowNumber, header);
                if (ItemMappings.TryGetValue(header, out var midea))
                    items.Add(new(midea, Area(cell.Value.Trim(), row.RowNumber, header), row.AuditDates[cell.Column]));
            }

            rows.Add(new(year, origin, row.UniversityKey, row.CountyId, items));
        }

        return new(source.OriginalPath, rows);
    }

    private static int Area(string value, int row, string field)
    {
        var styles = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (!int.TryParse(value, styles, CultureInfo.GetCultureInfo("zh-TW"), out var area))
            throw StatUniversityAreaOfLandReadSourceStage.Fail("InvalidArea", "面積必須符合legacy Int32數值語意。", row, field);
        if (area < -99999999 || area > 99999999)
            throw StatUniversityAreaOfLandReadSourceStage.Fail("AreaOutOfRange", "面積超出DECIMAL(10,2)整數範圍。", row, field);
        return area;
    }

    private static int Count(string value, int row, string field)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.GetCultureInfo("zh-TW"), out var count))
            throw StatUniversityAreaOfLandReadSourceStage.Fail("InvalidCount", "年度與館藏數量必須可解析為Int32。", row, field);
        return count;
    }

    ErrorCollection<StatUniversityAreaOfLandRuled> IStage<StatUniversityAreaOfLandValidated, ErrorCollection<StatUniversityAreaOfLandRuled>>.Execute(StatUniversityAreaOfLandValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class StatUniversityAreaOfLandShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<StatUniversityAreaOfLandRuled, StatUniversityAreaOfLandShaped>
{
    public StatUniversityAreaOfLandShaped Execute(StatUniversityAreaOfLandRuled input) => new(input.OriginalPath, input.Rows.SelectMany(r => r.Items.Select(i => new StatUniversityAreaOfLandTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CountyId, i.ArchitectureType, i.Area, i.AuditDate))).ToArray());
    ErrorCollection<StatUniversityAreaOfLandShaped> IStage<StatUniversityAreaOfLandRuled, ErrorCollection<StatUniversityAreaOfLandShaped>>.Execute(StatUniversityAreaOfLandRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class StatUniversityAreaOfLandPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<StatUniversityAreaOfLandShaped, StatUniversityAreaOfLandWritePlan>
{
    public StatUniversityAreaOfLandWritePlan Execute(StatUniversityAreaOfLandShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new StatUniversityAreaOfLandPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CountyId, r.ArchitectureType, r.Area, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<StatUniversityAreaOfLandWritePlan> IStage<StatUniversityAreaOfLandShaped, ErrorCollection<StatUniversityAreaOfLandWritePlan>>.Execute(StatUniversityAreaOfLandShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatUniversityAreaOfLandCommitStage(IStatUniversityAreaOfLandPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<StatUniversityAreaOfLandWritePlan, StatUniversityAreaOfLandCommitResult>
{
    public StatUniversityAreaOfLandCommitResult Execute(StatUniversityAreaOfLandWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<StatUniversityAreaOfLandCommitResult> IStage<StatUniversityAreaOfLandWritePlan, ErrorCollection<StatUniversityAreaOfLandCommitResult>>.Execute(StatUniversityAreaOfLandWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class StatUniversityAreaOfLandProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<StatUniversityAreaOfLandCommitResult, StatUniversityAreaOfLandOutcome>
{
    public StatUniversityAreaOfLandOutcome Execute(StatUniversityAreaOfLandCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
