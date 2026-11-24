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
public sealed class StatUniversityLibearyAvgFeeReadSourceStage(IStatUniversityLibearyQueryService universities, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, StatUniversityLibearyAvgFeeSource>
{
    public StatUniversityLibearyAvgFeeSource Execute(ImportRequest input)
    {
        StatUniversityLibearyAvgFeeSource source;
        try { source = ReadNormalized(input); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { throw Fail("InvalidNormalizedInput", "校6必須使用共用Python固定15欄及完整來源追溯。"); }
        var rows = new List<StatUniversityLibearyAvgFeeSourceRow>();
        foreach (var row in source.Rows)
        {
            var universityKey = "";
            try
            {
                foreach (var cell in row.Cells)
                    if (source.Headers[cell.Column] == "學校代碼") universityKey = universities.GetUniversityKey(cell.Value.Trim().PadLeft(4, '0'));
                rows.Add(row with { UniversityKey = universityKey, AuditDate = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture) });
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校6參照或時鐘不可用。", row.RowNumber); }
        }
        return source with { Rows = rows };
    }

    internal static readonly string[] Fields = ["學年度", "學校代碼", "CURRENT_BOOK_FEE", "CURRENT_STUDENT_COUNT", "CURRENT_STUDENT_AVG_FEE", "NEARLY_1_BOOK_FEE", "NEARLY_1_STUDENT_COUNT", "NEARLY_1_STUDENT_AVG_FEE", "NEARLY_2_BOOK_FEE", "NEARLY_2_STUDENT_COUNT", "NEARLY_2_STUDENT_AVG_FEE", "NEARLY_3_BOOK_FEE"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private StatUniversityLibearyAvgFeeSource ReadNormalized(ImportRequest input)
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
            id is not ("school-stat-university-libeary-avg-fee-stat-114"))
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
        var rows = new List<StatUniversityLibearyAvgFeeSourceRow>();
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
            var business = new List<StatUniversityLibearyAvgFeeCell>();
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
                rows.Add(new(number,business,"",""));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n < 2 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        context.SetSourceRowCount(inventory.Length);
        return new(original,headers,rows);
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

    ErrorCollection<StatUniversityLibearyAvgFeeSource> IStage<ImportRequest, ErrorCollection<StatUniversityLibearyAvgFeeSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class StatUniversityLibearyAvgFeeValidateStage(AccountingSeedPipelineContext context) : IValidateStage<StatUniversityLibearyAvgFeeSource, StatUniversityLibearyAvgFeeValidated>
{
    public StatUniversityLibearyAvgFeeValidated Execute(StatUniversityLibearyAvgFeeSource input)
    {
        var required = StatUniversityLibearyAvgFeeReadSourceStage.Fields;
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || !headers.SequenceEqual(required))
            throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidHeaders", "年度/學校碼表頭缺漏、重複或來源無資料。");
        return new(input);
    }

    ErrorCollection<StatUniversityLibearyAvgFeeValidated> IStage<StatUniversityLibearyAvgFeeSource, ErrorCollection<StatUniversityLibearyAvgFeeValidated>>.Execute(StatUniversityLibearyAvgFeeSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class StatUniversityLibearyAvgFeeApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<StatUniversityLibearyAvgFeeValidated, StatUniversityLibearyAvgFeeRuled>
{
    private const NumberStyles Styles = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("zh-TW");
    public StatUniversityLibearyAvgFeeRuled Execute(StatUniversityLibearyAvgFeeValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, value)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = value;
        origin = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath, source.OriginalPath, origin);
        var rows = new List<StatUniversityLibearyAvgFeeBusinessRow>();
        foreach (var row in source.Rows)
        {
            string? yearText = null;
            var values = new decimal[10];
            foreach (var cell in row.Cells)
            {
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                if (header == "學年度")
                {
                    yearText = value;
                    continue;
                }

                if (header == "學校代碼")
                    continue;
                // Fixed semantic presence retains original selected-cell order.
                _ = Year(yearText, row.RowNumber);
                var index = Array.IndexOf(StatUniversityLibearyAvgFeeReadSourceStage.Fields, header) - 2;
                if (index < 0)
                    continue;
                if (index is 1 or 4 or 7)
                {
                    if (!int.TryParse(value, Styles, Culture, out var number))
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidStudentCount", "學生數須符合Int32及既有數值格式。", row.RowNumber, header);
                    values[index] = number;
                }
                else
                {
                    if (!decimal.TryParse(value, Styles, Culture, out var number))
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidFee", "費用須符合decimal及既有數值格式。", row.RowNumber, header);
                    var rounded = Math.Round(number, 0, MidpointRounding.AwayFromZero);
                    if (rounded < -999999999999999999m || rounded > 999999999999999999m)
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("FeeOutOfRange", "費用超過numeric(18,0)。", row.RowNumber, header);
                    values[index] = rounded;
                }
            }

            rows.Add(new(Year(yearText, row.RowNumber), origin, row.UniversityKey, values[0], (int)values[1], values[2], values[3], (int)values[4], values[5], values[6], (int)values[7], values[8], values[9], row.AuditDate));
        }

        return new(source.OriginalPath, rows);
    }

    private static int Year(string? value, int row)
    {
        if (!int.TryParse(value, NumberStyles.Integer, Culture, out var year) || year != 114)
            throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidYear", "必須先讀取合法年度，缺少年度不等於0。", row, "學年度");
        return year;
    }

    ErrorCollection<StatUniversityLibearyAvgFeeRuled> IStage<StatUniversityLibearyAvgFeeValidated, ErrorCollection<StatUniversityLibearyAvgFeeRuled>>.Execute(StatUniversityLibearyAvgFeeValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class StatUniversityLibearyAvgFeeShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<StatUniversityLibearyAvgFeeRuled, StatUniversityLibearyAvgFeeShaped>
{
    public StatUniversityLibearyAvgFeeShaped Execute(StatUniversityLibearyAvgFeeRuled input) => new(input.OriginalPath, input.Rows.Select(r => new StatUniversityLibearyAvgFeeTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CurrentBookFee, r.CurrentStudentCount, r.CurrentStudentAvgFee, r.Nearly1BookFee, r.Nearly1StudentCount, r.Nearly1StudentAvgFee, r.Nearly2BookFee, r.Nearly2StudentCount, r.Nearly2StudentAvgFee, r.Nearly3BookFee, r.AuditDate)).ToArray());
    ErrorCollection<StatUniversityLibearyAvgFeeShaped> IStage<StatUniversityLibearyAvgFeeRuled, ErrorCollection<StatUniversityLibearyAvgFeeShaped>>.Execute(StatUniversityLibearyAvgFeeRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class StatUniversityLibearyAvgFeePrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<StatUniversityLibearyAvgFeeShaped, StatUniversityLibearyAvgFeeWritePlan>
{
    public StatUniversityLibearyAvgFeeWritePlan Execute(StatUniversityLibearyAvgFeeShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new StatUniversityLibearyAvgFeePlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CurrentBookFee, r.CurrentStudentCount, r.CurrentStudentAvgFee, r.Nearly1BookFee, r.Nearly1StudentCount, r.Nearly1StudentAvgFee, r.Nearly2BookFee, r.Nearly2StudentCount, r.Nearly2StudentAvgFee, r.Nearly3BookFee, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<StatUniversityLibearyAvgFeeWritePlan> IStage<StatUniversityLibearyAvgFeeShaped, ErrorCollection<StatUniversityLibearyAvgFeeWritePlan>>.Execute(StatUniversityLibearyAvgFeeShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatUniversityLibearyAvgFeeCommitStage(IStatUniversityLibearyAvgFeePersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<StatUniversityLibearyAvgFeeWritePlan, StatUniversityLibearyAvgFeeCommitResult>
{
    public StatUniversityLibearyAvgFeeCommitResult Execute(StatUniversityLibearyAvgFeeWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<StatUniversityLibearyAvgFeeCommitResult> IStage<StatUniversityLibearyAvgFeeWritePlan, ErrorCollection<StatUniversityLibearyAvgFeeCommitResult>>.Execute(StatUniversityLibearyAvgFeeWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class StatUniversityLibearyAvgFeeProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<StatUniversityLibearyAvgFeeCommitResult, StatUniversityLibearyAvgFeeOutcome>
{
    public StatUniversityLibearyAvgFeeOutcome Execute(StatUniversityLibearyAvgFeeCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
