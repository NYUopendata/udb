using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Queries;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherReducingTeachingHoursProcessRow(
    TeacherReducingTeachingHoursSourceRow Original,
    TeacherReducingTeachingHoursTargetRow Target, string Status, string Reason,
    IReadOnlyList<TeacherReducingTeachingHoursSourceRow>? Originals = null);

public sealed class TeacherReducingTeachingHoursImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherReducingTeachingHoursContractBoundary boundary,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery periods,
    SqlTeacherReducingTeachingHoursPersistence? persistence)
{
    private const string TvConfigSha = "9a07e2dfb075f48c6fb5bb2d996929330f7f75779762b247f398ac269ae3ee51";
    private const string MoeConfigSha = "10144124babf61101d47d0ffae380a044d6b56d29a8623d63e217adb55f35699";
    private const string TvSourceChecksum = "b54106441115e8c80c3f89ba58a7d53b39f6720097792e62513a7d691fc6835a";
    private const string TvFlatChecksum = "22cb5ac3c45e4524a1cf16f90bde9121be0844aed9ef282010da4d1038b0c025";
    private const string MoeFlatChecksum = "391e8af3d8134dcaca070531882958077ed0675e7748bddc26246fdd583b9b53";
    private static readonly int[] TvColumns = [1, 2, 5, 6, 7, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18];

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        if (target is not ("json" or "mssql")) throw new InvalidDataException("教21-1 target 僅支援 json 或 mssql。");
        var originals = ReadSource(paths);
        var periodKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var issues = new List<TeacherReducingTeachingHoursIssue>();
        foreach (var (year, semester) in new[] { ("113", "2"), ("114", "1") })
        {
            try
            {
                var key = periods.GetReportMasterKey(year, semester);
                if (key is { Length: 12 }) periodKeys.Add(year + ":" + semester, key);
                else AddIssues("學年度", year + "/" + semester, "查無唯一有效期間", x =>
                    Flat(x)[0] == year && NormalizeSemester(Flat(x)[1]) == semester);
            }
            catch (InvalidOperationException ex)
            { AddIssues("學年度", year + "/" + semester, "期間參照歧義：" + ex.Message, x =>
                Flat(x)[0] == year && NormalizeSemester(Flat(x)[1]) == semester); }
        }
        foreach (var code in originals.Select(x => Flat(x)[2]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(code)?.UNIVERSITY_KEY;
                if (key is { Length: 12 }) schoolKeys.Add(code, key);
                else AddIssues("學校代碼", code, "查無唯一現行校鍵", x => Flat(x)[2] == code);
            }
            catch (InvalidOperationException ex)
            { AddIssues("學校代碼", code, "現行校鍵歧義：" + ex.Message, x => Flat(x)[2] == code); }
        }
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> targets = [];
        try { targets = boundary.ReconcileSources(originals, periodKeys, schoolKeys); }
        catch (InvalidDataException ex) when (TeacherReducingTeachingHoursValidationError.Issues(ex) is { } found)
        { issues.AddRange(found); }
        if (issues.Count > 0) throw TeacherReducingTeachingHoursValidationError.Create(issues);
        if (targets.Count != originals.Count * 8) throw new InvalidDataException("教21-1 八原因展列數不符。");
        var rows = targets.Select((value, index) => new TeacherReducingTeachingHoursProcessRow(
            originals[index / 8], value, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, false));
        if (persistence is null) throw new InvalidOperationException("教21-1 SQL persistence 不可用。");
        var committed = persistence.Commit(rows, boundary);
        return (0, ResultJson(committed.Rows, "committed", committed.Written, true));

        void AddIssues(string column, string raw, string reason,
            Func<TeacherReducingTeachingHoursSourceRow, bool> match)
            => issues.AddRange(originals.Where(match).Select(x => new TeacherReducingTeachingHoursIssue(
                x.OriginalRowNumber, x.DataSource, Flat(x)[2], column, raw, reason, x.OriginalCells)));
    }

    private IReadOnlyList<TeacherReducingTeachingHoursSourceRow> ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var md = JsonDocument.Parse(manifestText);
        var m = md.RootElement;
        var id = Get(m, "configId");
        if (id is not (TeacherReducingTeachingHoursContractBoundary.TvedbId
                or TeacherReducingTeachingHoursContractBoundary.MoeId))
            throw new InvalidDataException("教21-1 mapping ID 非核定來源。");
        var tv = id == TeacherReducingTeachingHoursContractBoundary.TvedbId;
        var sourceSha = tv ? TeacherReducingTeachingHoursContractBoundary.TvedbSha
            : TeacherReducingTeachingHoursContractBoundary.MoeSha;
        var sheet = tv ? "教21-1" : "Sheet1";
        var count = tv ? 4208 : 7404;
        var first = tv ? 8 : 2;
        var columns = tv ? TvColumns : Enumerable.Range(1, 15).ToArray();
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (string.IsNullOrWhiteSpace(Get(m, "sourcePath")) || Get(m, "sourceSha256") != sourceSha
            || Get(m, "sourceSheet") != sheet
            || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath)
            || Hash(paths.Config) != (tv ? TvConfigSha : MoeConfigSha)
            || m.GetProperty("sourceDataStartRow").GetInt32() != first
            || m.GetProperty("sourceDataEndRow").GetInt32() != first + count - 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual(tv ? [2, 3] : [1])
            || !Ints(m, "columnMapping").SequenceEqual(columns)
            || !Strings(m, "allowedDataRowTransforms").SequenceEqual(tv ? ["skipLeadingSourceRows"] : [])
            || !Strings(m, "appliedDataRowTransforms").SequenceEqual(tv ? ["skipLeadingSourceRows"] : []))
            throw new InvalidDataException("教21-1 manifest、mapping 或來源範圍不符。");
        using var cd = JsonDocument.Parse(File.ReadAllText(paths.Config));
        if (Get(cd.RootElement, "schema") != "ipweb.teacher.normalization-config.v1"
            || cd.RootElement.GetProperty("mappings").GetArrayLength() != 1
            || Get(cd.RootElement.GetProperty("mappings")[0], "id") != id)
            throw new InvalidDataException("教21-1 JSON mapping 無效。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(sourceSha, id, sheet, flat.Headers, first, flat.Rows.Count);
        var approved = tv ? TvFlatChecksum : MoeFlatChecksum;
        var json = JsonSerializer.Serialize(flat.Rows.Select(x => x.Cells.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var actual = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        if (Get(m, "sourceDataChecksum") != (tv ? TvSourceChecksum : MoeFlatChecksum)
            || Get(m, "dataChecksum") != approved || Get(m, "expectedDataChecksum") != approved
            || actual != approved)
            throw new InvalidDataException("教21-1 平面資料格與核定來源 checksum 不符。");
        var reportText = File.ReadAllText(reportPath);
        using var rd = JsonDocument.Parse(reportText);
        var report = rd.RootElement;
        if (Get(report, "sourcePath") != Get(m, "sourcePath") || Get(report, "sourceSheet") != sheet
            || Get(report, "configSha256") != Hash(paths.Config)
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教21-1 轉換報告無效。");
        var reportColumns = report.GetProperty("columnMappings").EnumerateArray().ToArray();
        if (reportColumns.Length != 15 || reportColumns.Where((entry, index) =>
                entry.GetProperty("outputColumn").GetInt32() != index + 1
                || entry.GetProperty("sourceColumn").GetInt32() != columns[index]
                || Get(entry, "outputHeader") != TeacherReducingTeachingHoursContractBoundary.Headers[index]).Any()
            || tv && (m.GetProperty("skippedSourceRowCount").GetInt32() != 4
                || report.GetProperty("skippedRows").GetArrayLength() != 4))
            throw new InvalidDataException("教21-1 報告欄位映射或技職提示列追溯不符。");
        boundary.VerifyArtifactContract(manifestText, reportText, Hash(paths.Config),
            Hash(paths.File), Hash(reportPath), Enumerable.Range(first, count).ToArray());
        var provenance = report.GetProperty("sourceDataRows").EnumerateArray().ToArray();
        if (provenance.Length != count)
            throw new InvalidDataException("教21-1 完整原始列追溯數量不符。");
        var rawRows = provenance.Select(x => x.GetProperty("sourceValues").EnumerateArray()
            .Select(v => v.GetString() ?? "").ToArray()).ToArray();
        var rawJson = JsonSerializer.Serialize(rawRows,
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var rawChecksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawJson))).ToLowerInvariant();
        if (rawChecksum != Get(m, "sourceDataChecksum"))
            throw new InvalidDataException("教21-1 完整原始列 checksum 不符。");
        var result = new TeacherReducingTeachingHoursSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            var f = flat.Rows[i];
            var r = provenance[i];
            if (f.RowNumber != i + 2 || f.Cells.Count != 15
                || r.GetProperty("sourceRowNumber").GetInt32() != first + i
                || rawRows[i].Length < columns.Max())
                throw new InvalidDataException($"教21-1 平面第 {i + 2} 列無法追溯原件。");
            var projected = columns.Select(index => rawRows[i][index - 1]).ToArray();
            if (!projected.SequenceEqual(f.Cells, StringComparer.Ordinal))
                throw new InvalidDataException($"教21-1 平面第 {i + 2} 列與追溯資料 {first + i} 列不同。");
            result[i] = new(first + i, tv ? "TVEDB" : "MOE", rawRows[i], f.Cells);
        }
        return result;
    }

    private static string ResultJson(IReadOnlyList<TeacherReducingTeachingHoursProcessRow> rows,
        string status, int written, bool committable)
        => JsonSerializer.Serialize(new { success = true, report = "teacher-reducing-teaching-hours",
            transactionStatus = status, committable,
            totals = new { original = rows.Select(x => (x.Original.DataSource, x.Original.OriginalRowNumber)).Distinct().Count(),
                expanded = rows.Count, written, ignored = rows.Count(x => x.Status == "ignored") },
            rows = rows.Select(x => new { sourceRowNumber = x.Original.OriginalRowNumber,
                dataSource = x.Original.DataSource, originalCells = x.Original.OriginalCells,
                flatCells = x.Original.FlatCells, status = x.Status, target = x.Target }) });

    private static IReadOnlyList<string> Flat(TeacherReducingTeachingHoursSourceRow x)
        => x.FlatCells ?? x.OriginalCells;
    private static string NormalizeSemester(string x) => x == "下" ? "2" : x == "上" ? "1" : x;
    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement e, string name)
        => e.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string[] Strings(JsonElement e, string name)
        => e.GetProperty(name).EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
