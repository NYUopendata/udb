using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MemberOfTheBoardRelativesByBloodReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MemberOfTheBoardRelativesByBloodSource>
{
    public MemberOfTheBoardRelativesByBloodSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.member-of-the-board-relatives-by-blood.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校16僅接受第一工作表。");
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
        var rows = new List<MemberOfTheBoardRelativesByBloodSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            rows.Add(new(checked((int)row.RowIndex!.Value), cells));
        }
        return new(original, "MOE", headers, rows);
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<MemberOfTheBoardRelativesByBloodCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<MemberOfTheBoardRelativesByBloodCell>();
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
                if (!blank && format is not (0 or 3 or 49))
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0)
                {
                    if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || !double.IsFinite(stored))
                        throw Fail("UnsupportedNumericPrecision", "General數值必須是有限數值。");
                    raw = stored.ToString(format == 3 ? "#,##0" : "G15", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw.Trim(), blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);


    ErrorCollection<MemberOfTheBoardRelativesByBloodSource> IStage<ImportRequest, ErrorCollection<MemberOfTheBoardRelativesByBloodSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class MemberOfTheBoardRelativesByBloodValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MemberOfTheBoardRelativesByBloodSource, MemberOfTheBoardRelativesByBloodValidated>
{
    public MemberOfTheBoardRelativesByBloodValidated Execute(MemberOfTheBoardRelativesByBloodSource input)
    {
        string[] required = ["學年度", "學校代碼", "人數"]; string[] optional = ["設立別", "學校類別", "學校名稱"];
        var h = input.Headers.Values.ToArray(); if (h.Distinct(StringComparer.Ordinal).Count() != h.Length || required.Any(x => !h.Contains(x)) || h.Any(x => !required.Contains(x) && !optional.Contains(x))) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("InvalidHeaders", "校16必需學年度、學校代碼及人數表頭。");
        foreach (var row in input.Rows) { var seen = new HashSet<int>(); foreach (var cell in row.Cells) { if (cell.IsBlank && cell.Column > row.Cells.Count) break; if (!input.Headers.ContainsKey(cell.Column) || !seen.Add(cell.Column)) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("InvalidHeaders", "實體儲存格表頭缺漏或重複。", row.RowNumber); } }
        return new(input);
    }
    ErrorCollection<MemberOfTheBoardRelativesByBloodValidated> IStage<MemberOfTheBoardRelativesByBloodSource, ErrorCollection<MemberOfTheBoardRelativesByBloodValidated>>.Execute(MemberOfTheBoardRelativesByBloodSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}
[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MemberOfTheBoardRelativesByBloodApplyBusinessRulesStage(IMemberOfTheBoardRelativesByBloodQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MemberOfTheBoardRelativesByBloodValidated, MemberOfTheBoardRelativesByBloodRuled>
{
    public MemberOfTheBoardRelativesByBloodRuled Execute(MemberOfTheBoardRelativesByBloodValidated input)
    {
        var rows = new List<MemberOfTheBoardRelativesByBloodBusinessRow>(); var diagnostics = new List<MemberOfTheBoardRelativesByBloodDiagnostic>();
        foreach (var row in input.Source.Rows)
        {
            string? year = null, id = null, count = null;
            foreach (var cell in row.Cells.OrderBy(c => c.Column)) { if (cell.IsBlank && cell.Column > row.Cells.Count) break; var header = input.Source.Headers[cell.Column]; switch (header) { case "學年度": year = cell.Value; break; case "學校代碼": id = cell.Value.PadLeft(4, '0'); break; case "人數": count = cell.Value; break; } }
            int parsedYear;
            try { if (!System.Text.RegularExpressions.Regex.IsMatch(year!, @"^\d+$")) throw new FormatException(); parsedYear = int.Parse(year!, CultureInfo.CurrentCulture); } catch (Exception e) when (e is ArgumentException or FormatException or OverflowException) { throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("InvalidAcademicYear", "學年度須符合數字格式與Int32範圍。", row.RowNumber, "學年度"); }
            if (id is null) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("MissingUniversityId", "學校代碼實體儲存格缺漏。", row.RowNumber, "學校代碼");
            var university = query.FindUniversity(id.PadLeft(4, '0'));
            int.TryParse(count, out var parsedCount);
            if (university is null || string.IsNullOrEmpty(university.UniversityKey)) { diagnostics.Add(new("UniversityMissing", row.RowNumber, "學校代碼")); continue; }
            if (university.IsOld) { diagnostics.Add(new("UniversityOld", row.RowNumber, "學校代碼")); continue; }
            rows.Add(new(row.RowNumber, parsedYear, university.UniversityKey, parsedCount));
        }
        return new(input.Source.OriginalPath, rows, diagnostics);
    }
    ErrorCollection<MemberOfTheBoardRelativesByBloodRuled> IStage<MemberOfTheBoardRelativesByBloodValidated, ErrorCollection<MemberOfTheBoardRelativesByBloodRuled>>.Execute(MemberOfTheBoardRelativesByBloodValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}
[Stage("ShapeTarget")]
public sealed class MemberOfTheBoardRelativesByBloodShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MemberOfTheBoardRelativesByBloodRuled, MemberOfTheBoardRelativesByBloodShaped>
{
    public MemberOfTheBoardRelativesByBloodShaped Execute(MemberOfTheBoardRelativesByBloodRuled input)
    {
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (var row in input.Rows) if (encoding.GetString(encoding.GetBytes(row.UniversityKey)) != row.UniversityKey) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("UnrepresentableVarchar", "校16 varchar 不允許不可逆CP950投影。", row.SourceRowNumber, "university_key");
        return new(input.OriginalPath, input.Rows.Select(x => new MemberOfTheBoardRelativesByBloodTargetRow(x.Year, x.UniversityKey, x.Count)).ToArray(), input.Diagnostics);
    }
    ErrorCollection<MemberOfTheBoardRelativesByBloodShaped> IStage<MemberOfTheBoardRelativesByBloodRuled, ErrorCollection<MemberOfTheBoardRelativesByBloodShaped>>.Execute(MemberOfTheBoardRelativesByBloodRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}
[Stage("PrepareWrite")]
public sealed class MemberOfTheBoardRelativesByBloodPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MemberOfTheBoardRelativesByBloodShaped, MemberOfTheBoardRelativesByBloodWritePlan>
{
    public MemberOfTheBoardRelativesByBloodWritePlan Execute(MemberOfTheBoardRelativesByBloodShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((x, i) => new MemberOfTheBoardRelativesByBloodPlanRow(i, 1, "MOE", x.Year, x.UniversityKey, x.Count, "N", "Robot", 1)).ToArray(), input.Diagnostics);
    ErrorCollection<MemberOfTheBoardRelativesByBloodWritePlan> IStage<MemberOfTheBoardRelativesByBloodShaped, ErrorCollection<MemberOfTheBoardRelativesByBloodWritePlan>>.Execute(MemberOfTheBoardRelativesByBloodShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}
[Stage("Commit", StageBoundary.Effect)]
public sealed class MemberOfTheBoardRelativesByBloodCommitStage(IMemberOfTheBoardRelativesByBloodPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MemberOfTheBoardRelativesByBloodWritePlan, MemberOfTheBoardRelativesByBloodCommitResult>
{
    public MemberOfTheBoardRelativesByBloodCommitResult Execute(MemberOfTheBoardRelativesByBloodWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics);
    ErrorCollection<MemberOfTheBoardRelativesByBloodCommitResult> IStage<MemberOfTheBoardRelativesByBloodWritePlan, ErrorCollection<MemberOfTheBoardRelativesByBloodCommitResult>>.Execute(MemberOfTheBoardRelativesByBloodWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MemberOfTheBoardRelativesByBloodProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MemberOfTheBoardRelativesByBloodCommitResult, MemberOfTheBoardRelativesByBloodOutcome>
{
    public MemberOfTheBoardRelativesByBloodOutcome Execute(MemberOfTheBoardRelativesByBloodCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, input.Diagnostics); }
}
