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
public sealed class MoeLectureInfoReadSourceStage(IUniversityQueryService universities, IMoeLectureInfoCurrentSchoolQueryService schools, ISirdAssistancesForStudentReportMasterQueryService periods, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MoeLectureInfoSource>
{
    public MoeLectureInfoSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.moe-lecture-info.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex)when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校4僅接受第一工作表。");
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
        var rows = new List<MoeLectureInfoSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var currentCache = new Dictionary<string, bool>(StringComparer.Ordinal);
        var nameCache = new Dictionary<string, string?>(StringComparer.Ordinal);
        var periodCache = new Dictionary<(string, string), string>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            var universityKey = "";
            var current = false;
            string? currentName = null;
            string year = "", semester = "";
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.IsBlank && cell.Column > cells.Count)
                        break;
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", checked((int)row.RowIndex!.Value));
                    var value = cell.Value.Trim();
                    if (header == "學年度")
                        year = value;
                    if (header == "學期")
                        semester = value;
                    if (header == "學校統計處代碼")
                    {
                        if (!universityCache.TryGetValue(value, out universityKey))
                            universityCache[value] = universityKey = universities.GetUniversityKey(value)?.UNIVERSITY_KEY?.Trim() ?? "";
                        if (!currentCache.TryGetValue(value, out current))
                            currentCache[value] = current = schools.IsCurrent(value);
                        if (!nameCache.TryGetValue(value, out currentName))
                            nameCache[value] = currentName = schools.GetCurrentName(value);
                    }
                }

                if (!periodCache.TryGetValue((year, semester), out var period))
                    periodCache[(year, semester)] = period = periods.GetKey(year, semester)?.Key ?? "";
                rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)), cells, universityKey, current, period, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture), currentName));
            }
            catch (AccountingImportException)
            {
                throw;
            }
            catch (Exception ex)when (ex is not OutOfMemoryException)
            {
                throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", checked((int)row.RowIndex!.Value));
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
    private static IReadOnlyList<MoeLectureInfoCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<MoeLectureInfoCell>();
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
                        throw Fail("UnsupportedNumericPrecision", "校4 numeric General 必須為 Int32 整數。");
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
    ErrorCollection<MoeLectureInfoSource> IStage<ImportRequest, ErrorCollection<MoeLectureInfoSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class MoeLectureInfoValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeLectureInfoSource, MoeLectureInfoValidated>
{
    public MoeLectureInfoValidated Execute(MoeLectureInfoSource input)
    {
        string[] required = ["學年度", "學期", "學校統計處代碼", "學校名稱", "學制班別", "科目類別", "必選修", "每學期課程開課數", "上課人數達100至199人", "上課人數達200人以上"];
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw MoeLectureInfoReadSourceStage.Fail("InvalidHeaders", "校4表頭缺漏、重複或來源無資料。");
        return new(input);
    }

    ErrorCollection<MoeLectureInfoValidated> IStage<MoeLectureInfoSource, ErrorCollection<MoeLectureInfoValidated>>.Execute(MoeLectureInfoSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class MoeLectureInfoApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MoeLectureInfoValidated, MoeLectureInfoRuled>
{
    public MoeLectureInfoRuled Execute(MoeLectureInfoValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, value)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT"),
            ("會計處", "ACCOUNTING"),
            ("教育部", "MOE")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = value;
        var rows = new List<MoeLectureInfoBusinessRow>();
        var issues = new List<ValidationIssue>(source.Issues ?? []);
        var accepted = new HashSet<(string, string, string, string)>();
        foreach (var row in source.Rows)
        {
            string year = "", semester = "", system = "", subject = "", course = "", name = "";
            int each = 0, between = 0, over = 0;
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw MoeLectureInfoReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                switch (header)
                {
                    case "學年度":
                        year = value;
                        break;
                    case "學期":
                        semester = value;
                        break;
                    case "學校名稱":
                        name = value;
                        break;
                    case "學制班別":
                        system = value switch
                        {
                            "二專(日間)" => "2R",
                            "五專" => "5",
                            "學士班(日間)" => "4R",
                            "不分學制" => "Other",
                            _ => value
                        };
                        break;
                    case "科目類別":
                        subject = value switch
                        {
                            "專業科目" => "Professional",
                            "共同科目" => "Common",
                            "通識科目" => "GeneralEducation",
                            _ => value
                        };
                        break;
                    case "必選修":
                        course = value switch
                        {
                            "必修" => "Required",
                            "必選修" => "Optional",
                            "選修" => "Elective",
                            _ => value
                        };
                        break;
                    case "每學期課程開課數":
                        each = Count(value, row.RowNumber, header);
                        break;
                    case "上課人數達100至199人":
                        between = Count(value, row.RowNumber, header);
                        break;
                    case "上課人數達200人以上":
                        over = Count(value, row.RowNumber, header);
                        break;
                }
            }

            if (row.CurrentName is not null && row.CurrentName != name)
                issues.Add(new("WarningSchoolNameMismatch", "學校名稱與現行學校資料不一致；依legacy保留。", row.RowNumber, "學校名稱"));
            var key = (row.UniversityKey, system, subject, course);
            if (accepted.Contains(key) || !row.IsCurrent)
                continue;
            accepted.Add(key);
            rows.Add(new(year, semester, row.PeriodKey, origin, row.UniversityKey, system, subject, course, each, between, over, row.AuditDate));
        }

        if (rows.Count == 0)
            throw MoeLectureInfoReadSourceStage.Fail("EmptyEligibleBatch", "沒有可匯入的校4資料。");
        var first = rows[0].PeriodKey;
        if (rows.Any(r => r.Year != rows[0].Year || r.Semester != rows[0].Semester))
            issues.Add(new("WarningMixedPeriod", "來源含多報期；依legacy全批使用第一保留列報期。", null, "學年度/學期"));
        return new(source.OriginalPath, rows.Select(r => r with { PeriodKey = first }).ToArray(), issues);
    }

    private static int Count(string value, int row, string field)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.GetCultureInfo("zh-TW"), out var count))
            throw MoeLectureInfoReadSourceStage.Fail("InvalidCount", "課程數必須可解析為Int32。", row, field);
        return count;
    }

    ErrorCollection<MoeLectureInfoRuled> IStage<MoeLectureInfoValidated, ErrorCollection<MoeLectureInfoRuled>>.Execute(MoeLectureInfoValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class MoeLectureInfoShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MoeLectureInfoRuled, MoeLectureInfoShaped>
{
    public MoeLectureInfoShaped Execute(MoeLectureInfoRuled input) => new(input.OriginalPath, input.Rows.Select(r => new MoeLectureInfoTargetRow(r.PeriodKey, r.DataSource, r.UniversityKey, r.SystemId, r.SubjectType, r.CourseType, r.EachSemesterCount, r.Between100And199Count, r.Over200Count, r.AuditDate)).ToArray(), input.Issues);
    ErrorCollection<MoeLectureInfoShaped> IStage<MoeLectureInfoRuled, ErrorCollection<MoeLectureInfoShaped>>.Execute(MoeLectureInfoRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class MoeLectureInfoPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MoeLectureInfoShaped, MoeLectureInfoWritePlan>
{
    public MoeLectureInfoWritePlan Execute(MoeLectureInfoShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new MoeLectureInfoPlanRow(i, "", 1, r.PeriodKey, r.DataSource, r.UniversityKey, r.SystemId, r.SubjectType, r.CourseType, r.EachSemesterCount, r.Between100And199Count, r.Over200Count, "Y", "N", r.AuditDate, "Robot", 1)).ToArray(), input.Issues);
    ErrorCollection<MoeLectureInfoWritePlan> IStage<MoeLectureInfoShaped, ErrorCollection<MoeLectureInfoWritePlan>>.Execute(MoeLectureInfoShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoeLectureInfoCommitStage(IMoeLectureInfoPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MoeLectureInfoWritePlan, MoeLectureInfoCommitResult>
{
    public MoeLectureInfoCommitResult Execute(MoeLectureInfoWritePlan input) => new(persistence.Commit(input, context.Request), input.Issues);
    ErrorCollection<MoeLectureInfoCommitResult> IStage<MoeLectureInfoWritePlan, ErrorCollection<MoeLectureInfoCommitResult>>.Execute(MoeLectureInfoWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MoeLectureInfoProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MoeLectureInfoCommitResult, MoeLectureInfoOutcome>
{
    public MoeLectureInfoOutcome Execute(MoeLectureInfoCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, input.Issues ?? [], context.SnapshotStageTraces(), input.Persistence);
    }
}
