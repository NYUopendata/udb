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
public sealed class SirdDirectorAndSupervisorListReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, SirdDirectorAndSupervisorListSource>
{
    public SirdDirectorAndSupervisorListSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.sird-director-and-supervisor-list.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校13僅接受第一工作表。");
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
        var rows = new List<SirdDirectorAndSupervisorListSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            rows.Add(new(checked((int)row.RowIndex!.Value), cells));
        }
        var source = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (original.Contains(token, StringComparison.Ordinal)) source = value;

        return new(original, source, headers, rows);
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<SirdDirectorAndSupervisorListCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<SirdDirectorAndSupervisorListCell>();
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
                    if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || !double.IsFinite(stored))
                        throw Fail("UnsupportedNumericPrecision", "General數值必須是有限數值。");
                    raw = stored.ToString("G15", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);


    ErrorCollection<SirdDirectorAndSupervisorListSource> IStage<ImportRequest, ErrorCollection<SirdDirectorAndSupervisorListSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class SirdDirectorAndSupervisorListValidateStage(AccountingSeedPipelineContext context) : IValidateStage<SirdDirectorAndSupervisorListSource, SirdDirectorAndSupervisorListValidated>
{
    public SirdDirectorAndSupervisorListValidated Execute(SirdDirectorAndSupervisorListSource input)
    {
        var required = new[] { "學年度", "學校代碼", "學校名稱", "學校財團法人名稱", "類別", "性別", "姓名", "本屆屆數", "本屆任期起日", "本屆任期迄日" };
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h))) throw SirdDirectorAndSupervisorListReadSourceStage.Fail("InvalidHeaders", "校13完整十欄表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw SirdDirectorAndSupervisorListReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }
            if (required.Any(h => !present.Contains(h))) throw SirdDirectorAndSupervisorListReadSourceStage.Fail("IncompleteSourceProfile", "每列必須保留完整十欄實體儲存格。", row.RowNumber);
        }
        return new(input);
    }

    ErrorCollection<SirdDirectorAndSupervisorListValidated> IStage<SirdDirectorAndSupervisorListSource, ErrorCollection<SirdDirectorAndSupervisorListValidated>>.Execute(SirdDirectorAndSupervisorListSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdDirectorAndSupervisorListApplyBusinessRulesStage(ISirdDirectorAndSupervisorListQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<SirdDirectorAndSupervisorListValidated, SirdDirectorAndSupervisorListRuled>
{
    public SirdDirectorAndSupervisorListRuled Execute(SirdDirectorAndSupervisorListValidated input)
    {
        var source = input.Source; var rows = new List<SirdDirectorAndSupervisorListBusinessRow>(); var diagnostics = new List<SirdDirectorAndSupervisorListDiagnostic>();
        foreach (var row in source.Rows)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                values[source.Headers[cell.Column]] = cell.Value.Trim();
            }
            string? university;
            try { university = query.GetUniversityKey(values["學校代碼"].PadLeft(4, '0')); }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw SirdDirectorAndSupervisorListReadSourceStage.Fail("ReferenceLookupUnavailable", "校13current學校查詢失敗。", row.RowNumber); }
            if (university is null) throw SirdDirectorAndSupervisorListReadSourceStage.Fail("ReferenceNotFound", "校13current學校無符合項目。", row.RowNumber, "學校代碼");
            var status = values["類別"] switch { "董事長" => "Chairman", "董事" => "Director", "監察人" => "Controller", "公益監察人" => "PublicController", _ => values["類別"] };
            var gender = values["性別"] switch { "男" => "Male", "女" => "Female", _ => values["性別"] };
            string begin, end;
            try { begin = SirdDirectorAndSupervisorListLegacyDate.Convert(values["本屆任期起日"]); end = SirdDirectorAndSupervisorListLegacyDate.Convert(values["本屆任期迄日"]); }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw SirdDirectorAndSupervisorListReadSourceStage.Fail("InvalidLegacyDate", "Legacy date conversion failed: " + ex.GetType().Name, row.RowNumber); }
            int year; DateTime anchor;
            try { year = int.Parse(values["學年度"], CultureInfo.CurrentCulture); anchor = DateTime.Parse($"{unchecked(year + 1911)}/10/15", CultureInfo.CurrentCulture); }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw SirdDirectorAndSupervisorListReadSourceStage.Fail("InvalidYear", "Legacy year validation failed: " + ex.GetType().Name, row.RowNumber, "學年度"); }
            void Diagnostic(string code, string field) => diagnostics.Add(new(code, row.RowNumber, field));
            if (string.IsNullOrEmpty(values["學校財團法人名稱"])) Diagnostic("EmptyCorporateName", "CorporateName");
            if (string.IsNullOrEmpty(gender)) Diagnostic("EmptyGender", "Gender");
            if (string.IsNullOrEmpty(begin) || string.IsNullOrEmpty(end)) Diagnostic("EmptyDates", "Dates");
            if (DateTime.TryParse(end, CultureInfo.CurrentCulture, out var endDate) && DateTime.TryParse(begin, CultureInfo.CurrentCulture, out var beginDate))
            {
                if (endDate < beginDate) Diagnostic("EndBeforeBegin", "Dates");
                // The legacy validation return is ignored; diagnostics cannot filter an otherwise retained role.
                try
                {
                    if (beginDate < anchor.AddYears(-4)) Diagnostic("BeginBeforeAnchorMinusFourYears", "BeginDate");
                    if (endDate > anchor.AddYears(4)) Diagnostic("EndAfterAnchorPlusFourYears", "EndDate");
                }
                catch (ArgumentOutOfRangeException) { throw SirdDirectorAndSupervisorListReadSourceStage.Fail("InvalidYear", "Legacy anchor window is out of range.", row.RowNumber, "學年度"); }
                if (!(anchor > beginDate && anchor <= endDate)) Diagnostic("AnchorOutsideTerm", "Dates");
            }
            if (status is "Chairman" or "Director" or "Controller" or "PublicController")
                rows.Add(new(year.ToString(CultureInfo.InvariantCulture), source.DataSource, university, values["學校財團法人名稱"], status, gender, values["姓名"], values["本屆屆數"].Length == 0 ? "-" : values["本屆屆數"], begin, end));
        }
        return new(source.OriginalPath, rows, diagnostics);
    }

    ErrorCollection<SirdDirectorAndSupervisorListRuled> IStage<SirdDirectorAndSupervisorListValidated, ErrorCollection<SirdDirectorAndSupervisorListRuled>>.Execute(SirdDirectorAndSupervisorListValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class SirdDirectorAndSupervisorListShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<SirdDirectorAndSupervisorListRuled, SirdDirectorAndSupervisorListShaped>
{
    public SirdDirectorAndSupervisorListShaped Execute(SirdDirectorAndSupervisorListRuled input) => new(input.OriginalPath, input.Rows.Select(r => new SirdDirectorAndSupervisorListTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CorporateName, r.Status, r.Gender, r.Name, r.Period, r.BeginDate, r.EndDate)).ToArray(), input.Diagnostics);
    ErrorCollection<SirdDirectorAndSupervisorListShaped> IStage<SirdDirectorAndSupervisorListRuled, ErrorCollection<SirdDirectorAndSupervisorListShaped>>.Execute(SirdDirectorAndSupervisorListRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class SirdDirectorAndSupervisorListPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<SirdDirectorAndSupervisorListShaped, SirdDirectorAndSupervisorListWritePlan>
{
    public SirdDirectorAndSupervisorListWritePlan Execute(SirdDirectorAndSupervisorListShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new SirdDirectorAndSupervisorListPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CorporateName, r.Status, r.Gender, r.Name, r.Period, r.BeginDate, r.EndDate, "Y", "N", "Robot", 1)).ToArray(), input.Diagnostics);
    ErrorCollection<SirdDirectorAndSupervisorListWritePlan> IStage<SirdDirectorAndSupervisorListShaped, ErrorCollection<SirdDirectorAndSupervisorListWritePlan>>.Execute(SirdDirectorAndSupervisorListShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdDirectorAndSupervisorListCommitStage(ISirdDirectorAndSupervisorListPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<SirdDirectorAndSupervisorListWritePlan, SirdDirectorAndSupervisorListCommitResult>
{
    public SirdDirectorAndSupervisorListCommitResult Execute(SirdDirectorAndSupervisorListWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics);
    ErrorCollection<SirdDirectorAndSupervisorListCommitResult> IStage<SirdDirectorAndSupervisorListWritePlan, ErrorCollection<SirdDirectorAndSupervisorListCommitResult>>.Execute(SirdDirectorAndSupervisorListWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class SirdDirectorAndSupervisorListProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<SirdDirectorAndSupervisorListCommitResult, SirdDirectorAndSupervisorListOutcome>
{
    public SirdDirectorAndSupervisorListOutcome Execute(SirdDirectorAndSupervisorListCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, input.Diagnostics); }
}
