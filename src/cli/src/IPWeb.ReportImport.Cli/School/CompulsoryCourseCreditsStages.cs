using IPWeb.ReportImport.Cli.Infrastructure.Normalization;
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
public sealed class CompulsoryCourseCreditsReadSourceStage(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, ISirdAssistancesForStudentReportMasterQueryService masters, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, CompulsoryCourseCreditsSource>
{
    public CompulsoryCourseCreditsSource Execute(ImportRequest input)
    {
        CompulsoryCourseCreditsSource normalized;
        try { normalized = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "固定格式、來源追溯與完整原列原格對帳必須一致。"); }
        var headers = normalized.Headers;
        var rows = new List<CompulsoryCourseCreditsSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var systemCache = new Dictionary<(string, string), string>();
        var masterCache = new Dictionary<(string, string), string>();
        var missingUniversity = new List<ValidationIssue>();
        foreach (var row in normalized.Rows)
        {
            var cells = row.Cells;
            var universityKey = "";
            var systemKeys = new Dictionary<int, string>();
            string year = "", semester = "";
            try
            {
                foreach (var cell in cells)
                {
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                    var value = cell.Value.Trim();
                    if (header == "學年度") year = value;
                    if (header == "學期") semester = value switch { "上" => "1", "下" => "2", _ => value };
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
                if (!masterCache.TryGetValue((year, semester), out var master))
                    masterCache[(year, semester)] = master = masters.GetKey(year, semester)?.Key ?? "";
                if (string.IsNullOrWhiteSpace(universityKey))
                    missingUniversity.Add(new("UniversityLookupNotFound", "學校代碼查無有效學校（ACTIVE 且非舊校），不可寫入空的學校 key。", row.RowNumber, "學校代碼"));
                rows.Add(new(row.RowNumber, cells, universityKey, systemKeys, master, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture)));
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", row.RowNumber); }
        }
        if (missingUniversity.Count > 0) throw new AccountingImportException(missingUniversity);
        return new(normalized.OriginalPath, headers, rows);
    }

    private static readonly string[] Fields = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼(舊制統計處)", "學系代碼", "學系名稱", "學制名稱", "學制代碼", "專業必修學分數", "專業選修學分數"];
    private static readonly string[] FlatHeaders = ["原始列號", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private CompulsoryCourseCreditsSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        if (root.TryGetProperty("validationReportPath", out _))
        {
            var verified = PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
                Fields, FlatHeaders, ["school-compulsory-course-credits-hedb","school-compulsory-course-credits-tvedb"], false);
            context.SetSourceRowCount(verified.SourceRowCount);
            return new(verified.OriginalPath, verified.Headers, verified.Rows.Select(r => new CompulsoryCourseCreditsSourceRow(r.RowNumber, r.Cells.Select(c => new CompulsoryCourseCreditsCell(c.Column, c.Value)).ToArray(), "", new Dictionary<int,string>(), "", "")).ToArray());
        }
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
            id is not ("school-compulsory-course-credits-hedb" or "school-compulsory-course-credits-tvedb"))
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
        var headers = Fields.Select((h,i) => (h,i)).ToDictionary(x => x.i, x => x.h);
        var indices = headers.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);
        var inventory = root.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        var excluded = root.GetProperty("excludedRows").EnumerateArray().ToDictionary(x => x.GetProperty("sourceRow").GetInt32());
        if (inventory.Length == 0 || inventory.Length != root.GetProperty("sourceRowCount").GetInt32()) throw new InvalidDataException("Inventory count differs.");
        var rows = new List<CompulsoryCourseCreditsSourceRow>();
        var nextOutput = 2;
        var previous = 1;
        foreach (var entry in inventory)
        {
            var number = entry.GetProperty("sourceRow").GetInt32();
            if (number != ++previous) throw new InvalidDataException("Original rows must be contiguous.");
            var cells = entry.GetProperty("sourceCells").EnumerateArray().ToDictionary(c => c.GetProperty("coordinate").GetString()!, StringComparer.Ordinal);
            var covered = new HashSet<string>(StringComparer.Ordinal);
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();
            var business = new List<CompulsoryCourseCreditsCell>();
            string[] presence = [];
            var isExcluded = excluded.TryGetValue(number, out var exclusion);
            if (isExcluded)
            {
                if (outputs.Length != 0 || exclusion.GetProperty("reason").GetString() != "after-first-physical-blank-row" ||
                    !JsonElement.DeepEquals(exclusion.GetProperty("sourceCells"), entry.GetProperty("sourceCells")) ||
                    !JsonElement.DeepEquals(exclusion.GetProperty("sourceValues"), entry.GetProperty("sourceValues"))) throw new InvalidDataException("Excluded original row differs.");
            }
            else
            {
                if (nextOutput > flat.Count || flat[nextOutput-1][0] != number.ToString(CultureInfo.InvariantCulture)) throw new InvalidDataException("Original row binding differs.");
                presence = JsonSerializer.Deserialize<string[]>(flat[nextOutput-1][^1]) ?? throw new InvalidDataException("Presence required.");
                if (presence.Distinct().Count() != presence.Length || presence.Any(h => !indices.ContainsKey(h)) ||
                    !outputs.Select(o => o.GetProperty("targetHeader").GetString()).SequenceEqual(presence) ||
                    Fields.Where(h => !presence.Contains(h)).Any(h => flat[nextOutput-1][indices[h]+1] != "")) throw new InvalidDataException("Presence differs.");
            }
            foreach (var outputCell in outputs)
            {
                var coordinate = outputCell.GetProperty("sourceCoordinate").GetString()!;
                var h = outputCell.GetProperty("targetHeader").GetString()!;
                var value = outputCell.GetProperty("value").GetString()!;
                if (!covered.Add(coordinate) || !cells.TryGetValue(coordinate,out var originalCell) ||
                    !mapped.TryGetValue(originalCell.GetProperty("column").GetInt32(), out var mappedHeader) || h != mappedHeader ||
                    originalCell.GetProperty("value").GetString() != value || outputCell.GetProperty("outputRow").GetInt32() != nextOutput ||
                    flat[nextOutput-1][indices[h]+1] != value) throw new InvalidDataException("Output must bind one original cell.");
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
                rows.Add(new(number,business,"",new Dictionary<int,string>(),"",""));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || n > previous)) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        return new(original,headers,rows);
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

    ErrorCollection<CompulsoryCourseCreditsSource> IStage<ImportRequest, ErrorCollection<CompulsoryCourseCreditsSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class CompulsoryCourseCreditsValidateStage(AccountingSeedPipelineContext context) : IValidateStage<CompulsoryCourseCreditsSource, CompulsoryCourseCreditsValidated>
{
    public CompulsoryCourseCreditsValidated Execute(CompulsoryCourseCreditsSource input)
    {
        var h = input.Headers.Values.ToArray();
        string[] required = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼", "學系名稱", "專業必修學分數", "專業選修學分數"];
        if (h.Distinct(StringComparer.Ordinal).Count() != h.Length || required.Any(x => !h.Contains(x)) || !h.Any(x => x is "學制名稱" or "學制代碼"))
            throw CompulsoryCourseCreditsReadSourceStage.Fail("InvalidHeaders", "校2表頭缺漏或重複。");
        return new(input);
    }
    ErrorCollection<CompulsoryCourseCreditsValidated> IStage<CompulsoryCourseCreditsSource, ErrorCollection<CompulsoryCourseCreditsValidated>>.Execute(CompulsoryCourseCreditsSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class CompulsoryCourseCreditsApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<CompulsoryCourseCreditsValidated, CompulsoryCourseCreditsRuled>
{
    public CompulsoryCourseCreditsRuled Execute(CompulsoryCourseCreditsValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var (token, code) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal)) origin = code;
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<CompulsoryCourseCreditsBusinessRow>();
        foreach (var row in source.Rows)
        {
            string? college = null, isced = null, department = null, name = null, system = null;
            decimal compulsory = 0, elective = 0;
            foreach (var cell in row.Cells)
            {
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw CompulsoryCourseCreditsReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                switch (header)
                {
                    case "學院名稱": college = value; break;
                    case "學系代碼(舊制統計處)": department = value; break;
                    case "學系代碼": isced = value; break;
                    case "學系名稱": name = value; break;
                    case "學制代碼": case "學制名稱": system = row.SystemKeys.GetValueOrDefault(cell.Column, ""); break;
                    case "專業必修學分數": compulsory = Credit(value, row.RowNumber, header); break;
                    case "專業選修學分數": elective = Credit(value, row.RowNumber, header); break;
                }
            }
            if (string.IsNullOrEmpty(row.UniversityKey) || string.IsNullOrEmpty(isced)) isced = "-";
            if (string.IsNullOrEmpty(name)) name = "-";
            rows.Add(new(row.ReportMasterKey, origin, row.UniversityKey, college, isced, department, name, system, compulsory, elective, row.AuditDate));
        }
        return new(source.OriginalPath, rows);
    }
    private static decimal Credit(string value, int row, string field)
    {
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("zh-TW"), out var result))
            throw CompulsoryCourseCreditsReadSourceStage.Fail("InvalidCredit", "學分必須可解析為 decimal。", row, field);
        return result;
    }
    ErrorCollection<CompulsoryCourseCreditsRuled> IStage<CompulsoryCourseCreditsValidated, ErrorCollection<CompulsoryCourseCreditsRuled>>.Execute(CompulsoryCourseCreditsValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class CompulsoryCourseCreditsShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<CompulsoryCourseCreditsRuled, CompulsoryCourseCreditsShaped>
{
    public CompulsoryCourseCreditsShaped Execute(CompulsoryCourseCreditsRuled input) => new(input.OriginalPath, input.Rows.Select(r => new CompulsoryCourseCreditsTargetRow(r.ReportMasterKey, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.CompulsoryCredits, r.ElectiveCredits, r.AuditDate)).ToArray());
    ErrorCollection<CompulsoryCourseCreditsShaped> IStage<CompulsoryCourseCreditsRuled, ErrorCollection<CompulsoryCourseCreditsShaped>>.Execute(CompulsoryCourseCreditsRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class CompulsoryCourseCreditsPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<CompulsoryCourseCreditsShaped, CompulsoryCourseCreditsWritePlan>
{
    public CompulsoryCourseCreditsWritePlan Execute(CompulsoryCourseCreditsShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new CompulsoryCourseCreditsPlanRow(i, "", 1, r.ReportMasterKey, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.CompulsoryCredits, r.ElectiveCredits, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<CompulsoryCourseCreditsWritePlan> IStage<CompulsoryCourseCreditsShaped, ErrorCollection<CompulsoryCourseCreditsWritePlan>>.Execute(CompulsoryCourseCreditsShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class CompulsoryCourseCreditsCommitStage(ICompulsoryCourseCreditsPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<CompulsoryCourseCreditsWritePlan, CompulsoryCourseCreditsCommitResult>
{
    public CompulsoryCourseCreditsCommitResult Execute(CompulsoryCourseCreditsWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<CompulsoryCourseCreditsCommitResult> IStage<CompulsoryCourseCreditsWritePlan, ErrorCollection<CompulsoryCourseCreditsCommitResult>>.Execute(CompulsoryCourseCreditsWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class CompulsoryCourseCreditsProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<CompulsoryCourseCreditsCommitResult, CompulsoryCourseCreditsOutcome>
{
    public CompulsoryCourseCreditsOutcome Execute(CompulsoryCourseCreditsCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
