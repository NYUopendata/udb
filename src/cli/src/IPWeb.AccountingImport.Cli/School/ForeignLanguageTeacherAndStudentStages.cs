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
public sealed class ForeignLanguageTeacherAndStudentReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, ForeignLanguageTeacherAndStudentSource>
{
    public ForeignLanguageTeacherAndStudentSource Execute(ImportRequest input)
    {
        string original;
        string[] legacyDefaults;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            legacyDefaults = root.GetProperty("legacyDefaultFields").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
            if (root.GetProperty("schema").GetString() != "ipweb.school.foreign-language-teacher-and-student.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校15僅接受第一工作表。");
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
        var expectedDefaults = headers.Values.Contains("專任師資") || headers.Values.Contains("兼任師資") ? Array.Empty<string>() : new[] { "FULL_TIME_TEACHER", "PART_TIME_TEACHER" };
        if (!legacyDefaults.SequenceEqual(expectedDefaults)) throw Fail("InvalidSourceManifest", "師資缺欄 model default provenance 不符合原件表頭。");
        var rows = new List<ForeignLanguageTeacherAndStudentSourceRow>();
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
    private static IReadOnlyList<ForeignLanguageTeacherAndStudentCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<ForeignLanguageTeacherAndStudentCell>();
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


    ErrorCollection<ForeignLanguageTeacherAndStudentSource> IStage<ImportRequest, ErrorCollection<ForeignLanguageTeacherAndStudentSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class ForeignLanguageTeacherAndStudentValidateStage(AccountingSeedPipelineContext context) : IValidateStage<ForeignLanguageTeacherAndStudentSource, ForeignLanguageTeacherAndStudentValidated>
{
    public ForeignLanguageTeacherAndStudentValidated Execute(ForeignLanguageTeacherAndStudentSource input)
    {
        string[] required = ["學年度", "學校代碼", "學校名稱", "新制學系代碼", "學系名稱", "授課語言", "本國學生男", "本國學生女", "境外學生男", "境外學生女"];
        string[] optional = ["學制代碼", "學制名稱", "學制班別名稱", "專任師資", "兼任師資", "支援專任師資", "學期"];
        var headers = input.Headers.Values.ToArray();
        var full = headers.Contains("專任師資"); var part = headers.Contains("兼任師資");
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)) || headers.Any(h => !required.Contains(h) && !optional.Contains(h)) || !headers.Contains("學制代碼") && !headers.Contains("學制名稱") || full != part || !full && input.DataSource != "TVEDB")
            throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("InvalidHeaders", "完整來源 profile 必須有學制欄、四學生 counts，師資兩欄僅技專允許同時缺少並保留 model default0。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                if (!present.Add(header)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("IncompleteSourceProfile", "實體欄重複。", row.RowNumber);
            }
            if (headers.Any(h => !present.Contains(h))) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("IncompleteSourceProfile", "不得以 model default 取代缺少的實體儲存格。", row.RowNumber);
        }
        return new(input);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentValidated> IStage<ForeignLanguageTeacherAndStudentSource, ErrorCollection<ForeignLanguageTeacherAndStudentValidated>>.Execute(ForeignLanguageTeacherAndStudentSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class ForeignLanguageTeacherAndStudentApplyBusinessRulesStage(IForeignLanguageTeacherAndStudentQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<ForeignLanguageTeacherAndStudentValidated, ForeignLanguageTeacherAndStudentRuled>
{
    public ForeignLanguageTeacherAndStudentRuled Execute(ForeignLanguageTeacherAndStudentValidated input)
    {
        var source = input.Source; var rows = new List<ForeignLanguageTeacherAndStudentBusinessRow>();
        foreach (var row in source.Rows)
        {
            var year = ""; var university = ""; var department = ""; var isced = ""; var system = ""; var language = "";
            var counts = new int[6];
            foreach (var cell in row.Cells.OrderBy(c => c.Column))
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                var header = source.Headers[cell.Column]; var value = cell.Value.Trim();
                switch (header)
                {
                    case "學年度": year = value; break;
                    case "學校代碼": university = query.GetUniversityKey(value.PadLeft(4, '0')); break;
                    case "新制學系代碼": isced = value; break;
                    case "學系名稱": department = value; break;
                    case "學制代碼": system = query.GetSystemKeyByCode(value); break;
                    case "學制名稱": system = query.GetSystemKeyByName(value); break;
                    case "授課語言": language = value; break;
                    case "學期": _ = value switch { "上" => "1", "下" => "2", _ => value }; break;
                    default:
                        var index = header switch { "本國學生男" => 0, "本國學生女" => 1, "境外學生男" => 2, "境外學生女" => 3, "專任師資" => 4, "兼任師資" => 5, _ => -1 };
                        if (index >= 0)
                        {
                            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var count)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("InvalidCount", "人數必須符合 signed Int32，不能以0替代解析失敗。", row.RowNumber, header);
                            counts[index] = count;
                        }
                        break;
                }
            }
            rows.Add(new(row.RowNumber, year, source.DataSource, "", university, department, isced, system, language, counts[0], counts[1], counts[2], counts[3], counts[4], counts[5]));
        }
        // Raw string distinct order is significant; input Semester never affects this legacy master lookup.
        foreach (var year in rows.Select(r => r.Year).Distinct(StringComparer.Ordinal).ToArray())
        {
            var master = query.GetReportMasterKey(year, "1");
            for (var i = 0; i < rows.Count; i++) if (rows[i].Year == year) rows[i] = rows[i] with { ReportMasterKey = master };
        }
        return new(source.OriginalPath, rows, []);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentRuled> IStage<ForeignLanguageTeacherAndStudentValidated, ErrorCollection<ForeignLanguageTeacherAndStudentRuled>>.Execute(ForeignLanguageTeacherAndStudentValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class ForeignLanguageTeacherAndStudentShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<ForeignLanguageTeacherAndStudentRuled, ForeignLanguageTeacherAndStudentShaped>
{
    public ForeignLanguageTeacherAndStudentShaped Execute(ForeignLanguageTeacherAndStudentRuled input)
    {
        var rows = new List<ForeignLanguageTeacherAndStudentTargetRow>(); var diagnostics = input.Diagnostics.ToList();
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (var row in input.Rows)
        {
            foreach (var (field, value) in new[] { ("RPT_MST_KEY", row.ReportMasterKey), ("UNIVERSITY_KEY", row.UniversityKey), ("TEACHING_UNIT_CHINESE_NAME", row.TeachingUnitChineseName), ("ISCED_ID", row.IscedId), ("EDU_SYSTEM_ID", row.EduSystemId), ("TEACHING_LANGUAGE", row.TeachingLanguage) })
            {
                var projected = encoding.GetString(encoding.GetBytes(value));
                var approved = field == "TEACHING_UNIT_CHINESE_NAME" ? value.Replace('\uF9E4', '\u7406').Replace('\uF969', '\u6578') : value;
                if (projected != approved) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("UnrepresentableVarchar", "CP950不可逆字元不在已核准的兩個系名相容漢字範圍。", row.SourceRowNumber, field);
                if (projected != value) diagnostics.Add(new("LegacyVarcharBestFitProjection", row.SourceRowNumber, field));
            }
            rows.Add(new(row.DataSource, row.ReportMasterKey, row.UniversityKey, row.TeachingUnitChineseName, row.IscedId, row.EduSystemId, row.TeachingLanguage, row.DomesticStudentMaleCount, row.DomesticStudentFemaleCount, row.ForeignStudentMaleCount, row.ForeignStudentFemaleCount, row.FullTimeTeacher, row.PartTimeTeacher));
        }
        return new(input.OriginalPath, rows, diagnostics);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentShaped> IStage<ForeignLanguageTeacherAndStudentRuled, ErrorCollection<ForeignLanguageTeacherAndStudentShaped>>.Execute(ForeignLanguageTeacherAndStudentRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class ForeignLanguageTeacherAndStudentPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<ForeignLanguageTeacherAndStudentShaped, ForeignLanguageTeacherAndStudentWritePlan>
{
    public ForeignLanguageTeacherAndStudentWritePlan Execute(ForeignLanguageTeacherAndStudentShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new ForeignLanguageTeacherAndStudentPlanRow(i, r.DataSource, r.ReportMasterKey, r.UniversityKey, r.TeachingUnitChineseName, r.IscedId, r.EduSystemId, r.TeachingLanguage, r.DomesticStudentMaleCount, r.DomesticStudentFemaleCount, r.ForeignStudentMaleCount, r.ForeignStudentFemaleCount, r.FullTimeTeacher, r.PartTimeTeacher, "Y", "N", "Robot", 1)).ToArray(), input.Diagnostics);
    ErrorCollection<ForeignLanguageTeacherAndStudentWritePlan> IStage<ForeignLanguageTeacherAndStudentShaped, ErrorCollection<ForeignLanguageTeacherAndStudentWritePlan>>.Execute(ForeignLanguageTeacherAndStudentShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class ForeignLanguageTeacherAndStudentCommitStage(IForeignLanguageTeacherAndStudentPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<ForeignLanguageTeacherAndStudentWritePlan, ForeignLanguageTeacherAndStudentCommitResult>
{
    public ForeignLanguageTeacherAndStudentCommitResult Execute(ForeignLanguageTeacherAndStudentWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics);
    ErrorCollection<ForeignLanguageTeacherAndStudentCommitResult> IStage<ForeignLanguageTeacherAndStudentWritePlan, ErrorCollection<ForeignLanguageTeacherAndStudentCommitResult>>.Execute(ForeignLanguageTeacherAndStudentWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class ForeignLanguageTeacherAndStudentProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<ForeignLanguageTeacherAndStudentCommitResult, ForeignLanguageTeacherAndStudentOutcome>
{
    public ForeignLanguageTeacherAndStudentOutcome Execute(ForeignLanguageTeacherAndStudentCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, input.Diagnostics); }
}
