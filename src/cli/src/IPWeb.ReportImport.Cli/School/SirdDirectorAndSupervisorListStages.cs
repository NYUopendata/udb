using IPWeb.ReportImport.Cli.Infrastructure.Normalization;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.ReportImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdDirectorAndSupervisorListReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, SirdDirectorAndSupervisorListSource>
{
    public SirdDirectorAndSupervisorListSource Execute(ImportRequest input)
    {
        try { return ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException && !(ex is AccountingImportException dsEx && dsEx.Issues.Any(i => i.Code.StartsWith("DataSource", StringComparison.Ordinal)))) { throw Fail("InvalidNormalizedInput", "校13須共用Python固定13文字欄、必填manifest與完整原件/config追溯。"); }
    }
    private static readonly string[] Fields = ["學年度","學校代碼","學校名稱","學校財團法人名稱","類別","性別","姓名","本屆屆數","本屆任期起日","本屆任期迄日"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private SirdDirectorAndSupervisorListSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        if (root.TryGetProperty("validationReportPath", out _))
        {
            var verified = PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
                Fields, FlatHeaders, ["school-sird-director-and-supervisor-list-hedb-114","school-sird-director-and-supervisor-list-tvedb-114"], true);
            context.SetSourceRowCount(verified.SourceRowCount);
            var dataSource = root.GetProperty("configId").GetString()!.Contains("-tvedb-", StringComparison.Ordinal) ? "TVEDB" : "HEDB";
            return new(verified.OriginalPath, dataSource, verified.Headers, verified.Rows.Select(r => new SirdDirectorAndSupervisorListSourceRow(r.RowNumber, r.Cells.Select(c => new SirdDirectorAndSupervisorListCell(c.Column, c.Value)).ToArray())).ToArray())
            { HasVerifiedStandardProvenance = true };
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
            id is not ("school-sird-director-and-supervisor-list-hedb-114" or "school-sird-director-and-supervisor-list-tvedb-114"))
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
        string[] expectedSourceHeaders=Fields;
        var expectedSheet=id=="school-sird-director-and-supervisor-list-hedb-114"?"工作表1":"工作表2";
        var declaredHeaders=mapping.GetProperty("sourceHeaders").EnumerateArray().ToArray();
        if(sheetName!=expectedSheet || declaredHeaders.Length!=1 || !Strings(declaredHeaders[0]).SequenceEqual(expectedSourceHeaders)) throw new InvalidDataException("Approved original source headers required.");
        var headerLedger=root.GetProperty("sourceHeaderLedger").EnumerateArray().ToArray();
        if(headerLedger.Length!=1 || headerLedger[0].GetProperty("sourceRow").GetInt32()!=1 || !Strings(headerLedger[0].GetProperty("sourceValues")).SequenceEqual(expectedSourceHeaders) ||
            !root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{1}) || root.GetProperty("sourceDataStartRow").GetInt32()!=2 || Strings(root.GetProperty("sourceHeaderMergedRanges")).Length!=0) throw new InvalidDataException("Original header inventory differs.");
        var seenHeaders=new HashSet<string>(StringComparer.Ordinal);
        foreach(var cell in headerLedger[0].GetProperty("sourceCells").EnumerateArray())
        {
            var col=cell.GetProperty("column").GetInt32();var coordinate=cell.GetProperty("coordinate").GetString()!;
            if(col<1 || col>expectedSourceHeaders.Length || coordinate!=$"{ExcelColumnName(col-1)}1" || !seenHeaders.Add(coordinate) || cell.GetProperty("rawValue").GetString()!=expectedSourceHeaders[col-1]) throw new InvalidDataException("Original header cell differs.");
        }
        if(seenHeaders.Count!=expectedSourceHeaders.Length) throw new InvalidDataException("Incomplete original header ledger.");
        var policy = mapping.GetProperty("physicalProjection");
        if (policy.GetProperty("numericFormats").EnumerateObject().Any())
            throw new InvalidDataException("Explicit empty numeric allowlist required.");
        if (policy.GetProperty("rowInventoryPolicy").GetString() != "physical-rows" || policy.GetProperty("sourceRowOrdinalHeader").GetString() != FlatHeaders[1])
            throw new InvalidDataException("Original physical row inventory and ordinal policy required.");
        var mapped = policy.GetProperty("columns").EnumerateArray().ToDictionary(x => x.GetProperty("sourceColumn").GetInt32(), x => x.GetProperty("targetHeader").GetString()!);
        if (mapped.Count!=Fields.Length || mapped.Any(x=>x.Key!=Array.IndexOf(expectedSourceHeaders,x.Value)+1)) throw new InvalidDataException("Approved semantic mapping differs.");
        if (mapped.Values.Distinct().Count() != mapped.Count || mapped.Values.Any(h => !Fields.Contains(h)) ||
            policy.GetProperty("sourceRowHeader").GetString() != FlatHeaders[0] || policy.GetProperty("presenceHeader").GetString() != FlatHeaders[^1] ||
            policy.GetProperty("formulaPolicy").GetString() != "reject" || policy.GetProperty("mergedPolicy").GetString() != "declared-header-only" ||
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
        var rows = new List<SirdDirectorAndSupervisorListSourceRow>();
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
            var business = new List<SirdDirectorAndSupervisorListCell>();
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
                rows.Add(new(number,business));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        var source = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (original.Contains(token, StringComparison.Ordinal)) source = value;
        source = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, original, source);
        return new(original,source,headers,rows);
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

    ErrorCollection<SirdDirectorAndSupervisorListSource> IStage<ImportRequest, ErrorCollection<SirdDirectorAndSupervisorListSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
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
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw SirdDirectorAndSupervisorListReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }
            if (required.Any(h => !present.Contains(h) && !(input.HasVerifiedStandardProvenance && h == "本屆屆數")))
                throw SirdDirectorAndSupervisorListReadSourceStage.Fail("IncompleteSourceProfile", "每列必須保留所需實體儲存格；新標準來源僅本屆屆數允許缺格。", row.RowNumber);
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
                values[source.Headers[cell.Column]] = cell.Value.Trim();
            }
            // 本批固定標準欄的空值政策；原件缺格的 presence 不作變更。
            if (source.HasVerifiedStandardProvenance) values.TryAdd("本屆屆數", "");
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
