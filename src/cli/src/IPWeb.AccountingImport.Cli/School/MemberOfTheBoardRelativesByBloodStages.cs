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
        MemberOfTheBoardRelativesByBloodSource result;
        try { result=ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException) { throw Fail("InvalidNormalizedInput", "校16須共用Python固定6文字欄及完整原件/config追溯。"); }
        return result;
    }
    private static readonly string[] Fields=["學年度","學校代碼","人數"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private MemberOfTheBoardRelativesByBloodSource ReadNormalized(ImportRequest input)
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
            id is not ("school-member-of-the-board-relatives-by-blood-hedb-113" or "school-member-of-the-board-relatives-by-blood-mixed-114"))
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
        var technical=id=="school-member-of-the-board-relatives-by-blood-mixed-114";
        string[] expectedSourceHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱","人數"];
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
        var formats=policy.GetProperty("numericFormats").EnumerateObject().ToArray();
        if(formats.Length!=(technical?2:1) || !policy.GetProperty("numericFormats").TryGetProperty("0",out var general) || general.GetString()!="finite-int32-integer" || technical && (!policy.GetProperty("numericFormats").TryGetProperty("3",out var grouped) || grouped.GetString()!="integer-grouped")) throw new InvalidDataException("Approved numeric profile differs.");
        if (policy.GetProperty("rowInventoryPolicy").GetString() != "physical-rows" || policy.GetProperty("sourceRowOrdinalHeader").GetString() != FlatHeaders[1])
            throw new InvalidDataException("Original physical row inventory and ordinal policy required.");
        var absent=Fields.Except(expectedSourceHeaders).ToArray();
        if(policy.GetProperty("constantColumns").GetArrayLength()!=0 || !Strings(policy.GetProperty("absentColumns")).SequenceEqual(absent)) throw new InvalidDataException("Optional source-column absence must be explicit.");
        var mapped = policy.GetProperty("columns").EnumerateArray().ToDictionary(x => x.GetProperty("sourceColumn").GetInt32(), x => x.GetProperty("targetHeader").GetString()!);
        if (mapped.Count!=expectedSourceHeaders.Count(Fields.Contains) || mapped.Any(x=>x.Key!=Array.IndexOf(expectedSourceHeaders,x.Value)+1)) throw new InvalidDataException("Approved semantic mapping differs.");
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
        var rows = new List<MemberOfTheBoardRelativesByBloodSourceRow>();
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
                if(col<1 || col>rawReport.Length || !originalColumns.Add(col) || cell.GetProperty("coordinate").GetString()!=$"{ExcelColumnName(col-1)}{number}" || cell.GetProperty("rawValue").GetString()!=rawReport[col-1] || (cell.GetProperty("type").GetString() is "s" or "inlineStr" or "str") && cell.GetProperty("value").GetString()!=rawReport[col-1]) throw new InvalidDataException("Original report cell/value binding differs.");
            }
            if(Enumerable.Range(1,rawReport.Length).Any(c=>!originalColumns.Contains(c)&&rawReport[c-1]!="")) throw new InvalidDataException("Report value has no original cell.");
            var covered = new HashSet<string>(StringComparer.Ordinal);
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();
            var business = new List<MemberOfTheBoardRelativesByBloodCell>();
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
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        return new(original,"MOE",headers,rows);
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

    ErrorCollection<MemberOfTheBoardRelativesByBloodSource> IStage<ImportRequest, ErrorCollection<MemberOfTheBoardRelativesByBloodSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class MemberOfTheBoardRelativesByBloodValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MemberOfTheBoardRelativesByBloodSource, MemberOfTheBoardRelativesByBloodValidated>
{
    public MemberOfTheBoardRelativesByBloodValidated Execute(MemberOfTheBoardRelativesByBloodSource input)
    {
        string[] required = ["學年度", "學校代碼", "人數"]; string[] optional = ["設立別", "學校類別", "學校名稱"];
        var h = input.Headers.Values.ToArray(); if (h.Distinct(StringComparer.Ordinal).Count() != h.Length || required.Any(x => !h.Contains(x)) || h.Any(x => !required.Contains(x) && !optional.Contains(x))) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("InvalidHeaders", "校16必需學年度、學校代碼及人數表頭。");
        foreach (var row in input.Rows) { var seen = new HashSet<int>(); foreach (var cell in row.Cells) { if (!input.Headers.ContainsKey(cell.Column) || !seen.Add(cell.Column)) throw MemberOfTheBoardRelativesByBloodReadSourceStage.Fail("InvalidHeaders", "實體儲存格表頭缺漏或重複。", row.RowNumber); } }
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
            foreach (var cell in row.Cells) { var header = input.Source.Headers[cell.Column]; switch (header) { case "學年度": year = cell.Value.Trim(); break; case "學校代碼": id = cell.Value.Trim().PadLeft(4, '0'); break; case "人數": count = cell.Value.Trim(); break; } }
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
