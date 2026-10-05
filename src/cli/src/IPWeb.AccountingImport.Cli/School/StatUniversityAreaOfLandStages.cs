using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;
[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatUniversityAreaOfLandReadSourceStage(IStatUniversityLibearyQueryService universities, IStatAccommodationStatusReferenceQueryService counties, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, StatUniversityAreaOfLandSource>
{
    public StatUniversityAreaOfLandSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.stat-university-area-of-land.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex)when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校7僅接受第一工作表。");
        using var doc = SpreadsheetDocument.Open(input.FilePath, false);
        var book = doc.WorkbookPart ?? throw Fail("InvalidWorkbook", "Workbook part missing.");
        var selected = book.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault(s => true);
        if (selected?.Id?.Value is null)
            throw Fail("SheetNotFound", "Worksheet not found.");
        var sheet = (WorksheetPart)book.GetPartById(selected.Id.Value);
        if (sheet.Worksheet.Descendants<MergeCell>().Any())
            throw Fail("UnsupportedSourceShape", "平面來源不得含合併儲存格。");
        var physical = sheet.Worksheet.Descendants<Row>().ToArray();
        if (physical.Length == 0 || physical[0].RowIndex?.Value != 1)
            throw Fail("InvalidHeaders", "表頭必須位於第 1 列。");
        var shared = book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x => x.InnerText).ToArray() ?? [];
        var headers = Cells(book, physical[0], shared).ToDictionary(c => c.Column, c => c.Value.Trim());
        var rows = new List<StatUniversityAreaOfLandSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            var universityKey = "";
            var countyId = "";
            var auditDates = new Dictionary<int, string>();
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.IsBlank && cell.Column > cells.Count)
                        break;
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", checked((int)row.RowIndex!.Value));
                    if (header == "學校代碼")
                        universityKey = universities.GetUniversityKey(cell.Value.Trim().PadLeft(4, '0'));
                    if (header == "縣市別")
                        countyId = counties.GetCountyId(System.Text.RegularExpressions.Regex.Replace(cell.Value.Trim(), @"[\d-]", "").Trim())?.Id ?? "";
                    if (StatUniversityAreaOfLandApplyBusinessRulesStage.ItemMappings.ContainsKey(header))
                        auditDates[cell.Column] = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
                }

                rows.Add(new(checked((int)row.RowIndex!.Value), cells, universityKey, countyId, auditDates));
            }
            catch (AccountingImportException)
            {
                throw;
            }
            catch (Exception ex)when (ex is not OutOfMemoryException)
            {
                throw Fail("ReferenceLookupUnavailable", "校7參照或時鐘不可用。", checked((int)row.RowIndex!.Value));
            }
        }

        return new(original, headers, rows);
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<StatUniversityAreaOfLandCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<StatUniversityAreaOfLandCell>();
        foreach (var cell in row.Elements<Cell>())
        {
            if (cell.CellFormula is not null)
                throw Fail("UnsupportedSourceShape", "公式需要獨立核准來源 profile。");
            var col = 0;
            foreach (var ch in (cell.CellReference?.Value ?? "").TakeWhile(char.IsLetter))
                col = checked(col * 26 + char.ToUpperInvariant(ch) - 'A' + 1);
            if (col == 0 || result.Any(c => c.Column == col - 1))
                throw Fail("InvalidCellReference", "欄座標缺漏或重複。");
            var raw = cell.CellValue?.InnerText ?? "";
            var blank = cell.CellValue is null && cell.InlineString is null && cell.DataType is null;
            if (cell.DataType?.Value == CellValues.SharedString)
                raw = shared[int.Parse(raw, CultureInfo.InvariantCulture)];
            else if (cell.DataType?.Value == CellValues.InlineString)
                raw = cell.InlineString?.InnerText ?? "";
            else if (cell.DataType is null || cell.DataType.Value == CellValues.Number)
            {
                var format = book.WorkbookStylesPart?.Stylesheet?.CellFormats?.Elements<CellFormat>().ElementAtOrDefault((int)(cell.StyleIndex?.Value ?? 0))?.NumberFormatId?.Value ?? 0;
                if (!blank && format != 0)
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0)
                {
                    if (!decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || stored != decimal.Truncate(stored) || stored < int.MinValue || stored > int.MaxValue)
                        throw Fail("UnsupportedNumericPrecision", "校7 numeric General 必須為 Int32 整數。");
                    raw = stored.ToString("0", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);
    ErrorCollection<StatUniversityAreaOfLandSource> IStage<ImportRequest, ErrorCollection<StatUniversityAreaOfLandSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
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
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw StatUniversityAreaOfLandReadSourceStage.Fail("InvalidHeaders", "校7完整6項來源表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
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
        var rows = new List<StatUniversityAreaOfLandBusinessRow>();
        foreach (var row in source.Rows)
        {
            var year = 0;
            var items = new List<StatUniversityAreaOfLandItem>();
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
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
