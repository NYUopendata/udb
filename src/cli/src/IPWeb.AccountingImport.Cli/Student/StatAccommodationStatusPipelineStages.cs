using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;
using System.Text.RegularExpressions;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Governance;
using IP.Report.Domain.Shared;
namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatAccommodationStatusReadSourceStage(OpenXmlWorksheetReader reader, StatAccommodationStatusSeedPipelineContext? context = null)
    : IReadSourceStage<StatAccommodationStatusImportRequest, IReadOnlyList<StatAccommodationStatusSourceWorkbook>>
{
    public IReadOnlyList<StatAccommodationStatusSourceWorkbook> Execute(StatAccommodationStatusImportRequest input)
    {
        var result = new List<StatAccommodationStatusSourceWorkbook>(); var sourceCount = 0;
        foreach (var file in input.Files)
        {
            SourceWorkbook source;
            if (file.Grade == "N")
            {
                try { source = ReadNormalized(file, out var count); sourceCount += count; }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                { throw new AccountingImportException([new("InvalidNormalizedInput", "校8須共用Python固定20文字欄與完整manifest/config/header/data來源追溯。", null, null)]); }
            }
            else
            {
                // Transitional grade 1 path is separately migrated in school 9.
                source = reader.Read(new ImportRequest(file.FilePath, file.SheetName, input.Target == ReportPersistenceTarget.Json, "json", null, input.Target, input.OutputPath));
                sourceCount += source.Rows.Count;
            }
            result.Add(new(source,file.Grade,file.Semester));
        }
        context?.SetSourceRowCount(sourceCount);
        return result;
    }
    ErrorCollection<IReadOnlyList<StatAccommodationStatusSourceWorkbook>> IStage<StatAccommodationStatusImportRequest, ErrorCollection<IReadOnlyList<StatAccommodationStatusSourceWorkbook>>>.Execute(StatAccommodationStatusImportRequest input)
        => StatAccommodationStatusSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => input.Files.Count, static output => output.Sum(s => s.Source.Rows.Count), _ => { });
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
    private static readonly string[] Fields = ["學年度", "設立別", "學校類別", "學校名稱", "縣市名稱", "申請學校宿舍人數", "自有宿舍住宿人數小計", "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數小計", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女", "學生校外租屋人數小計", "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例", "學校代碼"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private SourceWorkbook ReadNormalized(StatAccommodationStatusSourceFile input, out int sourceCount)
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
            id is not ("school-stat-accommodation-status-all-114"))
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
        if (policy.GetProperty("numericFormats").EnumerateObject().Any(x=>x.Value.GetProperty("policy").GetString()!="finite-raw-lexeme")) throw new InvalidDataException("Finite raw lexeme profile required.");
        int[] headerRows = [1,2,3,4,5];
        if (!policy.GetProperty("headerRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(headerRows) ||
            !root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(headerRows) || root.GetProperty("sourceDataStartRow").GetInt32()!=6)
            throw new InvalidDataException("Header inventory differs.");
        var headerLedger = root.GetProperty("sourceHeaderLedger").EnumerateArray().ToArray();
        if (headerLedger.Length!=5 || !Strings(root.GetProperty("sourceHeaderMergedRanges")).Order().SequenceEqual(Strings(policy.GetProperty("headerMergedRanges")).Order())) throw new InvalidDataException("Header ledger differs.");
        for (var i=0;i<5;i++)
        {
            var entry=headerLedger[i];
            if(entry.GetProperty("sourceRow").GetInt32()!=i+1 || Strings(entry.GetProperty("sourceValues")).Length!=17) throw new InvalidDataException("Header row differs.");
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var cell in entry.GetProperty("sourceCells").EnumerateArray())
            {
                var column=cell.GetProperty("column").GetInt32();var coordinate=cell.GetProperty("coordinate").GetString()!;
                if(column<1 || column>17 || coordinate!=$"{ExcelColumnName(column-1)}{i+1}" || !seen.Add(coordinate) || cell.GetProperty("rawValue").ValueKind!=JsonValueKind.String) throw new InvalidDataException("Original header cell differs.");
            }
        }
        if (policy.GetProperty("rowInventoryPolicy").GetString() != "physical-rows" || policy.GetProperty("sourceRowOrdinalHeader").GetString() != FlatHeaders[1])
            throw new InvalidDataException("Original physical row inventory and ordinal policy required.");
        var mapped = policy.GetProperty("columns").EnumerateArray().ToDictionary(x => x.GetProperty("sourceColumn").GetInt32(), x => x.GetProperty("targetHeader").GetString()!);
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
        if (physicalRows.Length != inventory.Length + 5 || !physicalRows.Take(5).SequenceEqual(headerRows) || lastRow != physicalRows[^1] ||
            !physicalRows.SequenceEqual(physicalRows.Distinct().Order())) throw new InvalidDataException("Original worksheet extent differs.");
        var rows = new List<WorksheetRow>();
        var sourceOrdinal = -1;
        var nextOutput = 2;
        var previous = 5;
        foreach (var entry in inventory)
        {
            var number = entry.GetProperty("sourceRow").GetInt32();
            sourceOrdinal++;
            if (number <= previous || number != physicalRows[sourceOrdinal+5] || entry.GetProperty("sourceRowOrdinal").GetInt32() != sourceOrdinal)
                throw new InvalidDataException("Original physical row/ordinal binding differs.");
            previous = number;
            var cells = entry.GetProperty("sourceCells").EnumerateArray().ToDictionary(c => c.GetProperty("coordinate").GetString()!, StringComparer.Ordinal);
            var covered = new HashSet<string>(StringComparer.Ordinal);
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();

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
                rows.Add(new(number,flat[nextOutput-2].Skip(2).Take(Fields.Length).ToArray()));
            }
        }
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n <= 5 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
        sourceCount = inventory.Length;
        return new(output,sheetName!,Fields,rows,input.SourceManifestPath);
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

}

