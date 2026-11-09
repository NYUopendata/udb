using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.ReportImport.Cli.Student;

/// <summary>共同標準長格式的來源證明、業務聚合及原列診斷。</summary>
internal static class MoePartTimeStudentAssistantComponents
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "助理類型", "人數", "來源列號", "來源欄號"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static MoePartTimeStudentAssistantSourceWorkbook Read(MoePartTimeStudentAssistantImportRequest request)
    {
        if (request.SourceProfile != "components-long-v1") throw Failure("UnsupportedSourceProfile", "需使用共同標準長格式 components-long-v1。");
        if (request.DataSource is not ("HEDB" or "TVEDB")) throw Failure("InvalidDataSource", "需明示資料來源。");
        if (string.IsNullOrWhiteSpace(request.SourceManifestPath)) throw Failure("SourceManifestRequired", "標準長格式需提供共用正規化 manifest。");
        if (!File.Exists(request.FilePath) || !File.Exists(request.SourceManifestPath)) throw Failure("SourceManifestInputNotFound", "正規化檔或 manifest 不存在。");
        using var document = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
        var m = document.RootElement;
        Require(m, "schema", "ipweb.student.normalized-sheet.v1");
        Require(m, "normalizationMode", "declared-column-unpivot-v1");
        Require(m, "canonicalSchema", "student-assistant-components-long-v1");
        Require(m, "targetTable", "MOE_PART_TIME_STUDENT_ASSISTANT");
        Require(m, "inputContractStatus", "passed");
        if (Text(m, "dataSource") != request.DataSource) throw Failure("SourceManifestDataSourceMismatch", "manifest 與明示資料來源不符。");
        if (!m.TryGetProperty("normalizationSuccess", out var success) || success.ValueKind != JsonValueKind.True) throw Failure("SourceManifestNormalizationNotPassed", "正規化驗證未通過。");
        RequireHeaders(m.GetProperty("headers"), Headers);
        RequireHeaders(m.GetProperty("inputContract").GetProperty("requiredNonEmptyFields"), ["學年度", "學校代碼", "助理類型", "來源列號", "來源欄號"]);
        RequireHeaders(m.GetProperty("appliedDataRowTransforms"), ["unpivotDeclaredColumns"]);
        var outputPath = Text(m, "outputPath"); var sourcePath = Text(m, "sourcePath");
        var sourceSheet = Text(m, "sourceSheet"); var outputSheet = Text(m, "outputSheet");
        if (Path.GetFullPath(outputPath) != Path.GetFullPath(request.FilePath)) throw Failure("SourceManifestOutputPathMismatch", "manifest 並非本次輸入檔。");
        if (request.SheetName is not null && request.SheetName != outputSheet) throw Failure("SourceManifestSheetMismatch", "manifest 與要求的工作表不符。");
        if (!File.Exists(sourcePath)) throw Failure("SourceManifestSourceNotFound", "原始資料不存在。");
        VerifyHash(m, "sourceSha256", sourcePath); VerifyHash(m, "outputSha256", outputPath);
        var start = Positive(m, "sourceDataStartRow"); var end = Positive(m, "sourceDataEndRow");
        var count = Positive(m, "dataRowCount"); var originalCount = Positive(m, "sourceRowCount");
        if (end - start + 1 != originalCount) throw Failure("SourceManifestRowRangeMismatch", "原始列範圍與列數不符。");
        var canonical = MoePartTimeStudentAssistantWorksheetReader.ReadPhysical(outputPath, outputSheet);
        if (canonical.Length != count + 1 || canonical[0].RowNumber != 1 || !canonical[0].Cells.SequenceEqual(Headers)) throw Failure("CanonicalComponentsShapeMismatch", "標準長格式表頭或列數不符。");
        var original = MoePartTimeStudentAssistantWorksheetReader.ReadPhysical(sourcePath, sourceSheet).ToDictionary(x => x.RowNumber);
        if (original.Values.Count(x => x.RowNumber >= start && x.Cells.Any(v => !string.IsNullOrWhiteSpace(v))) != originalCount) throw Failure("SourceManifestDataRowCountMismatch", "manifest 未涵蓋完整原始資料列。");
        var mapping = m.GetProperty("sourceRowMapping");
        if (Text(mapping, "kind") != "explicit") throw Failure("SourceManifestRowMappingMismatch", "長格式需要逐列來源映射。");
        var maps = mapping.GetProperty("rows").EnumerateArray().ToArray();
        if (maps.Length != count || maps.Select(x => Positive(x, "outputRow")).Distinct().Count() != count) throw Failure("SourceManifestRowMappingMismatch", "來源映射列數或識別重複。");
        var mapped = maps.ToDictionary(x => Positive(x, "outputRow"));
        var columns = m.GetProperty("unpivotSourceColumns").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        if (columns.Length == 0 || columns.Any(x => x <= 0) || columns.Distinct().Count() != columns.Length) throw Failure("SourceLedgerCoverageMismatch", "來源欄宣告無效。");
        var identities = m.GetProperty("unpivotIdentityColumns").EnumerateArray().ToArray();
        if (!identities.Select(x => Text(x, "outputHeader")).Order().SequenceEqual(Headers.Take(3).Order()) || identities.Select(x => Positive(x, "sourceColumn")).Distinct().Count() != identities.Length) throw Failure("SourceLedgerCoverageMismatch", "識別欄宣告必須完整且不重複。");
        var valueColumns = m.GetProperty("unpivotValueColumns").EnumerateArray().ToArray();
        if (!valueColumns.Select(x => Positive(x, "sourceColumn")).Order().SequenceEqual(columns.Order())) throw Failure("SourceLedgerCoverageMismatch", "分類欄宣告與來源欄不符。");
        var ledger = m.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        if (ledger.Length != originalCount || !ledger.Select(x => Positive(x, "sourceRow")).Order().SequenceEqual(Enumerable.Range(start, originalCount))) throw Failure("SourceLedgerCoverageMismatch", "原始列 ledger 缺漏或重複。");
        var rows = new SortedDictionary<int, MoePartTimeStudentAssistantWorksheetRow>();
        var originals = new List<MoePartTimeStudentAssistantSourceRowEvidence>();
        foreach (var entry in ledger)
        {
            var number = Positive(entry, "sourceRow");
            var raw = entry.GetProperty("sourceValues").EnumerateArray().Select(x => x.GetString()!).ToArray();
            if (!original.TryGetValue(number, out var originalRow) || !FullRow(originalRow.Cells, raw.Length).SequenceEqual(raw)) throw Failure("SourceCellMismatch", "ledger 原始值與原件不符。", number);
            originals.Add(new(number, raw));
            var outputs = entry.GetProperty("outputs").EnumerateArray().ToArray();
            if (!outputs.Select(x => Positive(x, "sourceColumn")).Order().SequenceEqual(columns.Order())) throw Failure("SourceLedgerCoverageMismatch", "來源欄展列缺漏、重複或遭變更。", number);
            foreach (var output in outputs)
            {
                var outputRow = Positive(output, "outputRow"); var column = Positive(output, "sourceColumn");
                if (outputRow < 2 || outputRow > count + 1 || rows.ContainsKey(outputRow) || column > raw.Length) throw Failure("SourceLedgerCoverageMismatch", "標準列識別或來源欄無效。", number);
                var values = output.GetProperty("outputValues").EnumerateArray().Select(x => x.GetString()!).ToArray();
                if (values.Length != Headers.Length || canonical[outputRow - 1].RowNumber != outputRow || !FullRow(canonical[outputRow - 1].Cells, Headers.Length).SequenceEqual(values) || values[4] != raw[column - 1]) throw Failure("SourceCellMismatch", "標準值與 ledger 或原件值不符。", number);
                if (values[5] != number.ToString(CultureInfo.InvariantCulture) || values[6] != column.ToString(CultureInfo.InvariantCulture)) throw Failure("SourceLedgerCoverageMismatch", "標準列來源座標不符。", number);
                if (!mapped.TryGetValue(outputRow, out var map) || !map.GetProperty("sourceRows").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual([number])) throw Failure("SourceManifestRowMappingMismatch", "標準列與來源映射不符。", number);
                // The mapping owns source layout semantics; these dynamic coordinates only prove literal values.
                foreach (var identity in identities)
                {
                    var index = Array.IndexOf(Headers, Text(identity, "outputHeader")); var sourceColumn = Positive(identity, "sourceColumn");
                    if (index < 0 || sourceColumn > raw.Length || values[index] != raw[sourceColumn - 1]) throw Failure("SourceCellMismatch", "識別欄與原件值不符。", number);
                }
                var labels = valueColumns.Single(x => Positive(x, "sourceColumn") == column).GetProperty("labels");
                if (labels.EnumerateObject().Count() != 1 || !labels.TryGetProperty("助理類型", out var typeLabel) || typeLabel.GetString() != values[3]) throw Failure("SourceCellMismatch", "標準類型與 mapping 標籤不符。", number);
                rows.Add(outputRow, new(number, values) { SourceColumnNumber = column, NormalizedRowNumber = outputRow, OriginalValues = raw });
            }
        }
        if (rows.Count != count) throw Failure("SourceLedgerCoverageMismatch", "標準列未完整覆蓋。");
        var headerNumbers = m.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        return new(outputPath, outputSheet, Headers, rows.Values.ToArray(), "canonical_components_long_v1")
        {
            SourceProfile = request.SourceProfile, DataSource = request.DataSource, OriginalPath = sourcePath, OriginalSheet = sourceSheet,
            OriginalHeaderRows = headerNumbers.Select(n => original.TryGetValue(n, out var row) ? row.Cells : (IReadOnlyList<string>)[]).ToArray(), OriginalRows = originals,
        };
    }

    public static MoePartTimeStudentAssistantBusinessRulesResult Apply(MoePartTimeStudentAssistantSourceWorkbook source, IUniversityKeyResolver resolver, MoePartTimeStudentAssistantSeedPipelineContext context)
    {
        var groups = new Dictionary<(int Year, string Code), Group>();
        var references = new Dictionary<string, string>();
        var issues = new List<MoePartTimeStudentAssistantValidationIssue>();
        foreach (var row in source.Rows)
        {
            var before = issues.Count; var values = row.Cells; var raw = values[4];
            var field = $"人數 (來源欄 {row.SourceColumnNumber})";
            if (!int.TryParse(raw.Replace(",", "", StringComparison.Ordinal).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
            {
                if (source.DataSource == "HEDB")
                {
                    number = 0;
                    context.Warnings.Add(new("InvalidCountZeroed", source.OriginalPath!, source.OriginalSheet!, row.RowNumber, field, raw, 0, source.OriginalHeaderRows.LastOrDefault() ?? [], row.OriginalValues));
                }
                else issues.Add(new("InvalidCount", "技專分項人數必須為有效整數。", row.RowNumber, field));
            }
            if (number < 0) issues.Add(new("InvalidCount", "分項人數不可為負數，且不可由其他分項抵消。", row.RowNumber, field));
            if (!int.TryParse(values[0].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year <= 0) issues.Add(new("InvalidYear", "學年度必須為正整數。", row.RowNumber, "學年度"));
            var codeText = values[1].Trim(); var type = values[3].Trim();
            if (string.IsNullOrWhiteSpace(codeText)) issues.Add(new("MissingUniversityId", "學校代碼不可空白。", row.RowNumber, "學校代碼"));
            if (type is not ("AWARD" or "LABOR")) issues.Add(new("InvalidAssistantType", "助理類型必須為 AWARD 或 LABOR。", row.RowNumber, "助理類型"));
            if (issues.Count != before) continue;
            try
            {
                var code = UniversityCode.FromText(codeText);
                if (!references.TryGetValue(code, out var key)) references[code] = key = resolver.Resolve(code, row.RowNumber);
                if (string.IsNullOrWhiteSpace(key)) throw Failure("UniversityLookupNotFound", $"無法查得學校代碼 {code}。", row.RowNumber, "學校代碼");
                if (!groups.TryGetValue((year, code), out var group)) groups.Add((year, code), group = new(year, code, key));
                try
                {
                    if (type == "AWARD") group.Award = checked(group.Award + number); else group.Labor = checked(group.Labor + number);
                    if (!group.Rows.Contains(row.RowNumber)) group.Rows.Add(row.RowNumber);
                }
                catch (OverflowException)
                {
                    foreach (var originalRow in group.Rows.Append(row.RowNumber).Distinct()) issues.Add(new("AggregateCountOverflow", "同校年度加總超過 Int32 範圍。", originalRow, "人數"));
                }
            }
            catch (MoePartTimeStudentAssistantImportException ex) { issues.AddRange(ex.Issues); }
            catch (AccountingImportException ex) { issues.AddRange(ex.Issues.Select(x => new MoePartTimeStudentAssistantValidationIssue(x.Code, x.Message, row.RowNumber, x.Field))); }
        }
        if (issues.Count > 0) throw new MoePartTimeStudentAssistantImportException(issues.Distinct().ToArray());
        context.GroupSources.AddRange(groups.Values.Select(g => new MoePartTimeStudentAssistantGroupSource(g.Year, g.Code, g.Rows.ToArray())));
        return new(groups.Values.Select(g => new MoePartTimeStudentAssistantRuledRow(g.Rows[0], g.Year, source.DataSource!, g.Code, g.UniversityKey, g.Award, g.Labor)).ToArray(), resolver.Mode);
    }

    public static MoePartTimeStudentAssistantImportOutcome ExportDiagnostics(MoePartTimeStudentAssistantImportOutcome outcome, MoePartTimeStudentAssistantSeedPipelineContext context)
    {
        var source = context.Source;
        if (source?.SourceProfile is null) return outcome;
        outcome = outcome with { OriginalSourceRowCount = source.OriginalRows.Count };
        var selected = source.OriginalRows.Where(row => outcome.Warnings.Any(x => x.SourceRowNumber == row.SourceRowNumber) || outcome.Issues.Any(x => x.SourceRowNumber == row.SourceRowNumber)).ToArray();
        if (selected.Length == 0) return outcome;
        var path = Path.ChangeExtension(context.Request.OutputPath ?? context.Request.FilePath, "errors.json");
        var payload = new
        {
            schema = "ipweb.student.assistant-source-errors.v1", sourcePath = source.OriginalPath, sourceSheet = source.OriginalSheet,
            sourceHeaderRows = source.OriginalHeaderRows, normalizedHeaders = source.Headers, normalizedPath = source.FilePath, normalizationManifest = context.Request.SourceManifestPath,
            success = outcome.Success, persistence = outcome.Persistence,
            rows = selected.Select(row => new
            {
                originalRow = row.SourceRowNumber, originalValues = row.OriginalValues,
                issues = outcome.Issues.Where(x => x.SourceRowNumber == row.SourceRowNumber), warnings = outcome.Warnings.Where(x => x.SourceRowNumber == row.SourceRowNumber),
                cellDiagnostics = source.Rows.Where(x => x.RowNumber == row.SourceRowNumber && (outcome.Warnings.Any(w => w.SourceRowNumber == x.RowNumber && w.Field == $"人數 (來源欄 {x.SourceColumnNumber})") || outcome.Issues.Any(i => i.SourceRowNumber == x.RowNumber && i.Field == $"人數 (來源欄 {x.SourceColumnNumber})"))).Select(x => new { sourceColumn = x.SourceColumnNumber, normalizedRow = x.NormalizedRowNumber, rawValue = x.Cells[4] }),
            }),
        };
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllText(path, JsonSerializer.Serialize(payload, JsonOptions));
            return outcome with { ErrorRowsPath = Path.GetFullPath(path), ErrorRowCount = selected.Length };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return outcome with { Success = false, ErrorRowCount = selected.Length, Issues = outcome.Issues.Append(new MoePartTimeStudentAssistantValidationIssue("ErrorRowsExportFailed", ex.Message, null, null)).ToArray() };
        }
    }

    private sealed class Group(int year, string code, string universityKey)
    {
        public int Year { get; } = year;
        public string Code { get; } = code;
        public string UniversityKey { get; } = universityKey;
        public int Award { get; set; }
        public int Labor { get; set; }
        public List<int> Rows { get; } = [];
    }

    private static string[] FullRow(IReadOnlyList<string> values, int width)
    {
        if (values.Skip(width).Any(x => !string.IsNullOrWhiteSpace(x))) throw Failure("SourceColumnCountMismatch", "原件或產物有ledger未涵蓋的欄位。");
        return Enumerable.Range(0, width).Select(i => i < values.Count ? values[i] : "").ToArray();
    }
    private static string Text(JsonElement m, string property) => m.TryGetProperty(property, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : throw Failure("SourceManifestInvalid", $"缺少manifest文字欄位{property}。");
    private static int Positive(JsonElement m, string property) => m.TryGetProperty(property, out var v) && v.TryGetInt32(out var n) && n > 0 ? n : throw Failure("SourceManifestInvalid", $"缺少manifest正整數欄位{property}。");
    private static void Require(JsonElement m, string property, string expected) { if (Text(m, property) != expected) throw Failure("SourceManifestProfileMismatch", $"manifest {property}不符。"); }
    private static void RequireHeaders(JsonElement m, IReadOnlyList<string> expected) { if (m.ValueKind != JsonValueKind.Array || !m.EnumerateArray().Select(x => x.GetString()).SequenceEqual(expected)) throw Failure("SourceManifestHeadersMismatch", "manifest欄位不符。"); }
    private static void VerifyHash(JsonElement m, string property, string path) { if (!string.Equals(Text(m, property), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), StringComparison.OrdinalIgnoreCase)) throw Failure("SourceManifestHashMismatch", $"manifest {property}不符。"); }
    private static MoePartTimeStudentAssistantImportException Failure(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);
}
