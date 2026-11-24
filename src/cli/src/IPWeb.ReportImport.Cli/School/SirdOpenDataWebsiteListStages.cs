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
public sealed class SirdOpenDataWebsiteListReadSourceStage(AccountingSeedPipelineContext context, SirdOpenDataWebsiteListReportOptions? options = null) : IReadSourceStage<ImportRequest, SirdOpenDataWebsiteListSource>
{
    public SirdOpenDataWebsiteListSource Execute(ImportRequest input)
    {
        SirdOpenDataWebsiteListSource result;
        try { result=ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException && !(ex is AccountingImportException dsEx && dsEx.Issues.Any(i => i.Code.StartsWith("DataSource", StringComparison.Ordinal)))) { throw Fail("InvalidNormalizedInput", "校14須共用Python固定10文字欄及完整原件/config追溯。"); }
        try { SirdOpenDataWebsiteListExcelReportExporter.ValidatePath(input,result.OriginalPath,options??new()); }
        catch(Exception ex) when(ex is not OutOfMemoryException) { throw Fail("InvalidReportOutput",ex.Message); }
        return result;
    }
    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","課程資訊公開網址","採購案件公告網址","學校資訊公開網址","採購案件公告網址2"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private SirdOpenDataWebsiteListSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        if (root.TryGetProperty("validationReportPath", out _))
        {
            var verified = PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
                Fields, FlatHeaders, ["school-sird-opendata-website-list-hedb-114","school-sird-opendata-website-list-tvedb-114","school-sird-opendata-website-list-controlled-seven-114"], true);
            context.SetSourceRowCount(verified.SourceRowCount);
            var dataSource = root.GetProperty("configId").GetString()!.Contains("-tvedb-", StringComparison.Ordinal) ? "TVEDB" : "HEDB";
            return new(verified.OriginalPath, dataSource, verified.Headers, verified.Rows.Select(r => new SirdOpenDataWebsiteListSourceRow(r.RowNumber, r.Cells.Select(c => new SirdOpenDataWebsiteListCell(c.Column, c.Value)).ToArray())).ToArray(), verified.OriginalHeaders, verified.Rows.Select(r => new SirdOpenDataWebsiteListOriginalReportRow(r.RowNumber, r.OriginalValues)).ToArray());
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
            id is not ("school-sird-opendata-website-list-hedb-114" or "school-sird-opendata-website-list-tvedb-114" or "school-sird-opendata-website-list-controlled-seven-114"))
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
        var seven=id=="school-sird-opendata-website-list-controlled-seven-114";
        string[] expectedSourceHeaders=seven?Fields.Take(4).Concat([Fields[6]]).Concat(Fields.Skip(4).Take(2)).ToArray():Fields.Take(6).ToArray();
        var expectedSheet="工作表1";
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
        var absent=seven?Array.Empty<string>():new[]{Fields[6]};
        if(policy.GetProperty("constantColumns").GetArrayLength()!=0 || !Strings(policy.GetProperty("absentColumns")).SequenceEqual(absent)) throw new InvalidDataException("Optional source-column absence must be explicit.");
        var mapped = policy.GetProperty("columns").EnumerateArray().ToDictionary(x => x.GetProperty("sourceColumn").GetInt32(), x => x.GetProperty("targetHeader").GetString()!);
        if (mapped.Count!=expectedSourceHeaders.Length || mapped.Any(x=>x.Key!=Array.IndexOf(expectedSourceHeaders,x.Value)+1)) throw new InvalidDataException("Approved semantic mapping differs.");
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
        var headers = Fields.Select((h,i) => (h,i)).Where(x=>!absent.Contains(x.h)).ToDictionary(x => x.i, x => x.h);
        var indices = headers.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);
        var inventory = root.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        var excluded = root.GetProperty("excludedRows").EnumerateArray().ToDictionary(x => x.GetProperty("sourceRow").GetInt32());
        if (inventory.Length == 0 || inventory.Length != root.GetProperty("sourceRowCount").GetInt32()) throw new InvalidDataException("Inventory count differs.");
        var physicalRows = root.GetProperty("sourcePhysicalRowNumbers").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        var lastRow = root.GetProperty("sourceLastRowNumber").GetInt32();
        if (physicalRows.Length != inventory.Length + 1 || physicalRows[0] != 1 || lastRow != physicalRows[^1] ||
            !physicalRows.SequenceEqual(physicalRows.Distinct().Order())) throw new InvalidDataException("Original worksheet extent differs.");
        var rows = new List<SirdOpenDataWebsiteListSourceRow>();
        var reportRows=new List<SirdOpenDataWebsiteListOriginalReportRow>();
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
            var rawValues=Strings(entry.GetProperty("sourceValues"));
            if(rawValues.Length>expectedSourceHeaders.Length || entry.GetProperty("derivedColumns").GetArrayLength()!=0) throw new InvalidDataException("Original report values or derived columns differ.");
            var missing=entry.GetProperty("missingColumns").EnumerateArray().ToArray();
            if(!missing.Select(x=>x.GetProperty("targetHeader").GetString()).SequenceEqual(absent) || missing.Any(x=>x.GetProperty("reason").GetString()!="source-column-absent")) throw new InvalidDataException("Original missing-column reasons differ.");
            var rawReport=Enumerable.Range(0,expectedSourceHeaders.Length).Select(i=>i<rawValues.Length?rawValues[i]:"").ToArray();
            var originalColumns=new HashSet<int>();
            foreach(var cell in cells.Values)
            {
                var col=cell.GetProperty("column").GetInt32();
                if(col<1 || col>rawReport.Length || !originalColumns.Add(col) || cell.GetProperty("coordinate").GetString()!=$"{ExcelColumnName(col-1)}{number}" || cell.GetProperty("rawValue").GetString()!=rawReport[col-1] || cell.GetProperty("value").GetString()!=rawReport[col-1]) throw new InvalidDataException("Original report cell/value binding differs.");
            }
            if(Enumerable.Range(1,rawReport.Length).Any(c=>!originalColumns.Contains(c)&&rawReport[c-1]!="")) throw new InvalidDataException("Report value has no original cell.");
            var covered = new HashSet<string>(StringComparer.Ordinal);
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();
            var business = new List<SirdOpenDataWebsiteListCell>();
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
                    Fields.Where(h => !presence.Contains(h)).Any(h => flat[nextOutput-1][Array.IndexOf(Fields,h)+2] != "")) throw new InvalidDataException("Presence differs.");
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
                reportRows.Add(new(number,rawReport));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        var source = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (Path.GetFileName(original).Contains(token, StringComparison.Ordinal)) source = value;
        source = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, original, source);
        return new(original,source,headers,rows,expectedSourceHeaders,reportRows);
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

    ErrorCollection<SirdOpenDataWebsiteListSource> IStage<ImportRequest, ErrorCollection<SirdOpenDataWebsiteListSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class SirdOpenDataWebsiteListValidateStage(AccountingSeedPipelineContext context) : IValidateStage<SirdOpenDataWebsiteListSource, SirdOpenDataWebsiteListValidated>
{
    public SirdOpenDataWebsiteListValidated Execute(SirdOpenDataWebsiteListSource input)
    {
        var required = new[] { "學年度", "學校代碼", "學校名稱", "課程資訊公開網址", "採購案件公告網址", "學校資訊公開網址" };
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)) || headers.Any(h => !required.Contains(h) && h != "採購案件公告網址2")) throw SirdOpenDataWebsiteListReadSourceStage.Fail("InvalidHeaders", "校14完整六欄或七欄表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw SirdOpenDataWebsiteListReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }
            if (headers.Any(h => !present.Contains(h))) throw SirdOpenDataWebsiteListReadSourceStage.Fail("IncompleteSourceProfile", "每列必須保留完整六欄或七欄實體儲存格。", row.RowNumber);
        }
        return new(input);
    }

    ErrorCollection<SirdOpenDataWebsiteListValidated> IStage<SirdOpenDataWebsiteListSource, ErrorCollection<SirdOpenDataWebsiteListValidated>>.Execute(SirdOpenDataWebsiteListSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListApplyBusinessRulesStage(ISirdOpenDataWebsiteListQueryService query, AccountingSeedPipelineContext context, ISirdOpenDataWebsiteListUrlChecker? checker = null, SirdOpenDataWebsiteListReportOptions? options = null) : IApplyBusinessRulesStage<SirdOpenDataWebsiteListValidated, SirdOpenDataWebsiteListRuled>
{
    public SirdOpenDataWebsiteListRuled Execute(SirdOpenDataWebsiteListValidated input)
    {
        var source = input.Source;
        var rows = new List<SirdOpenDataWebsiteListBusinessRow>();
        var diagnostics = new List<SirdOpenDataWebsiteListDiagnostic>();
        var requests = new List<SirdOpenDataWebsiteListUrlRequest>();
        // Complete the entire workbook's reference lookups before ShapeTarget coerces any year.
        foreach (var row in source.Rows)
        {
            var cells = row.Cells.ToArray();
            var values = cells.ToDictionary(c => source.Headers[c.Column], c => c.Value.Trim(), StringComparer.Ordinal);
            var university = query.GetUniversityKey(values["學校代碼"].PadLeft(4, '0'));
            foreach (var cell in cells)
            {
                var category = source.Headers[cell.Column] switch
                {
                    "課程資訊公開網址" => "COURSE",
                    "採購案件公告網址" => "PURCHASE",
                    "採購案件公告網址2" => "PURCHASE2",
                    "學校資訊公開網址" => "IR",
                    _ => null
                };
                if (category is null) continue;
                requests.Add(new(row.RowNumber, values["學年度"], values["學校代碼"], values["學校名稱"], source.Headers[cell.Column], category, cell.Value));
                var address = cell.Value.Trim();
                if (address.Length == 0 && category != "PURCHASE2")
                {
                    diagnostics.Add(new("BlankUrl", row.RowNumber, category));
                    address = "-";
                }
                rows.Add(new(values["學年度"], source.DataSource, university, category, address));
            }
        }
        var selectedOptions = options ?? new();
        var checks = (checker ?? new SirdOpenDataWebsiteListHttpUrlChecker()).Check(requests, selectedOptions);
        if (selectedOptions.SkipUrlChecks) diagnostics.Add(new("URL_ACCESSIBILITY_NOT_EVALUATED", 0, "URL"));
        diagnostics.AddRange(checks.Where(c => c.IsProblem).Select(c => new SirdOpenDataWebsiteListDiagnostic("Url" + c.Result, c.Request.SourceRowNumber, c.Request.Category)));
        return new(source.OriginalPath, rows, diagnostics, new(source, checks));
    }

    ErrorCollection<SirdOpenDataWebsiteListRuled> IStage<SirdOpenDataWebsiteListValidated, ErrorCollection<SirdOpenDataWebsiteListRuled>>.Execute(SirdOpenDataWebsiteListValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class SirdOpenDataWebsiteListShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<SirdOpenDataWebsiteListRuled, SirdOpenDataWebsiteListShaped>
{
    public SirdOpenDataWebsiteListShaped Execute(SirdOpenDataWebsiteListRuled input)
    {
        var rows = new List<SirdOpenDataWebsiteListTargetRow>();
        foreach (var row in input.Rows)
        {
            if (!int.TryParse(row.Year, NumberStyles.Integer, CultureInfo.CurrentCulture, out var year))
                throw SirdOpenDataWebsiteListReadSourceStage.Fail("InvalidYear", "學年度必須符合 legacy signed Int32 欄位。", field: "學年度");
            rows.Add(new(year, row.DataSource, row.UniversityKey, row.Category, row.WebAddress));
        }
        return new(input.OriginalPath, rows, input.Diagnostics, input.ReportContext);
    }

    ErrorCollection<SirdOpenDataWebsiteListShaped> IStage<SirdOpenDataWebsiteListRuled, ErrorCollection<SirdOpenDataWebsiteListShaped>>.Execute(SirdOpenDataWebsiteListRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class SirdOpenDataWebsiteListPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<SirdOpenDataWebsiteListShaped, SirdOpenDataWebsiteListWritePlan>
{
    public SirdOpenDataWebsiteListWritePlan Execute(SirdOpenDataWebsiteListShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new SirdOpenDataWebsiteListPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.Category, r.WebAddress, "Y", "N", "Robot", 1)).ToArray(), input.Diagnostics, input.ReportContext);
    ErrorCollection<SirdOpenDataWebsiteListWritePlan> IStage<SirdOpenDataWebsiteListShaped, ErrorCollection<SirdOpenDataWebsiteListWritePlan>>.Execute(SirdOpenDataWebsiteListShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListCommitStage(ISirdOpenDataWebsiteListPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<SirdOpenDataWebsiteListWritePlan, SirdOpenDataWebsiteListCommitResult>
{
    public SirdOpenDataWebsiteListCommitResult Execute(SirdOpenDataWebsiteListWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics, input.ReportContext);
    ErrorCollection<SirdOpenDataWebsiteListCommitResult> IStage<SirdOpenDataWebsiteListWritePlan, ErrorCollection<SirdOpenDataWebsiteListCommitResult>>.Execute(SirdOpenDataWebsiteListWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListProjectResultStage(AccountingSeedPipelineContext context, ISirdOpenDataWebsiteListReportExporter? exporter = null, SirdOpenDataWebsiteListReportOptions? options = null) : IProjectResultStage<SirdOpenDataWebsiteListCommitResult, SirdOpenDataWebsiteListOutcome>
{
    public SirdOpenDataWebsiteListOutcome Execute(SirdOpenDataWebsiteListCommitResult input)
    {
        var diagnostics = input.Diagnostics.ToList();
        SirdOpenDataWebsiteListReportResult? report = null;
        if (input.ReportContext is not null)
        {
            var selectedOptions = options ?? new();
            try { report = (exporter ?? new SirdOpenDataWebsiteListExcelReportExporter()).Export(input.ReportContext, context.Request, selectedOptions); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                report = new(false, SirdOpenDataWebsiteListExcelReportExporter.ResolvePath(context.Request, selectedOptions), input.ReportContext.Checks.Where(c => c.IsProblem).Select(c => c.Request.SourceRowNumber).Distinct().Count(), input.ReportContext.Checks.Count, "匯入已完成，報表匯出失敗，請勿重跑匯入：" + ex.Message);
            }
            if (!report.Success) diagnostics.Add(new("ReportExportFailed", 0, "Report"));
        }
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, diagnostics, report);
    }
}
