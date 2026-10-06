using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Security.Cryptography;
using System.Globalization;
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
public sealed class SirdAssistancesForStudentReadSourceStage(OpenXmlWorksheetReader reader, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IReadSourceStage<SirdAssistancesForStudentImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(SirdAssistancesForStudentImportRequest input)
    {
        if (input.DataSource is not ("HEDB" or "TVEDB"))
            throw new AccountingImportException([new("InvalidDataSource", "Use higher-a/HEDB or technical-a/TVEDB; MOE is no longer a persisted sector.", null, "DataSource")]);
        var profile = input.SourceProfile;
        if (string.IsNullOrWhiteSpace(profile))
            throw Failure("SourceProfileRequired", "All targets require an explicit approved source profile and manifest.");
        if (profile is "higher-a" or "technical-a")
        {
            if (input.DataSource != (profile=="higher-a"?"HEDB":"TVEDB")) throw Failure("SourceProfileMismatch", "Profile and sector must agree.");
            try { var normalized=ReadNormalized(input,out var count); context?.SetSourceRowCount(count); return normalized; }
            catch(Exception ex) when(ex is not OutOfMemoryException) { throw Failure("InvalidNormalizedInput", "校10須共用Python固定14文字欄與來源/config/derived/absent完整追溯。"); }
        }
        string? manifestYear = null, manifestSemester = null;
        if (profile is not null)
        {
            var sector = profile switch { "higher-a" or "higher-non-a" => "HEDB", "technical-a" or "technical-non-a" => "TVEDB", _ => null };
            if (sector != input.DataSource) throw Failure("SourceProfileMismatch", "Profile and sector must agree.");
            if (string.IsNullOrWhiteSpace(input.SourceManifestPath)) throw Failure("SourceManifestRequired", "Approved profile requires a v2 manifest.");
            try
            {
                var file = Path.GetFullPath(input.FilePath); var manifest = Path.GetFullPath(input.SourceManifestPath);
                RejectSymlink(file); RejectSymlink(manifest);
                using var doc = JsonDocument.Parse(File.ReadAllText(manifest)); var m = doc.RootElement;
                var original = Path.GetFullPath(m.GetProperty("sourcePath").GetString()!); RejectSymlink(original);
                if (new[] { file, manifest, original }.Distinct(StringComparer.Ordinal).Count() != 3 ||
                    m.GetProperty("schema").GetString() != "ipweb.school.assistances.source-manifest.v2" ||
                    m.GetProperty("profile").GetString() != profile || m.GetProperty("dataSource").GetString() != sector ||
                    Path.GetFullPath(m.GetProperty("outputPath").GetString()!) != file ||
                    Hash(file) != m.GetProperty("outputSha256").GetString() || Hash(original) != m.GetProperty("sourceSha256").GetString())
                    throw new InvalidDataException("Source provenance does not match.");
                var period = m.GetProperty("period"); manifestYear = period.GetProperty("year").GetString(); manifestSemester = period.GetProperty("semester").GetString();
                if (!int.TryParse(manifestYear, out var year) || year <= 0 || manifestSemester is not ("1" or "2")) throw new InvalidDataException("Manifest period is invalid.");
            }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw Failure("SourceManifestMismatch", ex.Message); }
        }
        else if (input.SourceManifestPath is not null) throw Failure("SourceProfileRequired", "Manifest requires its source profile.");
        var workbook = reader.Read(new ImportRequest(input.FilePath, input.SheetName,
            input.Target == ReportPersistenceTarget.Json, "json", null, input.Target, input.OutputPath));
        if (profile is not null)
        {
            var yearIndex = workbook.Headers.ToList().IndexOf("學年度"); var semesterIndex = workbook.Headers.ToList().IndexOf("學期");
            if (yearIndex < 0 || semesterIndex < 0 || workbook.Rows.Any(r => r.Cells.Count <= Math.Max(yearIndex, semesterIndex) ||
                r.Cells[yearIndex].Trim() != manifestYear || (r.Cells[semesterIndex].Trim() switch { "上" => "1", "下" => "2", var raw => raw }) != manifestSemester))
                throw Failure("SourceManifestMismatch", "Workbook period differs from the explicit manifest period.");
        }
        context?.SetSourceRowCount(workbook.Rows.Count);
        return workbook with { SourceManifestPath = input.SourceManifestPath };
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static void RejectSymlink(string path)
    {
        for (var current = path; current is not null; current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Symlink source paths are not supported.");
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);

    ErrorCollection<SourceWorkbook> IStage<SirdAssistancesForStudentImportRequest, ErrorCollection<SourceWorkbook>>.Execute(SirdAssistancesForStudentImportRequest input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => 1, static output => output.Rows.Count, _ => { });
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
    private static readonly string[] Fields = ["學年度","學期","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private SourceWorkbook ReadNormalized(SirdAssistancesForStudentImportRequest input, out int sourceCount)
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
            id != (input.SourceProfile == "higher-a" ? "school-sird-assistances-higher-a-113-1" : "school-sird-assistances-technical-a-113-1"))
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
        var expectedSourceHeaders=input.SourceProfile=="higher-a"?Fields.Take(9).ToArray():new[]{"學年度","設立別","學校類別","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女"};
        var sourceWidth=expectedSourceHeaders.Length;
        var declaredHeaders=mapping.GetProperty("sourceHeaders").EnumerateArray().ToArray();
        if(sheetName!="工作表1" || declaredHeaders.Length!=1 || !Strings(declaredHeaders[0]).SequenceEqual(expectedSourceHeaders)) throw new InvalidDataException("Approved source profile headers required.");
        var policy = mapping.GetProperty("physicalProjection");
        if (policy.GetProperty("numericFormats").EnumerateObject().Any(x=>x.Value.GetProperty("policy").GetString()!="finite-raw-lexeme")) throw new InvalidDataException("Finite raw lexeme profile required.");
        int[] headerRows = [1];
        if (!policy.GetProperty("headerRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(headerRows) ||
            !root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(headerRows) || root.GetProperty("sourceDataStartRow").GetInt32()!=2)
            throw new InvalidDataException("Header inventory differs.");
        var headerLedger = root.GetProperty("sourceHeaderLedger").EnumerateArray().ToArray();
        if (headerLedger.Length!=1 || !Strings(root.GetProperty("sourceHeaderMergedRanges")).Order().SequenceEqual(Strings(policy.GetProperty("headerMergedRanges")).Order())) throw new InvalidDataException("Header ledger differs.");
        for (var i=0;i<1;i++)
        {
            var entry=headerLedger[i];
            if(entry.GetProperty("sourceRow").GetInt32()!=i+1 || Strings(entry.GetProperty("sourceValues")).Length!=sourceWidth) throw new InvalidDataException("Header row differs.");
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var cell in entry.GetProperty("sourceCells").EnumerateArray())
            {
                var column=cell.GetProperty("column").GetInt32();var coordinate=cell.GetProperty("coordinate").GetString()!;
                if(column<1 || column>sourceWidth || coordinate!=$"{ExcelColumnName(column-1)}{i+1}" || !seen.Add(coordinate) || cell.GetProperty("rawValue").ValueKind!=JsonValueKind.String) throw new InvalidDataException("Original header cell differs.");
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
        var constants=policy.GetProperty("constantColumns").EnumerateArray().ToArray();
        var constantHeaders=constants.Select(c=>c.GetProperty("targetHeader").GetString()!).ToArray();
        var absent=Strings(policy.GetProperty("absentColumns"));
        var expectedAbsent=input.SourceProfile=="higher-a"?Fields.Skip(9).ToArray():Fields.Skip(7).ToArray();
        if(!absent.SequenceEqual(expectedAbsent) || constants.Length!=(input.SourceProfile=="higher-a"?0:1) ||
            constants.Any(c=>c.EnumerateObject().Count()!=3 || c.GetProperty("targetHeader").GetString()!="學期" || c.GetProperty("value").GetString()!="1" || c.GetProperty("reason").GetString()!="profile-metadata") ||
            mapped.Values.Concat(constantHeaders).Concat(absent).Distinct().Count()!=Fields.Length || mapped.Count+constants.Length+absent.Length!=Fields.Length)
            throw new InvalidDataException("Approved constant/absent semantic partition differs.");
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
        if (physicalRows.Length != inventory.Length + 1 || !physicalRows.Take(1).SequenceEqual(headerRows) || lastRow != physicalRows[^1] ||
            !physicalRows.SequenceEqual(physicalRows.Distinct().Order())) throw new InvalidDataException("Original worksheet extent differs.");
        var rows = new List<WorksheetRow>();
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
                    Fields.Where(h => !presence.Contains(h) && !constantHeaders.Contains(h)).Any(h => flat[nextOutput-1][indices[h]+2] != "")) throw new InvalidDataException("Presence differs.");
            }
            var derived=entry.GetProperty("derivedColumns").EnumerateArray().ToArray();
            var missing=entry.GetProperty("missingColumns").EnumerateArray().ToArray();
            if(derived.Length!=(isExcluded?0:constants.Length) || missing.Length!=absent.Length || presence.Any(h=>constantHeaders.Contains(h)||absent.Contains(h))) throw new InvalidDataException("Derived/absent inventory differs.");
            for(var i=0;i<derived.Length;i++)
            {
                var c=derived[i];var expectedConstant=constants[i];var h=expectedConstant.GetProperty("targetHeader").GetString()!;
                if(c.EnumerateObject().Count()!=4 || c.GetProperty("outputRow").GetInt32()!=nextOutput || c.GetProperty("targetHeader").GetString()!=h ||
                    c.GetProperty("reason").GetString()!="profile-metadata" || c.GetProperty("value").GetString()!=expectedConstant.GetProperty("value").GetString() || flat[nextOutput-1][indices[h]+2]!=c.GetProperty("value").GetString()) throw new InvalidDataException("Derived constant differs.");
            }
            for(var i=0;i<missing.Length;i++)
                if(missing[i].EnumerateObject().Count()!=2 || missing[i].GetProperty("targetHeader").GetString()!=absent[i] || missing[i].GetProperty("reason").GetString()!="source-column-absent") throw new InvalidDataException("Missing source column reason differs.");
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
        if (nextOutput != flat.Count+1 || excluded.Keys.Any(n => n <= 1 || !physicalRows.Contains(n))) throw new InvalidDataException("Unaccounted flat/excluded rows.");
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
public sealed class SirdAssistancesForStudentValidateStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, SirdAssistancesForStudentValidatedSource>
{
    private static readonly string[] RequiredHeaders =
    ["學年度", "學期", "學校代碼", "助學措施類別", "補助人數(次)男", "補助人數(次)女",
     "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"];

    public SirdAssistancesForStudentValidatedSource Execute(SourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
        if (input.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
        var headers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < input.Headers.Count; i++)
        {
            var header = input.Headers[i].Trim();
            if (!headers.TryAdd(header, i)) issues.Add(new("DuplicateHeader", $"Duplicate header {header}.", null, header));
        }
        foreach (var header in RequiredHeaders)
            if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing header {header}.", null, header));
        if (issues.Count > 0) throw new AccountingImportException(issues);
        foreach (var row in input.Rows)
        {
            if (RequiredHeaders.Any(h => headers[h] >= row.Cells.Count))
                issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
        return new(input, headers);
    }
    ErrorCollection<SirdAssistancesForStudentValidatedSource> IStage<SourceWorkbook, ErrorCollection<SirdAssistancesForStudentValidatedSource>>.Execute(SourceWorkbook input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.Source.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdAssistancesForStudentApplyBusinessRulesStage(IUniversityKeyResolver university, ISirdAssistancesForStudentReportMasterQueryService report, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdAssistancesForStudentValidatedSource, IReadOnlyList<SirdAssistancesForStudentRuledRow>>
{
    public IReadOnlyList<SirdAssistancesForStudentRuledRow> Execute(SirdAssistancesForStudentValidatedSource input)
    {
        ValidatePeriods(input);
        if(context?.Request.SourceProfile is "higher-a" or "technical-a" && input.Source.Rows.Any(r=>r.Cells[input.Headers["學年度"]].Trim()!="113" || (r.Cells[input.Headers["學期"]].Trim() switch {"上"=>"1",var raw=>raw})!="1"))
            throw new AccountingImportException([new("InvalidPeriod", "The approved A profile is 113/1.", null, "Year")]);
        var rows = new List<SirdAssistancesForStudentRuledRow>();
        foreach (var row in input.Source.Rows)
        {
            string Cell(string name) => row.Cells[input.Headers[name]].Trim();
            var year = Cell("學年度");
            var semester = Cell("學期") switch { "上" => "1", "下" => "2", var raw => raw };
            var kind = Cell("助學措施類別") switch
            {
                "大專校院弱勢學生助學金" => "A",
                "工讀助學金" => "E",
                "生活助學金" => "B",
                "研究生獎助學金" => "F",
                "緊急紓困助學金" => "C",
                "住宿優惠" or "校內住宿優惠" => "D",
                var raw => raw,
            };
            var profile = context?.Request.SourceProfile;
            if (profile is "higher-a" or "technical-a" && kind != "A")
                throw new AccountingImportException([new("SourceKindMismatch", "Official profiles contain only A.", row.RowNumber, "助學措施類別")]);
            if (profile is "higher-non-a" or "technical-non-a" && kind == "A") continue;
            string? key;
            try { key = report.GetKey(year, semester)?.Key; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReportMasterLookupUnavailable", ex.Message, row.RowNumber, "Year")]); }
            if (string.IsNullOrWhiteSpace(key))
                throw new AccountingImportException([new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", row.RowNumber, "Year")]);
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey))
                throw new AccountingImportException([new("UniversityKeyNotFound", "Cannot resolve university key.", row.RowNumber, "UniversityId")]);
            rows.Add(new(row.RowNumber, key.Trim(), context?.Request.DataSource ?? "TVEDB", universityKey.Trim(), kind,
                new(ParseLegacyInt(Cell("補助人數(次)男")), ParseLegacyInt(Cell("教育部補助經費(A)男")), ParseLegacyInt(Cell("學校自籌經費(B)男"))),
                new(ParseLegacyInt(Cell("補助人數(次)女")), ParseLegacyInt(Cell("教育部補助經費(A)女")), ParseLegacyInt(Cell("學校自籌經費(B)女")))));
        }
        if (context?.Request.SourceProfile is not null)
        {
            try
            {
                return rows.GroupBy(r => (r.DataSource, r.ReportMasterKey, r.UniversityKey, r.MeasuresKind))
                    .Select(g => g.First() with
                    {
                        Male = new(checked(g.Sum(r => r.Male.Count)), g.Sum(r => r.Male.MoeDollar), g.Sum(r => r.Male.SchoolDollar)),
                        Female = new(checked(g.Sum(r => r.Female.Count)), g.Sum(r => r.Female.MoeDollar), g.Sum(r => r.Female.SchoolDollar))
                    }).ToArray();
            }
            catch (OverflowException) { throw new AccountingImportException([new("AggregateOverflow", "Aggregated count or money exceeds its supported domain.", null, null)]); }
        }
        return rows;
    }
    private static void ValidatePeriods(SirdAssistancesForStudentValidatedSource input)
    {
        var issues = new List<ValidationIssue>();
        string? firstPeriod = null;
        foreach (var row in input.Source.Rows)
        {
            var year = row.Cells[input.Headers["學年度"]].Trim();
            var semester = row.Cells[input.Headers["學期"]].Trim() switch { "上" => "1", "下" => "2", var raw => raw };
            if (!int.TryParse(year, out var parsedYear) || parsedYear <= 0 || semester is not ("1" or "2"))
                issues.Add(new("InvalidPeriod", "A valid year and semester are required.", row.RowNumber, "Year"));
            var period = $"{year}/{semester}";
            firstPeriod ??= period;
            if (period != firstPeriod) issues.Add(new("MixedPeriod", "All rows must use the same report period.", row.RowNumber, "Year"));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
    }
    private static int ParseLegacyInt(string value)
        => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0;
    ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRuledRow>> IStage<SirdAssistancesForStudentValidatedSource, ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRuledRow>>>.Execute(SirdAssistancesForStudentValidatedSource input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Source.Rows.Count, static output => output.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class SirdAssistancesForStudentShapeTargetStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IShapeTargetStage<IReadOnlyList<SirdAssistancesForStudentRuledRow>, IReadOnlyList<SirdAssistancesForStudentRow>>
{
    public IReadOnlyList<SirdAssistancesForStudentRow> Execute(IReadOnlyList<SirdAssistancesForStudentRuledRow> input)
    {
        var rows = new List<SirdAssistancesForStudentRow>();
        foreach (var row in input) rows.Add(Shape(row, "Male", row.Male));
        foreach (var row in input) rows.Add(Shape(row, "Female", row.Female));
        return rows;
    }
    private static SirdAssistancesForStudentRow Shape(SirdAssistancesForStudentRuledRow row, string gender, SirdAssistancesForStudentValues values)
        => new(row.SourceRowNumber, row.ReportMasterKey, row.DataSource, row.UniversityKey, row.MeasuresKind,
            gender, values.Count, values.MoeDollar, values.SchoolDollar);
    ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRow>> IStage<IReadOnlyList<SirdAssistancesForStudentRuledRow>, ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRow>>>.Execute(IReadOnlyList<SirdAssistancesForStudentRuledRow> input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class SirdAssistancesForStudentPrepareWriteStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IPrepareWriteStage<IReadOnlyList<SirdAssistancesForStudentRow>, SirdAssistancesForStudentWritePlan>
{
    public SirdAssistancesForStudentWritePlan Execute(IReadOnlyList<SirdAssistancesForStudentRow> input)
        => new("SIRD_ASSISTANCES_FOR_STUDENT", context?.Request.Target != ReportPersistenceTarget.Mssql,
            input.Select((row, index) => new SirdAssistancesForStudentWriteRow(index, $"AS{index + 1:0000000000}", 1,
                row.ReportMasterKey, row.DataSource, row.UniversityKey, row.MeasuresKind, row.Gender,
                row.Count, row.MoeDollar, row.SchoolDollar, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<SirdAssistancesForStudentWritePlan> IStage<IReadOnlyList<SirdAssistancesForStudentRow>, ErrorCollection<SirdAssistancesForStudentWritePlan>>.Execute(IReadOnlyList<SirdAssistancesForStudentRow> input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdAssistancesForStudentCommitStage(ISirdAssistancesForStudentPersistence persistence, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : ICommitStage<SirdAssistancesForStudentWritePlan, SirdAssistancesForStudentCommitResult>
{
    public SirdAssistancesForStudentCommitResult Execute(SirdAssistancesForStudentWritePlan input)
        => new(input, persistence.Commit(input, RequiredContext().Request));
    ErrorCollection<SirdAssistancesForStudentCommitResult> IStage<SirdAssistancesForStudentWritePlan, ErrorCollection<SirdAssistancesForStudentCommitResult>>.Execute(SirdAssistancesForStudentWritePlan input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class SirdAssistancesForStudentProjectResultStage(SirdAssistancesForStudentSeedPipelineContext context)
    : IProjectResultStage<SirdAssistancesForStudentCommitResult, SirdAssistancesForStudentImportOutcome>
{
    public SirdAssistancesForStudentImportOutcome Execute(SirdAssistancesForStudentCommitResult input) => Project(input);
    private SirdAssistancesForStudentImportOutcome Project(SirdAssistancesForStudentCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    SirdAssistancesForStudentImportOutcome IStage<SirdAssistancesForStudentCommitResult, SirdAssistancesForStudentImportOutcome>.Execute(SirdAssistancesForStudentCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