[Stage("Validate")]
public sealed class StatAccommodationStatusValidateStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IValidateStage<IReadOnlyList<StatAccommodationStatusSourceWorkbook>, IReadOnlyList<StatAccommodationStatusValidatedSource>>
{
    private static readonly string[] RequiredHeaders = ["學年度", "學校代碼", "縣市名稱", "申請學校宿舍人數",
        "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女",
        "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例"];
    public IReadOnlyList<StatAccommodationStatusValidatedSource> Execute(IReadOnlyList<StatAccommodationStatusSourceWorkbook> input)
    {
        var issues = new List<ValidationIssue>(); var result = new List<StatAccommodationStatusValidatedSource>();
        if (input.Count == 0) issues.Add(new("MissingSources", "At least one source is required.", null, null));
        foreach (var source in input)
        {
            if (source.Grade is not ("N" or "1")) issues.Add(new("InvalidGrade", "Grade must be N or 1.", null, "Grade"));
            if (source.Semester is not ("1" or "2")) issues.Add(new("InvalidSemester", "Semester must be 1 or 2.", null, "Semester"));
            if (source.Source.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
            var headers = new Dictionary<string,int>(StringComparer.Ordinal);
            for (var i = 0; i < source.Source.Headers.Count; i++)
                if (!headers.TryAdd(source.Source.Headers[i].Trim(), i)) issues.Add(new("DuplicateHeader", "Duplicate header.", null, source.Source.Headers[i]));
            foreach (var header in RequiredHeaders)
                if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing {header}.", null, header));
            if (!RequiredHeaders.All(headers.ContainsKey)) continue;
            foreach (var row in source.Source.Rows)
            {
                if (RequiredHeaders.Any(h => headers[h] >= row.Cells.Count))
                { issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null)); continue; }
            }
            result.Add(new(source, headers));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
        return result;
    }
    ErrorCollection<IReadOnlyList<StatAccommodationStatusValidatedSource>> IStage<IReadOnlyList<StatAccommodationStatusSourceWorkbook>, ErrorCollection<IReadOnlyList<StatAccommodationStatusValidatedSource>>>.Execute(IReadOnlyList<StatAccommodationStatusSourceWorkbook> input)
        => StatAccommodationStatusSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Sum(s => s.Source.Rows.Count), static output => output.Sum(s => s.Source.Source.Rows.Count));
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatAccommodationStatusApplyBusinessRulesStage(IUniversityKeyResolver university, IStatAccommodationStatusReferenceQueryService references, StatAccommodationStatusSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<IReadOnlyList<StatAccommodationStatusValidatedSource>, IReadOnlyList<StatAccommodationStatusRuledRow>>
{
    private const NumberStyles NumericStyles = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    public IReadOnlyList<StatAccommodationStatusRuledRow> Execute(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
    {
        ValidatePeriods(input);
        var result = new List<StatAccommodationStatusRuledRow>();
        foreach (var source in input)
        foreach (var row in source.Source.Source.Rows)
        {
            string Cell(string header) => row.Cells[source.Headers[header]].Trim();
            var year = Cell("學年度");
            string? master;
            try { master = references.GetReportMasterKey(year, source.Source.Semester)?.Key; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReferenceLookupUnavailable", ex.Message, row.RowNumber, "Year")]); }
            if (string.IsNullOrWhiteSpace(master)) throw new AccountingImportException([new("ReportMasterLookupNotFound", "Report master key is required.", row.RowNumber, "Year")]);
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey)) throw new AccountingImportException([new("UniversityKeyNotFound", "University key is required.", row.RowNumber, "UniversityId")]);
            var countyName = Regex.Replace(Cell("縣市名稱"), @"[\d-]", string.Empty).Trim();
            string countyId;
            try { countyId = references.GetCountyId(countyName)?.Id ?? string.Empty; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReferenceLookupUnavailable", ex.Message, row.RowNumber, "CountyName")]); }
            var values = new StatAccommodationStatusValues(ParseInt(Cell("申請學校宿舍人數")),
                ParseInt(Cell("自有宿舍住宿人數男")), ParseInt(Cell("自有宿舍住宿人數女")),
                ParseInt(Cell("學校租賃宿舍住宿人數男")), ParseInt(Cell("學校租賃宿舍住宿人數女")),
                ParseInt(Cell("學生校外租屋人數男")), ParseInt(Cell("學生校外租屋人數女")), ParseDecimal(Cell("學校提供住宿之比例")));
            result.Add(new(row.RowNumber, master.Trim(), "STAT", universityKey.Trim(), countyId, source.Source.Grade, values));
        }
        return result;
    }
    private static void ValidatePeriods(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
    {
        var issues = new List<ValidationIssue>();
        string? period = null;
        foreach (var source in input)
        foreach (var row in source.Source.Source.Rows)
        {
            var year = row.Cells[source.Headers["學年度"]].Trim();
            if (!int.TryParse(year, out var value) || value <= 0)
                issues.Add(new("InvalidYear", "Year must be positive.", row.RowNumber, "Year"));
            var rowPeriod = year + "/" + source.Source.Semester;
            period ??= rowPeriod;
            if (rowPeriod != period)
                issues.Add(new("MixedPeriod", "All profiles must use the same period.", row.RowNumber, "Year"));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
    }
    private static int ParseInt(string value) => int.TryParse(value, NumericStyles, CultureInfo.CurrentCulture, out var number) ? number : 0;
    private static decimal ParseDecimal(string value) => decimal.TryParse(value, NumericStyles, CultureInfo.CurrentCulture, out var number) ? number : 0m;
    ErrorCollection<IReadOnlyList<StatAccommodationStatusRuledRow>> IStage<IReadOnlyList<StatAccommodationStatusValidatedSource>, ErrorCollection<IReadOnlyList<StatAccommodationStatusRuledRow>>>.Execute(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
        => StatAccommodationStatusSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Sum(s => s.Source.Source.Rows.Count), static output => output.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class StatAccommodationStatusShapeTargetStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IShapeTargetStage<IReadOnlyList<StatAccommodationStatusRuledRow>, IReadOnlyList<StatAccommodationStatusRow>>
{
    public IReadOnlyList<StatAccommodationStatusRow> Execute(IReadOnlyList<StatAccommodationStatusRuledRow> input)
    {
        var result = new List<StatAccommodationStatusRow>();
        foreach (var row in input)
            result.Add(new StatAccommodationStatusRow(row.SourceRowNumber, row.ReportMasterKey,
                row.DataSource, row.UniversityKey, row.CountyId, row.Grade, row.Values.NumberOfApplicants,
                row.Values.OwnersResidenceMale, row.Values.OwnersResidenceFemale, row.Values.RentResidenceMale,
                row.Values.RentResidenceFemale, row.Values.OutsideResidenceMale, row.Values.OutsideResidenceFemale,
                RoundTargetPercent(row.Values.ResidencePercent, row.SourceRowNumber)));
        return result;
    }
    private static decimal RoundTargetPercent(decimal value, int sourceRowNumber)
    {
        var rounded = decimal.Round(value, 4, MidpointRounding.AwayFromZero);
        if (rounded is < -999999.9999m or > 999999.9999m)
            throw new AccountingImportException([new("InvalidPercent", "Rounded percent exceeds decimal(10,4) capacity.", sourceRowNumber, "ResidencePercent")]);
        return rounded;
    }
    ErrorCollection<IReadOnlyList<StatAccommodationStatusRow>> IStage<IReadOnlyList<StatAccommodationStatusRuledRow>, ErrorCollection<IReadOnlyList<StatAccommodationStatusRow>>>.Execute(IReadOnlyList<StatAccommodationStatusRuledRow> input)
        => StatAccommodationStatusSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class StatAccommodationStatusPrepareWriteStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IPrepareWriteStage<IReadOnlyList<StatAccommodationStatusRow>, StatAccommodationStatusWritePlan>
{
    public StatAccommodationStatusWritePlan Execute(IReadOnlyList<StatAccommodationStatusRow> input)
        => new("STAT_ACCOMMODATION_STATUS", context?.Request.Target != ReportPersistenceTarget.Mssql,
            input.Select((row, i) => new StatAccommodationStatusWriteRow(i, $"AC{i+1:0000000000}", 1,
                row.ReportMasterKey, row.DataSource, row.UniversityKey, row.CountyId, row.Grade,
                row.NumberOfApplicants, row.OwnersResidenceMale, row.OwnersResidenceFemale, row.RentResidenceMale,
                row.RentResidenceFemale, row.OutsideResidenceMale, row.OutsideResidenceFemale,
                row.ResidencePercent, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<StatAccommodationStatusWritePlan> IStage<IReadOnlyList<StatAccommodationStatusRow>, ErrorCollection<StatAccommodationStatusWritePlan>>.Execute(IReadOnlyList<StatAccommodationStatusRow> input)
        => StatAccommodationStatusSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatAccommodationStatusCommitStage(IStatAccommodationStatusPersistence persistence, StatAccommodationStatusSeedPipelineContext? context = null)
    : ICommitStage<StatAccommodationStatusWritePlan, StatAccommodationStatusCommitResult>
{
    public StatAccommodationStatusCommitResult Execute(StatAccommodationStatusWritePlan input) => new(input, persistence.Commit(input, RequiredContext().Request));
    ErrorCollection<StatAccommodationStatusCommitResult> IStage<StatAccommodationStatusWritePlan, ErrorCollection<StatAccommodationStatusCommitResult>>.Execute(StatAccommodationStatusWritePlan input)
        => StatAccommodationStatusSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class StatAccommodationStatusProjectResultStage(StatAccommodationStatusSeedPipelineContext context)
    : IProjectResultStage<StatAccommodationStatusCommitResult, StatAccommodationStatusImportOutcome>
{
    public StatAccommodationStatusImportOutcome Execute(StatAccommodationStatusCommitResult input) => Project(input);
    private StatAccommodationStatusImportOutcome Project(StatAccommodationStatusCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    StatAccommodationStatusImportOutcome IStage<StatAccommodationStatusCommitResult, StatAccommodationStatusImportOutcome>.Execute(StatAccommodationStatusCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
