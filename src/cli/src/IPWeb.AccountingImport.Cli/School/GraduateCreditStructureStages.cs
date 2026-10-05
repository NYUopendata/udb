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
public sealed class GraduateCreditStructureReadSourceStage(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, GraduateCreditStructureSource>
{
    public GraduateCreditStructureSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.graduate-credit-structure.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        using var doc = SpreadsheetDocument.Open(input.FilePath, false);
        var book = doc.WorkbookPart ?? throw Fail("InvalidWorkbook", "Workbook part missing.");
        var selected = book.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault(s => input.SheetName is null || s.Name?.Value == input.SheetName);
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
        var rows = new List<GraduateCreditStructureSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var systemCache = new Dictionary<(string, string), string>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank)) break;
            var universityKey = "";
            var systemKeys = new Dictionary<int, string>();
            var auditDates = new Dictionary<int, string>();
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.IsBlank && cell.Column > cells.Count) break;
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", checked((int)row.RowIndex!.Value));
                    var value = cell.Value.Trim();
                    if (GraduateCreditStructureApplyBusinessRulesStage.CreditMapping.ContainsKey(header))
                        auditDates[cell.Column] = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
                    if (header == "學校代碼")
                    {
                        var code = value.PadLeft(4, '0');
                        if (!universityCache.TryGetValue(code, out universityKey))
                            universityCache[code] = universityKey = universities.GetUniversityKey(code)?.UNIVERSITY_KEY?.Trim() ?? "";
                    }
                    if (header is "學制名稱" or "學制代碼")
                    {
                        if (!systemCache.TryGetValue((header, value), out var key))
                            systemCache[(header, value)] = key = (header == "學制名稱" ? systems.ByName(value) : systems.ByCode(value))?.SYSTEM_DET_KEY?.Trim() ?? "";
                        systemKeys[cell.Column] = key;
                    }
                }
                rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)), rows.Count, cells, universityKey, systemKeys, auditDates));
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", checked((int)row.RowIndex!.Value)); }
        }
        return new(original, headers, rows, checked((int)(physical.Max(r => r.RowIndex?.Value ?? 0) - 1)));
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<GraduateCreditStructureCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<GraduateCreditStructureCell>();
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
                if (!blank && format is not (0 or 49))
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0)
                {
                    if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || !double.IsFinite(stored)
                        || !decimal.TryParse(stored.ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out var displayed)
                        || Math.Abs(displayed) >= 100000000m || displayed * 100m != decimal.Truncate(displayed * 100m))
                        throw Fail("UnsupportedNumericPrecision", "數值超出已核准的 General 顯示精度或範圍。");
                    raw = displayed.ToString("G29", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);

    ErrorCollection<GraduateCreditStructureSource> IStage<ImportRequest, ErrorCollection<GraduateCreditStructureSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class GraduateCreditStructureValidateStage(AccountingSeedPipelineContext context) : IValidateStage<GraduateCreditStructureSource, GraduateCreditStructureValidated>
{
    public GraduateCreditStructureValidated Execute(GraduateCreditStructureSource input)
    {
        var h = input.Headers.Values.ToArray();
        string[] required = ["學年度", "學校代碼", "學系名稱", "畢業總學分數"];
        if (h.Distinct(StringComparer.Ordinal).Count() != h.Length || required.Any(x => !h.Contains(x)) || !h.Any(x => x is "學制名稱" or "學制代碼") || input.Rows.Count == 0)
            throw GraduateCreditStructureReadSourceStage.Fail("InvalidHeaders", "校3表頭缺漏、重複或來源無資料。");
        return new(input);
    }
    ErrorCollection<GraduateCreditStructureValidated> IStage<GraduateCreditStructureSource, ErrorCollection<GraduateCreditStructureValidated>>.Execute(GraduateCreditStructureSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class GraduateCreditStructureApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<GraduateCreditStructureValidated, GraduateCreditStructureRuled>
{
    public static IReadOnlyDictionary<string, (string Class, string SubjectType)> CreditMapping { get; } = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
    {
        ["畢業專業學分數必修"] = ("Profession", "Compulsory"),
        ["畢業專業學分數選修"] = ("Profession", "Elective"),
        ["畢業通識/共同學分數必修"] = ("Common", "Compulsory"),
        ["畢業通識/共同學分數選修"] = ("Common", "Elective"),
        ["畢業實習學分數校內必修"] = ("InPractical", "Compulsory"),
        ["畢業實習學分數校內選修"] = ("InPractical", "Elective"),
        ["畢業實習學分數校外必修"] = ("OutSidePractical", "Compulsory"),
        ["畢業實習學分數校外選修"] = ("OutSidePractical", "Elective"),
        ["其他畢業學分數"] = ("Other", "N"),
        ["畢業總學分數"] = ("Total", "N"),
    };
    public GraduateCreditStructureRuled Execute(GraduateCreditStructureValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal)) origin = value;
        var rows = new List<GraduateCreditStructureBusinessRow>();
        foreach (var row in source.Rows)
        {
            string? year = null, college = null, isced = null, department = null, name = null, system = null;
            var subjects = new List<GraduateCreditStructureSubject>();
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw GraduateCreditStructureReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                switch (header)
                {
                    case "學年度": year = value; break;
                    case "學院名稱": college = value; break;
                    case "學系代碼(舊制統計處)": department = value; break;
                    case "學系代碼(新制統計處代碼)": isced = value; break;
                    case "學系名稱": name = value; break;
                    case "學制名稱": case "學制代碼": system = row.SystemKeys.GetValueOrDefault(cell.Column, ""); break;
                }
                if (CreditMapping.TryGetValue(header, out var kind))
                    subjects.Add(new(kind.Class, kind.SubjectType, Credit(value, row.RowNumber, header), row.AuditDates[cell.Column]));
            }
            if (string.IsNullOrEmpty(department)) department = "-";
            var total = subjects.FirstOrDefault(s => s.Class == "Total");
            if (name is null || total is null)
                throw GraduateCreditStructureReadSourceStage.Fail("MissingRequiredCell", "學系名稱與總學分實體儲存格必須存在。", row.RowNumber);
            if (name.Contains("中心", StringComparison.Ordinal) || (name.Contains("不分", StringComparison.Ordinal) && total.Credits == 0)) continue;
            rows.Add(new(year, origin, row.UniversityKey, college, isced, department, name, system, row.AreaOrdinal, subjects));
        }
        if (rows.Count == 0) throw GraduateCreditStructureReadSourceStage.Fail("EmptyEligibleBatch", "沒有可匯入的學分資料。");
        return new(source.OriginalPath, source.AreaAllocationCount, rows);
    }
    private static decimal Credit(string value, int row, string field)
    {
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("zh-TW"), out var result))
            throw GraduateCreditStructureReadSourceStage.Fail("InvalidCredit", "學分必須可解析為 decimal。", row, field);
        return result;
    }
    ErrorCollection<GraduateCreditStructureRuled> IStage<GraduateCreditStructureValidated, ErrorCollection<GraduateCreditStructureRuled>>.Execute(GraduateCreditStructureValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class GraduateCreditStructureShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<GraduateCreditStructureRuled, GraduateCreditStructureShaped>
{
    public GraduateCreditStructureShaped Execute(GraduateCreditStructureRuled input) => new(input.OriginalPath, input.AreaAllocationCount, input.Rows.SelectMany(r => r.Subjects.Select(c => new GraduateCreditStructureTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, c.Class, c.SubjectType, c.Credits, c.AuditDate, r.AreaOrdinal))).ToArray());
    ErrorCollection<GraduateCreditStructureShaped> IStage<GraduateCreditStructureRuled, ErrorCollection<GraduateCreditStructureShaped>>.Execute(GraduateCreditStructureRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class GraduateCreditStructurePrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<GraduateCreditStructureShaped, GraduateCreditStructureWritePlan>
{
    public GraduateCreditStructureWritePlan Execute(GraduateCreditStructureShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.AreaAllocationCount, input.Rows.Select((r, i) => new GraduateCreditStructurePlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.Class, r.SubjectType, r.Credits, "Y", "N", r.AuditDate, "Robot", 1, "", r.AreaOrdinal)).ToArray());
    ErrorCollection<GraduateCreditStructureWritePlan> IStage<GraduateCreditStructureShaped, ErrorCollection<GraduateCreditStructureWritePlan>>.Execute(GraduateCreditStructureShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class GraduateCreditStructureCommitStage(IGraduateCreditStructurePersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<GraduateCreditStructureWritePlan, GraduateCreditStructureCommitResult>
{
    public GraduateCreditStructureCommitResult Execute(GraduateCreditStructureWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<GraduateCreditStructureCommitResult> IStage<GraduateCreditStructureWritePlan, ErrorCollection<GraduateCreditStructureCommitResult>>.Execute(GraduateCreditStructureWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class GraduateCreditStructureProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<GraduateCreditStructureCommitResult, GraduateCreditStructureOutcome>
{
    public GraduateCreditStructureOutcome Execute(GraduateCreditStructureCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
