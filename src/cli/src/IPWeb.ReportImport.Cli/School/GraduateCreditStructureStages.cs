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
public sealed class GraduateCreditStructureReadSourceStage(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, GraduateCreditStructureSource>
{
    public GraduateCreditStructureSource Execute(ImportRequest input)
    {
        GraduateCreditStructureSource normalized;
        try { normalized = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "固定格式、來源追溯、原列序與完整原格對帳必須一致。"); }
        var headers = normalized.Headers;
        var rows = new List<GraduateCreditStructureSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var systemCache = new Dictionary<(string, string), string>();
        var missingUniversity = new List<ValidationIssue>();
        foreach (var row in normalized.Rows)
        {
            var cells = row.Cells;
            var universityKey = "";
            var systemKeys = new Dictionary<int, string>();
            var auditDates = new Dictionary<int, string>();
            try
            {
                foreach (var cell in cells)
                {
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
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
                if (string.IsNullOrWhiteSpace(universityKey))
                    missingUniversity.Add(new("UniversityLookupNotFound", "學校代碼查無有效學校（ACTIVE 且非舊校），不可寫入空的學校 key。", row.RowNumber, "學校代碼"));
                rows.Add(new(row.RowNumber, row.AreaOrdinal, cells, universityKey, systemKeys, auditDates));
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", row.RowNumber); }
        }
        if (missingUniversity.Count > 0) throw new AccountingImportException(missingUniversity);
        return new(normalized.OriginalPath, headers, rows, normalized.AreaAllocationCount);
    }

    private static readonly string[] Fields = ["學年度", "學校代碼", "學院名稱", "學系代碼(舊制統計處)", "學系代碼(新制統計處代碼)", "學系名稱", "學制名稱", "學制代碼", "畢業專業學分數必修", "畢業專業學分數選修", "畢業通識/共同學分數必修", "畢業通識/共同學分數選修", "畢業實習學分數校內必修", "畢業實習學分數校內選修", "畢業實習學分數校外必修", "畢業實習學分數校外選修", "其他畢業學分數", "畢業總學分數"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private GraduateCreditStructureSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        if (root.TryGetProperty("validationReportPath", out _))
        {
            var verified = PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
                Fields, FlatHeaders, ["school-graduate-credit-structure-hedb","school-graduate-credit-structure-tvedb"], true);
            context.SetSourceRowCount(verified.SourceRowCount);
            return new(verified.OriginalPath, verified.Headers, verified.Rows.Select(r => new GraduateCreditStructureSourceRow(r.RowNumber, r.Ordinal, r.Cells.Select(c => new GraduateCreditStructureCell(c.Column, c.Value)).ToArray(), "", new Dictionary<int,string>(), new Dictionary<int,string>())).ToArray(), verified.SourceRowCount);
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
            id is not ("school-graduate-credit-structure-hedb" or "school-graduate-credit-structure-tvedb"))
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
        var physicalRows = root.GetProperty("sourcePhysicalRowNumbers").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        var lastRow = root.GetProperty("sourceLastRowNumber").GetInt32();
        if (physicalRows.Length != inventory.Length + 1 || physicalRows[0] != 1 || lastRow != physicalRows[^1] ||
            !physicalRows.SequenceEqual(physicalRows.Distinct().Order())) throw new InvalidDataException("Original worksheet extent differs.");
        var rows = new List<GraduateCreditStructureSourceRow>();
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
            var business = new List<GraduateCreditStructureCell>();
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
                rows.Add(new(number,sourceOrdinal,business,"",new Dictionary<int,string>(),new Dictionary<int,string>()));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        return new(original,headers,rows,lastRow-1);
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

    ErrorCollection<GraduateCreditStructureSource> IStage<ImportRequest, ErrorCollection<GraduateCreditStructureSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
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
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<GraduateCreditStructureBusinessRow>();
        var diagnostics = new List<GraduateCreditStructureDiagnostic>();
        var firstRowByKey = new Dictionary<(string, string?, string?, string, string?), int>();
        foreach (var row in source.Rows)
        {
            string? year = null, college = null, isced = null, department = null, name = null, system = null, systemName = null, systemCode = null;
            var subjects = new List<GraduateCreditStructureSubject>();
            foreach (var cell in row.Cells)
            {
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
                    case "學制名稱": systemName = value; system = row.SystemKeys.GetValueOrDefault(cell.Column, ""); break;
                    case "學制代碼": systemCode = value; system = row.SystemKeys.GetValueOrDefault(cell.Column, ""); break;
                }
                if (CreditMapping.TryGetValue(header, out var kind))
                    subjects.Add(new(kind.Class, kind.SubjectType, Credit(value, row.RowNumber, header), row.AuditDates[cell.Column]));
            }
            if (string.IsNullOrEmpty(department)) department = "-";
            var total = subjects.FirstOrDefault(s => s.Class == "Total");
            if (name is null || total is null)
                throw GraduateCreditStructureReadSourceStage.Fail("MissingRequiredCell", "學系名稱與總學分實體儲存格必須存在。", row.RowNumber);
            // Legacy parity (FrmSirdGraduateCreditStructure): both warnings are emitted before the exclusion filter and never block the row.
            if (total.Credits == 0)
                diagnostics.Add(new("TotalCreditsZero", row.RowNumber, "畢業總學分數", "畢業總學分等於 0；請確認。"));
            var duplicateKey = (row.UniversityKey, college, isced, name, system);
            // Legacy compares against rows already accepted by the filter.
            if (firstRowByKey.TryGetValue(duplicateKey, out var firstRow))
                diagnostics.Add(new("DuplicateSourceRow", row.RowNumber, "Row", $"與第{firstRow}列的學校、學院、學系代碼、學系名稱、學制相同（資料列重覆）；兩列皆匯入，請確認。"));
            if (name.Contains("中心", StringComparison.Ordinal) || (name.Contains("不分", StringComparison.Ordinal) && total.Credits == 0)) continue;
            firstRowByKey.TryAdd(duplicateKey, row.RowNumber);
            if (IsFourYearDayBachelor(systemName, systemCode, name) && total.Credits < MinimumBachelorTotalCredits)
                diagnostics.Add(new("BachelorTotalCreditsBelowMinimum", row.RowNumber, "畢業總學分數",
                    $"日間四年制學士班畢業總學分 {total.Credits:0.##} 低於 {MinimumBachelorTotalCredits}；請確認。"));
            rows.Add(new(year, origin, row.UniversityKey, college, isced, department, name, system, row.AreaOrdinal, subjects));
        }
        if (rows.Count == 0) throw GraduateCreditStructureReadSourceStage.Fail("EmptyEligibleBatch", "沒有可匯入的學分資料。");
        return new(source.OriginalPath, source.AreaAllocationCount, rows, diagnostics);
    }
    public const int MinimumBachelorTotalCredits = 128;
    // Short-duration programmes (post-baccalaureate, multi-skill, two-year, industry practice / seasonal
    // cohorts) legitimately graduate with fewer credits and are not held to the four-year minimum.
    // 領航專班 are four-year day classes and remain subject to the rule.
    private static readonly string[] ShortProgrammeMarkers = ["學士後", "多元", "二年制", "實務", "季班", "製造專班", "工程專班"];
    public static bool IsFourYearDayBachelor(string? systemName, string? systemCode, string departmentName)
        => (systemName is "四技(日)" or "學士班" || systemCode is "RB1")
           && !ShortProgrammeMarkers.Any(m => departmentName.Contains(m, StringComparison.Ordinal));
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
    public GraduateCreditStructureShaped Execute(GraduateCreditStructureRuled input) => new(input.OriginalPath, input.AreaAllocationCount, input.Rows.SelectMany(r => r.Subjects.Select(c => new GraduateCreditStructureTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, c.Class, c.SubjectType, c.Credits, c.AuditDate, r.AreaOrdinal))).ToArray(), input.Diagnostics);
    ErrorCollection<GraduateCreditStructureShaped> IStage<GraduateCreditStructureRuled, ErrorCollection<GraduateCreditStructureShaped>>.Execute(GraduateCreditStructureRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class GraduateCreditStructurePrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<GraduateCreditStructureShaped, GraduateCreditStructureWritePlan>
{
    public GraduateCreditStructureWritePlan Execute(GraduateCreditStructureShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.AreaAllocationCount, input.Rows.Select((r, i) => new GraduateCreditStructurePlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.Class, r.SubjectType, r.Credits, "Y", "N", r.AuditDate, "Robot", 1, "", r.AreaOrdinal)).ToArray(), input.Diagnostics);
    ErrorCollection<GraduateCreditStructureWritePlan> IStage<GraduateCreditStructureShaped, ErrorCollection<GraduateCreditStructureWritePlan>>.Execute(GraduateCreditStructureShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class GraduateCreditStructureCommitStage(IGraduateCreditStructurePersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<GraduateCreditStructureWritePlan, GraduateCreditStructureCommitResult>
{
    public GraduateCreditStructureCommitResult Execute(GraduateCreditStructureWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics);
    ErrorCollection<GraduateCreditStructureCommitResult> IStage<GraduateCreditStructureWritePlan, ErrorCollection<GraduateCreditStructureCommitResult>>.Execute(GraduateCreditStructureWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class GraduateCreditStructureProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<GraduateCreditStructureCommitResult, GraduateCreditStructureOutcome>
{
    public GraduateCreditStructureOutcome Execute(GraduateCreditStructureCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, input.Diagnostics ?? []);
    }
}
