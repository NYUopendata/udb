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
public sealed class MoeLectureInfoReadSourceStage(IUniversityQueryService universities, IMoeLectureInfoCurrentSchoolQueryService schools, ISirdAssistancesForStudentReportMasterQueryService periods, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MoeLectureInfoSource>
{
    public MoeLectureInfoSource Execute(ImportRequest input)
    {
        MoeLectureInfoSource source;
        try { source = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "校4必須使用已驗證的共用Python固定格式與來源追溯。"); }
        var rows = new List<MoeLectureInfoSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var currentCache = new Dictionary<string, bool>(StringComparer.Ordinal);
        var nameCache = new Dictionary<string, string?>(StringComparer.Ordinal);
        var periodCache = new Dictionary<(string, string), string>();
        foreach (var row in source.Rows)
        {
            var universityKey = ""; var current = false; string? currentName = null;
            string year = "", semester = "";
            try
            {
                foreach (var cell in row.Cells)
                {
                    var header = source.Headers[cell.Column]; var value = cell.Value.Trim();
                    if (header == "學年度") year = value;
                    if (header == "學期") semester = value;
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
                rows.Add(row with { UniversityKey = universityKey, IsCurrent = current, PeriodKey = period,
                    AuditDate = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture), CurrentName = currentName });
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", row.RowNumber); }
        }
        return source with { Rows = rows };
    }

    private static readonly string[] Fields = ["學年度", "學期", "學校統計處代碼", "學校名稱", "學制班別", "科目類別", "必選修", "每學期課程開課數", "上課人數達100至199人", "上課人數達200人以上"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private MoeLectureInfoSource ReadNormalized(ImportRequest input)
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
            id is not ("school-moe-lecture-info-hedb-11302" or "school-moe-lecture-info-hedb-11401" or "school-moe-lecture-info-tvedb-11302" or "school-moe-lecture-info-tvedb-11401"))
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
        var rows = new List<MoeLectureInfoSourceRow>();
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
            var business = new List<MoeLectureInfoCell>();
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
                rows.Add(new(number,business,"",false,"",""));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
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

    ErrorCollection<MoeLectureInfoSource> IStage<ImportRequest, ErrorCollection<MoeLectureInfoSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class MoeLectureInfoValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeLectureInfoSource, MoeLectureInfoValidated>
{
    public MoeLectureInfoValidated Execute(MoeLectureInfoSource input)
    {
        string[] required = ["學年度", "學期", "學校統計處代碼", "學校名稱", "學制班別", "科目類別", "必選修", "每學期課程開課數", "上課人數達100至199人", "上課人數達200人以上"];
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || !headers.SequenceEqual(required))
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
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<MoeLectureInfoBusinessRow>();
        var issues = new List<ValidationIssue>(source.Issues ?? []);
        var accepted = new HashSet<(string, string, string, string)>();
        foreach (var row in source.Rows)
        {
            string year = "", semester = "", system = "", subject = "", course = "", name = "";
            int each = 0, between = 0, over = 0;
            foreach (var cell in row.Cells)
            {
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
            if (string.IsNullOrWhiteSpace(row.UniversityKey))
                throw MoeLectureInfoReadSourceStage.Fail("UniversityLookupNotFound", "學校代碼查無有效學校（ACTIVE 且非舊校），不可寫入空的學校 key。", row.RowNumber, "學校統計處代碼");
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
