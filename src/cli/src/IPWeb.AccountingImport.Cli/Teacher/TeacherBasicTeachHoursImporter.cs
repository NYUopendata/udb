using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherBasicTeachHoursProcessRow(TeacherBasicTeachHoursSourceRow Original,
    TeacherBasicTeachHoursTargetRow Target, string Status, string Reason);

public sealed class TeacherBasicTeachHoursImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherBasicTeachHoursContractBoundary boundary,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery periods,
    SqlTeacherBasicTeachHoursPersistence? persistence)
{
    private const string TvedbDataChecksum = "3484e718e7e61d33c5d14045b0eb1922f031398119d70740286c44ef975a0bca";
    private const string MoeDataChecksum = "3d9ae43686225f7d54b6972b62b103774c5b4203c13a0d26cd40c50227a8e385";

    public static void VerifyApprovedDataChecksum(string dataSource,
        string sourceDataChecksum, string dataChecksum, string expectedDataChecksum,
        IReadOnlyList<IReadOnlyList<string>> flatCells)
    {
        var approved = dataSource switch
        {
            "TVEDB" => TvedbDataChecksum,
            "MOE" => MoeDataChecksum,
            _ => throw new InvalidDataException("教19來源別不在核定範圍。")
        };
        var json = JsonSerializer.Serialize(flatCells.Select(x => x.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var actual = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        if (sourceDataChecksum != approved || dataChecksum != approved
            || expectedDataChecksum != approved || actual != approved)
            throw new InvalidDataException("教19平面資料格與核定原件 checksum 不符。");
    }

    private const string TvedbPath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx";
    private const string MoePath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/第二次/教19.專任教師基本授課時數-以「校」統計.xlsx";
    private const string TvedbConfigSha = "cfb3443d6e6f69d16a9758ef368bbc818243916bab1d576d5341cb80336a64b7";
    private const string MoeConfigSha = "38cbc4f99dba19790bae9cb955f16d37683da2adcf0e323d4759c3f1c370389e";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        if (target is not ("json" or "mssql")) throw new InvalidDataException("教19 target 只能是 json 或 mssql。");
        var originals = ReadSource(paths);
        var periodKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var issues = new List<TeacherBasicTeachHoursIssue>();
        foreach (var (year, semester) in new[] { ("113", "2"), ("114", "1") })
        {
            try
            {
                var key = periods.GetReportMasterKey(year, semester);
                if (key is { Length: 12 }) periodKeys.Add(year + ":" + semester, key);
                else AddReferenceIssues("學年度", year + "/" + semester, "查無唯一有效期間鍵",
                    x => x.OriginalCells[0] == year && NormalizeSemester(x.OriginalCells[1]) == semester);
            }
            catch (InvalidOperationException ex)
            { AddReferenceIssues("學年度", year + "/" + semester, "期間參照歧義：" + ex.Message,
                x => x.OriginalCells[0] == year && NormalizeSemester(x.OriginalCells[1]) == semester); }
        }
        foreach (var code in originals.Select(SchoolCode).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(code)?.UNIVERSITY_KEY;
                if (key is { Length: 12 }) schoolKeys.Add(code, key);
                else AddReferenceIssues("學校代碼", code, "查無唯一現行校鍵", x => SchoolCode(x) == code);
            }
            catch (InvalidOperationException ex)
            { AddReferenceIssues("學校代碼", code, "現行校參照歧義：" + ex.Message,
                x => SchoolCode(x) == code); }
        }
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> targets = [];
        try { targets = boundary.ReconcileSources(originals, periodKeys, schoolKeys); }
        catch (InvalidDataException ex) when (TeacherBasicTeachHoursValidationError.Issues(ex) is not null)
        {
            foreach (var issue in TeacherBasicTeachHoursValidationError.Issues(ex)!)
                if (!issue.Reason.StartsWith("查無唯一", StringComparison.Ordinal)
                    || !issues.Any(x => x.SourceRow == issue.SourceRow && x.ColumnName == issue.ColumnName))
                    issues.Add(issue);
        }
        if (issues.Count > 0) throw TeacherBasicTeachHoursValidationError.Create(issues);
        if (targets.Count != originals.Count * 4) throw new InvalidDataException("教19展列數不符。");
        var rows = targets.Select((value, index) => new TeacherBasicTeachHoursProcessRow(
            originals[index / 4], value, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教19 SQL persistence 不可用。");
        var run = persistence.Commit(rows.Select(x => x with { Status = "ready", Reason = "" }).ToArray(), boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));

        void AddReferenceIssues(string column, string raw, string reason,
            Func<TeacherBasicTeachHoursSourceRow, bool> applies)
        {
            issues.AddRange(originals.Where(applies).Select(x => new TeacherBasicTeachHoursIssue(
                x.OriginalRowNumber, x.DataSource, SchoolCode(x), column, raw, reason,
                "", "", x.OriginalCells)));
        }
    }

    private IReadOnlyList<TeacherBasicTeachHoursSourceRow> ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var doc = JsonDocument.Parse(manifestText);
        var m = doc.RootElement;
        var id = Get(m, "configId");
        if (id is not (TeacherBasicTeachHoursContractBoundary.TvedbConfigId
                or TeacherBasicTeachHoursContractBoundary.MoeConfigId))
            throw new InvalidDataException("教19 mapping 不在核定來源內。");
        var tvedb = id == TeacherBasicTeachHoursContractBoundary.TvedbConfigId;
        var sourcePath = tvedb ? TvedbPath : MoePath;
        var sourceSha = tvedb ? TeacherBasicTeachHoursContractBoundary.TvedbSourceSha
            : TeacherBasicTeachHoursContractBoundary.MoeSourceSha;
        var approvedConfigSha = tvedb ? TvedbConfigSha : MoeConfigSha;
        var sheet = tvedb ? "教19" : "工作表2";
        var count = tvedb ? 147 : 149;
        var first = tvedb ? 6 : 2;
        var width = tvedb ? 10 : 8;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(m, "sourcePath") != sourcePath || Get(m, "sourceSha256") != sourceSha
            || Get(m, "sourceSheet") != sheet || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(sourcePath) != sourceSha
            || Hash(paths.Config) != approvedConfigSha
            || m.GetProperty("sourceDataStartRow").GetInt32() != first
            || m.GetProperty("sourceDataEndRow").GetInt32() != first + count - 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual(tvedb ? [2, 3] : [1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, width))
            || !Strings(m, "allowedDataRowTransforms").SequenceEqual(tvedb ? ["skipLeadingSourceRows"] : [])
            || !Strings(m, "appliedDataRowTransforms").SequenceEqual(tvedb ? ["skipLeadingSourceRows"] : []))
            throw new InvalidDataException("教19 manifest、mapping 或來源範圍不符。");
        var configText = File.ReadAllText(paths.Config);
        using var configDoc = JsonDocument.Parse(configText);
        if (Get(configDoc.RootElement, "schema") != "ipweb.teacher.normalization-config.v1"
            || configDoc.RootElement.GetProperty("mappings").GetArrayLength() != 1
            || Get(configDoc.RootElement.GetProperty("mappings")[0], "id") != id)
            throw new InvalidDataException("教19 JSON mapping 不符。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(sourceSha, id, sheet, flat.Headers, first, flat.Rows.Count);
        VerifyApprovedDataChecksum(tvedb ? "TVEDB" : "MOE",
            Get(m, "sourceDataChecksum"), Get(m, "dataChecksum"),
            Get(m, "expectedDataChecksum"), flat.Rows.Select(x => x.Cells).ToArray());
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "sourcePath") != sourcePath || Get(report, "sourceSheet") != sheet
            || Get(report, "configSha256") != Hash(paths.Config)
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教19轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            Enumerable.Range(first, count).ToArray());
        var originals = new TeacherBasicTeachHoursSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            if (flat.Rows[i].RowNumber != i + 2 || flat.Rows[i].Cells.Count != width)
                throw new InvalidDataException($"教19平面第 {i + 2} 列追溯無效。");
            originals[i] = new(first + i, flat.Rows[i].Cells, tvedb ? "TVEDB" : "MOE");
        }
        return originals;
    }

    private static string ResultJson(IReadOnlyList<TeacherBasicTeachHoursProcessRow> rows,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed", report = "teacher-basic-teach-hours",
            sources = rows.Select(x => x.Original.DataSource).Distinct().ToArray(),
            sourceSha256 = rows[0].Original.DataSource == "TVEDB"
                ? TeacherBasicTeachHoursContractBoundary.TvedbSourceSha
                : TeacherBasicTeachHoursContractBoundary.MoeSourceSha,
            transactionStatus = status, existingConflictCheck, committable,
            totals = new { original = rows.Select(x => (x.Original.DataSource, x.Original.OriginalRowNumber)).Distinct().Count(),
                expanded = rows.Count, written, ignored = rows.Count(x => x.Status.StartsWith("ignored", StringComparison.Ordinal)),
                rejected = rows.Count(x => x.Status == "rejected") },
            rows = rows.Select(x => new { sourceRowNumber = x.Original.OriginalRowNumber,
                dataSource = x.Original.DataSource, originalCells = x.Original.OriginalCells,
                status = x.Status, reason = x.Reason, target = x.Target })
        });

    private static string SchoolCode(TeacherBasicTeachHoursSourceRow x)
        => x.OriginalCells.ElementAtOrDefault(x.DataSource == "TVEDB" ? 4 : 2) ?? "";
    private static string NormalizeSemester(string x) => x == "下" ? "2" : x == "上" ? "1" : x;
    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string[] Strings(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
