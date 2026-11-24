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
public sealed class ForeignLanguageTeacherAndStudentReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, ForeignLanguageTeacherAndStudentSource>
{
    public ForeignLanguageTeacherAndStudentSource Execute(ImportRequest input)
    {
        ForeignLanguageTeacherAndStudentSource result;
        try { result=ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException && !(ex is AccountingImportException dsEx && dsEx.Issues.Any(i => i.Code.StartsWith("DataSource", StringComparison.Ordinal)))) { throw Fail("InvalidNormalizedInput", "校15須共用Python固定17文字欄及完整原件/config追溯。"); }
        return result;
    }
    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","新制學系代碼","學系名稱","學制代碼","學制名稱","授課語言","本國學生男","本國學生女","境外學生男","境外學生女","專任師資","兼任師資"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private ForeignLanguageTeacherAndStudentSource ReadNormalized(ImportRequest input)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
        var root = manifest.RootElement;
        if (root.TryGetProperty("validationReportPath", out _))
        {
            var verified = PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
                Fields, FlatHeaders, ["school-foreign-language-teacher-and-student-hedb-113","school-foreign-language-teacher-and-student-tvedb-113"], true);
            context.SetSourceRowCount(verified.SourceRowCount);
            var dataSource = root.GetProperty("configId").GetString()!.Contains("-tvedb-", StringComparison.Ordinal) ? "TVEDB" : "HEDB";
            return new(verified.OriginalPath, dataSource, verified.Headers, verified.Rows.Select(r => new ForeignLanguageTeacherAndStudentSourceRow(r.RowNumber, r.Cells.Select(c => new ForeignLanguageTeacherAndStudentCell(c.Column, c.Value)).ToArray())).ToArray());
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
            id is not ("school-foreign-language-teacher-and-student-hedb-113" or "school-foreign-language-teacher-and-student-tvedb-113"))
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
        var technical=id=="school-foreign-language-teacher-and-student-tvedb-113";
        string[] expectedSourceHeaders=technical?Fields.Take(5).Concat([Fields[6]]).Concat(Fields.Skip(7).Take(5)).ToArray():Fields.Take(6).Concat(["學制班別名稱"]).Concat(Fields.Skip(7)).ToArray();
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
        if(technical?formats.Length!=0:formats.Length!=1 || formats[0].Name!="0" || formats[0].Value.GetString()!="finite-int32-integer") throw new InvalidDataException("Approved numeric profile differs.");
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
        var rows = new List<ForeignLanguageTeacherAndStudentSourceRow>();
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
            var business = new List<ForeignLanguageTeacherAndStudentCell>();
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

    ErrorCollection<ForeignLanguageTeacherAndStudentSource> IStage<ImportRequest, ErrorCollection<ForeignLanguageTeacherAndStudentSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class ForeignLanguageTeacherAndStudentValidateStage(AccountingSeedPipelineContext context) : IValidateStage<ForeignLanguageTeacherAndStudentSource, ForeignLanguageTeacherAndStudentValidated>
{
    public ForeignLanguageTeacherAndStudentValidated Execute(ForeignLanguageTeacherAndStudentSource input)
    {
        string[] required = ["學年度", "學校代碼", "學校名稱", "新制學系代碼", "學系名稱", "授課語言", "本國學生男", "本國學生女", "境外學生男", "境外學生女"];
        string[] optional = ["學制代碼", "學制名稱", "學制班別名稱", "專任師資", "兼任師資", "支援專任師資", "學期"];
        var headers = input.Headers.Values.ToArray();
        var full = headers.Contains("專任師資"); var part = headers.Contains("兼任師資");
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)) || headers.Any(h => !required.Contains(h) && !optional.Contains(h)) || !headers.Contains("學制代碼") && !headers.Contains("學制名稱") || full != part || !full && input.DataSource != "TVEDB")
            throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("InvalidHeaders", "完整來源 profile 必須有學制欄、四學生 counts，師資兩欄僅技專允許同時缺少並保留 model default0。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                if (!present.Add(header)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("IncompleteSourceProfile", "實體欄重複。", row.RowNumber);
            }
            if (headers.Any(h => !present.Contains(h))) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("IncompleteSourceProfile", "不得以 model default 取代缺少的實體儲存格。", row.RowNumber);
        }
        return new(input);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentValidated> IStage<ForeignLanguageTeacherAndStudentSource, ErrorCollection<ForeignLanguageTeacherAndStudentValidated>>.Execute(ForeignLanguageTeacherAndStudentSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class ForeignLanguageTeacherAndStudentApplyBusinessRulesStage(IForeignLanguageTeacherAndStudentQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<ForeignLanguageTeacherAndStudentValidated, ForeignLanguageTeacherAndStudentRuled>
{
    public ForeignLanguageTeacherAndStudentRuled Execute(ForeignLanguageTeacherAndStudentValidated input)
    {
        var source = input.Source; var rows = new List<ForeignLanguageTeacherAndStudentBusinessRow>();
        foreach (var row in source.Rows)
        {
            var year = ""; var university = ""; var department = ""; var isced = ""; var system = ""; var language = "";
            var counts = new int[6];
            foreach (var cell in row.Cells)
            {
                var header = source.Headers[cell.Column]; var value = cell.Value.Trim();
                switch (header)
                {
                    case "學年度": year = value; break;
                    case "學校代碼": university = query.GetUniversityKey(value.PadLeft(4, '0')); break;
                    case "新制學系代碼": isced = value; break;
                    case "學系名稱": department = value; break;
                    case "學制代碼": system = query.GetSystemKeyByCode(value); break;
                    case "學制名稱": system = query.GetSystemKeyByName(value); break;
                    case "授課語言": language = value; break;
                    case "學期": _ = value switch { "上" => "1", "下" => "2", _ => value }; break;
                    default:
                        var index = header switch { "本國學生男" => 0, "本國學生女" => 1, "境外學生男" => 2, "境外學生女" => 3, "專任師資" => 4, "兼任師資" => 5, _ => -1 };
                        if (index >= 0)
                        {
                            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var count)) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("InvalidCount", "人數必須符合 signed Int32，不能以0替代解析失敗。", row.RowNumber, header);
                            counts[index] = count;
                        }
                        break;
                }
            }
            rows.Add(new(row.RowNumber, year, source.DataSource, "", university, department, isced, system, language, counts[0], counts[1], counts[2], counts[3], counts[4], counts[5]));
        }
        // Raw string distinct order is significant; input Semester never affects this legacy master lookup.
        foreach (var year in rows.Select(r => r.Year).Distinct(StringComparer.Ordinal).ToArray())
        {
            var master = query.GetReportMasterKey(year, "1");
            for (var i = 0; i < rows.Count; i++) if (rows[i].Year == year) rows[i] = rows[i] with { ReportMasterKey = master };
        }
        return new(source.OriginalPath, rows, []);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentRuled> IStage<ForeignLanguageTeacherAndStudentValidated, ErrorCollection<ForeignLanguageTeacherAndStudentRuled>>.Execute(ForeignLanguageTeacherAndStudentValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class ForeignLanguageTeacherAndStudentShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<ForeignLanguageTeacherAndStudentRuled, ForeignLanguageTeacherAndStudentShaped>
{
    public ForeignLanguageTeacherAndStudentShaped Execute(ForeignLanguageTeacherAndStudentRuled input)
    {
        var rows = new List<ForeignLanguageTeacherAndStudentTargetRow>(); var diagnostics = input.Diagnostics.ToList();
        var encoding = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!;
        foreach (var row in input.Rows)
        {
            foreach (var (field, value) in new[] { ("RPT_MST_KEY", row.ReportMasterKey), ("UNIVERSITY_KEY", row.UniversityKey), ("TEACHING_UNIT_CHINESE_NAME", row.TeachingUnitChineseName), ("ISCED_ID", row.IscedId), ("EDU_SYSTEM_ID", row.EduSystemId), ("TEACHING_LANGUAGE", row.TeachingLanguage) })
            {
                var projected = encoding.GetString(encoding.GetBytes(value));
                var approved = field == "TEACHING_UNIT_CHINESE_NAME" ? value.Replace('\uF9E4', '\u7406').Replace('\uF969', '\u6578') : value;
                if (projected != approved) throw ForeignLanguageTeacherAndStudentReadSourceStage.Fail("UnrepresentableVarchar", "CP950不可逆字元不在已核准的兩個系名相容漢字範圍。", row.SourceRowNumber, field);
                if (projected != value) diagnostics.Add(new("LegacyVarcharBestFitProjection", row.SourceRowNumber, field));
            }
            rows.Add(new(row.DataSource, row.ReportMasterKey, row.UniversityKey, row.TeachingUnitChineseName, row.IscedId, row.EduSystemId, row.TeachingLanguage, row.DomesticStudentMaleCount, row.DomesticStudentFemaleCount, row.ForeignStudentMaleCount, row.ForeignStudentFemaleCount, row.FullTimeTeacher, row.PartTimeTeacher));
        }
        return new(input.OriginalPath, rows, diagnostics);
    }

    ErrorCollection<ForeignLanguageTeacherAndStudentShaped> IStage<ForeignLanguageTeacherAndStudentRuled, ErrorCollection<ForeignLanguageTeacherAndStudentShaped>>.Execute(ForeignLanguageTeacherAndStudentRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class ForeignLanguageTeacherAndStudentPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<ForeignLanguageTeacherAndStudentShaped, ForeignLanguageTeacherAndStudentWritePlan>
{
    public ForeignLanguageTeacherAndStudentWritePlan Execute(ForeignLanguageTeacherAndStudentShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new ForeignLanguageTeacherAndStudentPlanRow(i, r.DataSource, r.ReportMasterKey, r.UniversityKey, r.TeachingUnitChineseName, r.IscedId, r.EduSystemId, r.TeachingLanguage, r.DomesticStudentMaleCount, r.DomesticStudentFemaleCount, r.ForeignStudentMaleCount, r.ForeignStudentFemaleCount, r.FullTimeTeacher, r.PartTimeTeacher, "Y", "N", "Robot", 1)).ToArray(), input.Diagnostics);
    ErrorCollection<ForeignLanguageTeacherAndStudentWritePlan> IStage<ForeignLanguageTeacherAndStudentShaped, ErrorCollection<ForeignLanguageTeacherAndStudentWritePlan>>.Execute(ForeignLanguageTeacherAndStudentShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class ForeignLanguageTeacherAndStudentCommitStage(IForeignLanguageTeacherAndStudentPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<ForeignLanguageTeacherAndStudentWritePlan, ForeignLanguageTeacherAndStudentCommitResult>
{
    public ForeignLanguageTeacherAndStudentCommitResult Execute(ForeignLanguageTeacherAndStudentWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics);
    ErrorCollection<ForeignLanguageTeacherAndStudentCommitResult> IStage<ForeignLanguageTeacherAndStudentWritePlan, ErrorCollection<ForeignLanguageTeacherAndStudentCommitResult>>.Execute(ForeignLanguageTeacherAndStudentWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class ForeignLanguageTeacherAndStudentProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<ForeignLanguageTeacherAndStudentCommitResult, ForeignLanguageTeacherAndStudentOutcome>
{
    public ForeignLanguageTeacherAndStudentOutcome Execute(ForeignLanguageTeacherAndStudentCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, input.Diagnostics); }
}
