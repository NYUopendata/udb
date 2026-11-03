using System.Globalization;
using System.Text;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPrivateUniversityBackPaySourceRow(int OriginalRowNumber,
    IReadOnlyList<string> OriginalCells);
public sealed record TeacherPrivateUniversityBackPayTargetRow(int SerialNumber, int Year,
    string DataSource, string UniversityId, string UniversityKey, string BackPay,
    string StartDate, string LastDate, string ImprovementDate, string Reason, string Active);
public sealed record TeacherPrivateUniversityBackPayIssue(int? SourceRow,
    IReadOnlyList<string> OriginalCells, string ColumnName, string Reason,
    string ConflictKey, string ExistingValue);

public static class TeacherPrivateUniversityBackPayValidationError
{
    private const string Key = "TeacherPrivateUniversityBackPayIssues";
    public static InvalidDataException Create(IReadOnlyList<TeacherPrivateUniversityBackPayIssue> issues)
    {
        var ex = new InvalidDataException($"教18驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }
    public static IReadOnlyList<TeacherPrivateUniversityBackPayIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherPrivateUniversityBackPayIssue>;
}

public sealed class TeacherPrivateUniversityBackPayContractBoundary
{
    private static readonly Encoding SqlVarcharEncoding = CreateSqlVarcharEncoding();
    public const string ApprovedSourceSha = "0a38f364ac6e83b8f8113654a192d4a4c5786fa7ddb073c12670db21349a4203";
    public const string ApprovedDataChecksum = "2871f742a0091d7f6581149d5f0763bd29c77606897b55718c094bc5ae1fcc77";
    public const string ConfigId = "teacher-private-university-back-pay-114-moe";
    public static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱",
        "是否積欠專任教師薪資情形", "開始積欠時間", "最後積欠時間", "完成改善時間", "欠薪理由"];
    public static readonly string[] IssueHeaders = ["原始Excel列號", ..Headers, "問題欄位", "原因", "衝突鍵", "既存值"];

    public bool VerifyNormalizedContract(string sourceSha, string configId, string sheet,
        IReadOnlyList<string> headers, int firstSourceRow, int dataRowCount)
    {
        if (!sourceSha.Equals(ApprovedSourceSha, StringComparison.OrdinalIgnoreCase)
            || configId != ConfigId || sheet != "工作表1" || firstSourceRow != 2
            || dataRowCount != 100 || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教18核定來源、工作表、表頭或列範圍不符。");
        return true;
    }

    public bool VerifyArtifacts(string manifestJson, string reportJson, string configSha,
        string outputSha, string reportSha, IReadOnlyList<int> originalRows)
    {
        using var manifestDoc = JsonDocument.Parse(manifestJson);
        using var reportDoc = JsonDocument.Parse(reportJson);
        var m = manifestDoc.RootElement; var report = reportDoc.RootElement;
        var map = m.GetProperty("sourceRowMapping");
        if (Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "configId") != ConfigId || Get(m, "sourceSha256") != ApprovedSourceSha
            || Get(m, "sourceSheet") != "工作表1" || Get(m, "configSha256") != configSha
            || Get(m, "outputSha256") != outputSha || Get(m, "validationReportSha256") != reportSha
            || m.GetProperty("dataRowCount").GetInt32() != 100
            || Get(map, "kind") != "contiguous" || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2 || map.GetProperty("count").GetInt32() != 100
            || !originalRows.SequenceEqual(Enumerable.Range(2, 100))
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教18 manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> Shape(
        TeacherPrivateUniversityBackPaySourceRow source, string universityKey)
    {
        var c = source.OriginalCells;
        var issues = new List<TeacherPrivateUniversityBackPayIssue>();
        void Add(int j, string reason) => issues.Add(new(source.OriginalRowNumber, c.ToArray(),
            Headers[j], reason, "", ""));
        if (c.Count != 10)
        {
            issues.Add(new(source.OriginalRowNumber, c.ToArray(), "欄數", "須為十欄", "", ""));
            throw TeacherPrivateUniversityBackPayValidationError.Create(issues);
        }
        if (c[0] != "114") Add(0, "本批僅接受 114 學年度");
        if (c[3].Length != 4 || c[3].Any(x => !char.IsAsciiLetterOrDigit(x)))
            Add(3, "學校代碼須為四碼英數");
        if (string.IsNullOrWhiteSpace(universityKey)) Add(3, "查無唯一現行校鍵");
        if (c[5] is not ("是" or "否")) Add(5, "是否積欠只接受是或否");
        for (var j = 6; j < 10; j++)
        {
            if (string.IsNullOrWhiteSpace(c[j])) Add(j, "不可空白");
            else if (!FitsSqlVarchar(c[j], j == 9 ? 400 : 19)) Add(j, "超出正式欄位長度或字元無法編碼");
        }
        if (issues.Count > 0) throw TeacherPrivateUniversityBackPayValidationError.Create(issues);
        return [new(1, 114, "MOE", c[3], universityKey, c[5] == "是" ? "Y" : "N",
            c[6], c[7], c[8], c[9], "N")];
    }

    public IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> ReconcileSources(
        IReadOnlyList<TeacherPrivateUniversityBackPaySourceRow> sources,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var output = new List<TeacherPrivateUniversityBackPayTargetRow>(sources.Count);
        var issues = new List<TeacherPrivateUniversityBackPayIssue>();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var source in sources)
        {
            var c = source.OriginalCells;
            var year = c.Count > 0 ? c[0] : "";
            var school = c.Count > 3 ? c[3] : "";
            var key = year + "|" + school;
            if (seen.TryGetValue(key, out var first))
                issues.Add(new(source.OriginalRowNumber, c.ToArray(), "學校代碼",
                    $"來源業務鍵重複，首次出現於原列 {first}", key, ""));
            else seen.Add(key, source.OriginalRowNumber);
            var found = universityKeys.TryGetValue(school, out var university);
            if (!found)
                issues.Add(new(source.OriginalRowNumber, c.ToArray(), "學校代碼", "查無唯一現行校鍵", key, ""));
            try
            {
                var target = Shape(source, university ?? "");
                if (found) output.AddRange(target);
            }
            catch (InvalidDataException ex) when (TeacherPrivateUniversityBackPayValidationError.Issues(ex) is not null)
            {
                foreach (var issue in TeacherPrivateUniversityBackPayValidationError.Issues(ex)!)
                    if (!(issue.Reason == "查無唯一現行校鍵" && !found)) issues.Add(issue);
            }
        }
        if (issues.Count > 0) throw TeacherPrivateUniversityBackPayValidationError.Create(issues);
        return output;
    }

    public string ClassifyExisting(TeacherPrivateUniversityBackPayTargetRow incoming,
        TeacherPrivateUniversityBackPayTargetRow? existing)
    {
        if (existing is null) return "inserted";
        if (incoming.SerialNumber != existing.SerialNumber || incoming.Year != existing.Year
            || incoming.DataSource != existing.DataSource || incoming.UniversityKey != existing.UniversityKey)
            throw new InvalidDataException("教18既存業務鍵不一致。");
        return incoming.BackPay == existing.BackPay && incoming.StartDate == existing.StartDate
            && incoming.LastDate == existing.LastDate && incoming.ImprovementDate == existing.ImprovementDate
            && incoming.Reason == existing.Reason ? "ignored" : "rejected";
    }

    public bool EnsureNoOldKeyConflict(string universityId, string currentKey,
        IReadOnlyDictionary<string, int> oldKeyCounts)
    {
        if (oldKeyCounts.Count == 0) return true;
        var detail = string.Join("、", oldKeyCounts.OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"舊鍵 {x.Key} 既存 {x.Value} 筆"));
        throw new InvalidDataException($"教18校碼 {universityId} 現行鍵 {currentKey} 與 {detail} 衝突。");
    }

    public bool ProjectIssuesXlsx(string outputPath,
        IReadOnlyList<TeacherPrivateUniversityBackPayIssue> issues)
    {
        if (!outputPath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("教18問題資料列須為 .xlsx。");
        var directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (directory is not null) Directory.CreateDirectory(directory);
        using var document = SpreadsheetDocument.Create(outputPath, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart(); workbook.Workbook = new Workbook();
        var worksheet = workbook.AddNewPart<WorksheetPart>();
        var data = new SheetData();
        AddRow(data, 1, IssueHeaders);
        var sorted = issues.OrderBy(x => x.SourceRow ?? int.MaxValue)
            .ThenBy(x => Array.IndexOf(Headers, x.ColumnName))
            .ThenBy(x => x.ColumnName, StringComparer.Ordinal)
            .ThenBy(x => x.Reason, StringComparer.Ordinal).ToArray();
        for (var i = 0; i < sorted.Length; i++)
        {
            var issue = sorted[i];
            var original = issue.OriginalCells.Count == 10 ? issue.OriginalCells : Enumerable.Repeat("", 10).ToArray();
            AddRow(data, (uint)(i + 2), [issue.SourceRow?.ToString(CultureInfo.InvariantCulture) ?? "",
                ..original, issue.ColumnName, issue.Reason, issue.ConflictKey, issue.ExistingValue]);
        }
        worksheet.Worksheet = new Worksheet(data);
        var sheets = workbook.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet { Id = workbook.GetIdOfPart(worksheet), SheetId = 1, Name = "問題資料列" });
        workbook.Workbook.Save();
        return true;
    }

    private static void AddRow(SheetData data, uint number, IReadOnlyList<string> values)
    {
        var row = new Row { RowIndex = number };
        for (var i = 0; i < values.Count; i++)
        {
            if (string.IsNullOrEmpty(values[i])) continue;
            var col = Column(i + 1);
            row.Append(new Cell { CellReference = col + number.ToString(CultureInfo.InvariantCulture),
                DataType = CellValues.InlineString,
                InlineString = new InlineString(new Text(values[i]) { Space = SpaceProcessingModeValues.Preserve }) });
        }
        data.Append(row);
    }

    private static string Column(int index)
    {
        var output = "";
        while (index > 0) { index--; output = (char)('A' + index % 26) + output; index /= 26; }
        return output;
    }
    private static string Get(JsonElement value, string name) => value.GetProperty(name).GetString() ?? "";

    public static bool FitsSqlVarchar(string value, int maxBytes)
    {
        try { return SqlVarcharEncoding.GetByteCount(value) <= maxBytes; }
        catch (EncoderFallbackException) { return false; }
    }

    private static Encoding CreateSqlVarcharEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(950, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
    }
}
