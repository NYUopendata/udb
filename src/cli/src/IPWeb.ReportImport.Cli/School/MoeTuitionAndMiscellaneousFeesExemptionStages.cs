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
public sealed class MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(AccountingSeedPipelineContext context, MoeTuitionAndMiscellaneousFeesExemptionSourceProfile profile) : IReadSourceStage<ImportRequest, MoeTuitionAndMiscellaneousFeesExemptionSource>
{
    public const string SchoolDbConfigId = "school-tuition-fees-exemption-hedb-schooldb";
    public MoeTuitionAndMiscellaneousFeesExemptionSource Execute(ImportRequest input)
    {
        // 來源格式必須明確指定，且與 manifest 的設定 ID 一致（同一表冊有兩種格式不同的來源）。
        string? configId;
        try { using var m = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? "")); configId = m.RootElement.GetProperty("configId").GetString(); }
        catch (Exception ex) when (ex is not OutOfMemoryException) { throw Fail("InvalidNormalizedInput", "校12須提供可讀的標準化 manifest。"); }
        var expected = profile.Value switch
        {
            MoeTuitionAndMiscellaneousFeesExemptionSourceProfile.Ministry => configId is "school-tuition-fees-exemption-hedb-113" or "school-tuition-fees-exemption-tvedb-113",
            MoeTuitionAndMiscellaneousFeesExemptionSourceProfile.SchoolDb => configId == SchoolDbConfigId,
            _ => throw Fail("SourceProfileRequired", "--source-profile 必須是 ministry 或 schooldb。"),
        };
        if (!expected) throw Fail("SourceProfileMismatch", $"--source-profile {profile.Value} 與標準化設定 {configId} 不符。");
        if (profile.Value == MoeTuitionAndMiscellaneousFeesExemptionSourceProfile.SchoolDb)
        {
            try { return ReadSchoolDb(input); }
            catch (Exception ex) when (ex is not OutOfMemoryException and not AccountingImportException) { throw Fail("InvalidNormalizedInput", "校12 校庫格式須為共用 Python 實體投影並保留完整原件/config 追溯。"); }
        }
        try { return ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException && !(ex is AccountingImportException dsEx && dsEx.Issues.Any(i => i.Code.StartsWith("DataSource", StringComparison.Ordinal)))) { throw Fail("InvalidNormalizedInput", "校12須共用Python固定12文字欄、必填manifest與完整原件/config追溯。"); }
    }

    /// <summary>校庫「校9(上下)」實體投影欄位：識別欄＋性別＋10 個人次欄（金額與軍公教、現役軍人子女、總計不投影）。</summary>
    public static readonly string[] SchoolDbFields = ["學年度","學期","學校代碼","名稱","性別",
        "身心障礙學生重度人次","身心障礙學生中度人次","身心障礙學生輕度人次","身心障礙人士子女重度人次","身心障礙人士子女中度人次","身心障礙人士子女輕度人次",
        "低收入戶學生人次","中低收入戶學生人次","原住民籍學生人次","特殊境遇家庭之子女人次"];
    private static readonly string[] SchoolDbFlatHeaders = ["原始列號", "原始列序", .. SchoolDbFields, "存在欄位順序"];

    private MoeTuitionAndMiscellaneousFeesExemptionSource ReadSchoolDb(ImportRequest input)
    {
        var verified = IPWeb.ReportImport.Cli.Infrastructure.Normalization.PhysicalWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, input.SheetName,
            SchoolDbFields, SchoolDbFlatHeaders, [SchoolDbConfigId], true);
        context.SetSourceRowCount(verified.SourceRowCount);
        var rows = AggregateSchoolDb(verified.Rows.Select(r => (r.RowNumber, (IReadOnlyList<string>)r.StandardValues)).ToArray());
        return new(verified.OriginalPath, "HEDB", Fields.Select((h, i) => (h, i)).ToDictionary(x => x.i, x => x.h), rows);
    }

    /// <summary>
    /// 校庫格式彙總（D13；以去年原件驗證與教育部 113 年資料 720/720 相同）：依（學年度、學期、學校代碼）分組，每組 1～2 列且性別不重複；
    /// 男女相加；身心障礙＝身心障礙學生與身心障礙人士子女各三級人次合計；只取人次；空白、負數或非整數拒絕，不補 0。
    /// </summary>
    public static IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionSourceRow> AggregateSchoolDb(IReadOnlyList<(int RowNumber, IReadOnlyList<string> Values)> rows)
    {
        int Col(string h) => Array.IndexOf(SchoolDbFields, h);
        int Count(int row, IReadOnlyList<string> v, string h)
        {
            var text = (v[Col(h)] ?? "").Trim();
            return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n
                : throw Fail("InvalidInteger", "減免人次必須是非負整數，空白不補 0。", row, h);
        }
        var result = new List<MoeTuitionAndMiscellaneousFeesExemptionSourceRow>();
        foreach (var g in rows.GroupBy(r => (Year: r.Values[0].Trim(), Semester: r.Values[1].Trim(), Code: r.Values[2].Trim())))
        {
            var group = g.ToArray();
            var genders = group.Select(r => r.Values[Col("性別")].Trim()).ToArray();
            if (group.Length > 2 || genders.Distinct(StringComparer.Ordinal).Count() != genders.Length || genders.Any(x => x is not ("男" or "女")))
                throw Fail("DuplicateGenderRow", $"學校 {g.Key.Code} 第 {g.Key.Semester} 學期性別列必須為 1～2 列且不重複（男／女）。", group[0].RowNumber, "性別");
            int Sum(params string[] headers) => group.Sum(r => headers.Sum(h => Count(r.RowNumber, r.Values, h)));
            var values = new[]
            {
                g.Key.Year, g.Key.Semester, g.Key.Code, group[0].Values[Col("名稱")].Trim(),
                Sum("低收入戶學生人次").ToString(CultureInfo.InvariantCulture),
                Sum("中低收入戶學生人次").ToString(CultureInfo.InvariantCulture),
                Sum("身心障礙學生重度人次","身心障礙學生中度人次","身心障礙學生輕度人次","身心障礙人士子女重度人次","身心障礙人士子女中度人次","身心障礙人士子女輕度人次").ToString(CultureInfo.InvariantCulture),
                Sum("特殊境遇家庭之子女人次").ToString(CultureInfo.InvariantCulture),
                Sum("原住民籍學生人次").ToString(CultureInfo.InvariantCulture),
            };
            result.Add(new(group[0].RowNumber, values.Select((v, i) => new MoeTuitionAndMiscellaneousFeesExemptionCell(i, v)).ToArray()));
        }
        return result;
    }
    private static readonly string[] Fields = ["學年度","學期","學校代碼","名稱","低收入戶學生人數","中低收入戶學生人數","身心障礙學生及身心障礙人士子女人數","特殊境遇家庭之子女人數","原住民學生人數"];
    private static readonly string[] FlatHeaders = ["原始列號", "原始列序", .. Fields, "存在欄位順序"];
    private static string[] Strings(JsonElement a) => a.EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("Text required.")).ToArray();
    private MoeTuitionAndMiscellaneousFeesExemptionSource ReadNormalized(ImportRequest input)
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
            id is not ("school-tuition-fees-exemption-hedb-113" or "school-tuition-fees-exemption-tvedb-113"))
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
        string[] expectedSourceHeaders=id=="school-tuition-fees-exemption-hedb-113"?Fields:["學年度","學期","設立別","類別","學校代碼","名稱",..Fields.Skip(4)];
        var expectedSheet=id=="school-tuition-fees-exemption-hedb-113"?"工作表2":"工作表1";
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
        if (policy.GetProperty("numericFormats").EnumerateObject().Count() != 1 || policy.GetProperty("numericFormats").GetProperty("0").GetString() != "finite-int32-integer")
            throw new InvalidDataException("General Int32 numeric policy required.");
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
        var rows = new List<MoeTuitionAndMiscellaneousFeesExemptionSourceRow>();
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
            var business = new List<MoeTuitionAndMiscellaneousFeesExemptionCell>();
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
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT"), ("會計處", "ACCOUNTING") })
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

    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionSource> IStage<ImportRequest, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, _ => { });
}

[Stage("Validate")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeTuitionAndMiscellaneousFeesExemptionSource, MoeTuitionAndMiscellaneousFeesExemptionValidated>
{
    public MoeTuitionAndMiscellaneousFeesExemptionValidated Execute(MoeTuitionAndMiscellaneousFeesExemptionSource input)
    {
        var required = new[]
        {
            "學年度",
            "學期",
            "學校代碼"
        }.Concat(MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage.ItemMappings.Keys).ToArray();
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("InvalidHeaders", "校12完整5類來源表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (!input.Headers.TryGetValue(cell.Column, out var header))
                    throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }

            if (required.Any(h => !present.Contains(h)))
                throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("IncompleteItemProfile", "每列必須含年度、學校碼及5類實體儲存格，不補零。", row.RowNumber);
        }

        return new(input);
    }


    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionValidated> IStage<MoeTuitionAndMiscellaneousFeesExemptionSource, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionValidated>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage(IMoeTuitionAndMiscellaneousFeesExemptionQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MoeTuitionAndMiscellaneousFeesExemptionValidated, MoeTuitionAndMiscellaneousFeesExemptionRuled>
{
    internal static readonly IReadOnlyDictionary<string, string> ItemMappings = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["低收入戶學生人數"] = "Low-Income",
        ["中低收入戶學生人數"] = "Middle-low-Income",
        ["身心障礙學生及身心障礙人士子女人數"] = "Disability",
        ["特殊境遇家庭之子女人數"] = "SpecialSituation",
        ["原住民學生人數"] = "Native"
    };
    public MoeTuitionAndMiscellaneousFeesExemptionRuled Execute(MoeTuitionAndMiscellaneousFeesExemptionValidated input)
    {
        var source = input.Source;
        // Parse every count before opening any reference connection.
        var parsed = new List<(MoeTuitionAndMiscellaneousFeesExemptionSourceRow Row, string Year, string Semester, string Id, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionItem> Items)>();
        foreach (var row in source.Rows)
        {
            string year = "", semester = "", id = ""; var items = new List<MoeTuitionAndMiscellaneousFeesExemptionItem>();
            foreach (var cell in row.Cells)
            {
                var header = source.Headers[cell.Column]; var value = cell.Value.Trim();
                if (header == "學年度") year = value;
                if (header == "學期") semester = value;
                if (header == "學校代碼") id = value;
                if (ItemMappings.TryGetValue(header, out var kind))
                {
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.GetCultureInfo("zh-TW"), out var count))
                        throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("InvalidInteger", "減免人數必須是 signed Int32 整數。", row.RowNumber, header);
                    items.Add(new(kind, count));
                }
            }
            parsed.Add((row, year, semester, id, items));
        }
        var masters = new Dictionary<(string Year, string Semester), string>();
        var result = new List<MoeTuitionAndMiscellaneousFeesExemptionBusinessRow>();
        foreach (var row in parsed)
        {
            try
            {
                var pair = (row.Year, row.Semester);
                if (!masters.TryGetValue(pair, out var master)) masters[pair] = master = query.GetReportMasterKey(row.Year, row.Semester);
                var university = query.GetUniversityKey(row.Id);
                result.Add(new(row.Row.RowNumber, row.Year, row.Semester, master, source.DataSource, university, row.Items));
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("ReferenceLookupUnavailable", "校12參照查詢失敗。", row.Row.RowNumber); }
        }
        return new(source.OriginalPath, result);
    }

    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionRuled> IStage<MoeTuitionAndMiscellaneousFeesExemptionValidated, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionRuled>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MoeTuitionAndMiscellaneousFeesExemptionRuled, MoeTuitionAndMiscellaneousFeesExemptionShaped>
{
    public MoeTuitionAndMiscellaneousFeesExemptionShaped Execute(MoeTuitionAndMiscellaneousFeesExemptionRuled input) => new(input.OriginalPath, input.Rows.SelectMany(r => r.Items.Select(i => new MoeTuitionAndMiscellaneousFeesExemptionTargetRow(r.ReportMasterKey, r.DataSource, r.UniversityKey, i.Kind, i.Count,
        int.TryParse(r.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var py) ? py : null, int.TryParse(r.Semester, NumberStyles.None, CultureInfo.InvariantCulture, out var ps) ? ps : null))).ToArray());
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionShaped> IStage<MoeTuitionAndMiscellaneousFeesExemptionRuled, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionShaped>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MoeTuitionAndMiscellaneousFeesExemptionShaped, MoeTuitionAndMiscellaneousFeesExemptionWritePlan>
{
    public MoeTuitionAndMiscellaneousFeesExemptionWritePlan Execute(MoeTuitionAndMiscellaneousFeesExemptionShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new MoeTuitionAndMiscellaneousFeesExemptionPlanRow(i, "", 1, r.ReportMasterKey, r.DataSource, r.UniversityKey, r.Kind, r.Count, "Y", "N", "Robot", 1)).ToArray(),
        input.Rows.Where(r => r.PeriodYear is not null && r.PeriodSemester is not null).GroupBy(r => r.ReportMasterKey, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => new MoeTuitionAndMiscellaneousFeesExemptionPeriod(g.First().PeriodYear!.Value, g.First().PeriodSemester!.Value), StringComparer.Ordinal));
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionWritePlan> IStage<MoeTuitionAndMiscellaneousFeesExemptionShaped, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionCommitStage(IMoeTuitionAndMiscellaneousFeesExemptionPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MoeTuitionAndMiscellaneousFeesExemptionWritePlan, MoeTuitionAndMiscellaneousFeesExemptionCommitResult>
{
    public MoeTuitionAndMiscellaneousFeesExemptionCommitResult Execute(MoeTuitionAndMiscellaneousFeesExemptionWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionCommitResult> IStage<MoeTuitionAndMiscellaneousFeesExemptionWritePlan, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionCommitResult>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MoeTuitionAndMiscellaneousFeesExemptionCommitResult, MoeTuitionAndMiscellaneousFeesExemptionOutcome>
{
    public MoeTuitionAndMiscellaneousFeesExemptionOutcome Execute(MoeTuitionAndMiscellaneousFeesExemptionCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence); }
}
