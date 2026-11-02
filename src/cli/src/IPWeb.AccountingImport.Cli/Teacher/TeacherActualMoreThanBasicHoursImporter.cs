using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherActualMoreThanBasicHoursProcessGroup(
    IReadOnlyList<TeacherActualMoreThanBasicHoursSourceRow> Originals,
    IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> Targets,
    string Status, string Reason);

public sealed class TeacherActualMoreThanBasicHoursImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherActualMoreThanBasicHoursContractBoundary boundary,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery periods,
    SqlTeacherActualMoreThanBasicHoursPersistence? persistence)
{
    private const string TvedbPath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx";
    private const string MoePath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx";
    private const string TvedbConfigSha = "ef631e9a635e1286e133bff7c6cf1e46e3c5b5ea02ad8ad09a0ff0f981c30055";
    private const string MoeConfigSha = "36a05a1bc8995e7b90f8c21a0807c1e113da9d7ad0951eda478083b18220d36d";
    private const string TvedbDataChecksum = "34dd2bbf4b7262d847ccc5ae7c22b9b2696c7d9d3a7851d24164aad67662267c";
    private const string MoeDataChecksum = "debd782b6106ac31fe103a4eabd1d86ebdd4e0eb3d77c5775481754d5eed5ab2";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        if (target is not ("json" or "mssql")) throw new InvalidDataException("教20-1 target 只能是 json 或 mssql。");
        var source = ReadSource(paths);
        var originals = source.Rows;
        var groups = originals.GroupBy(GroupKey, StringComparer.Ordinal).ToArray();
        var effective = groups.Where(g => Rank(g.First()) != "助教").ToArray();
        var excluded = groups.Where(g => Rank(g.First()) == "助教").SelectMany(g => g).ToArray();
        var periodKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var issues = new List<TeacherActualMoreThanBasicHoursIssue>();
        foreach (var (year, semester) in new[] { ("113", "2"), ("114", "1") })
        {
            try
            {
                var key = periods.GetReportMasterKey(year, semester);
                periodKeys.Add(year + ":" + semester,
                    boundary.VerifyPeriodReference(year, semester, key));
            }
            catch (InvalidOperationException ex)
            { ReferenceIssues("學年度", year + "/" + semester, "期間參照歧義：" + ex.Message,
                x => x.OriginalCells[0] == year && Semester(x) == semester); }
            catch (InvalidDataException ex)
            { ReferenceIssues("學年度", year + "/" + semester, ex.Message,
                x => x.OriginalCells[0] == year && Semester(x) == semester); }
        }
        foreach (var code in effective.SelectMany(g => g).Select(SchoolCode).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(code)?.UNIVERSITY_KEY;
                if (key is { Length: 12 }) schoolKeys.Add(code, key);
                else ReferenceIssues("學校代碼", code, "查無唯一現行校鍵", x => SchoolCode(x) == code);
            }
            catch (InvalidOperationException ex)
            { ReferenceIssues("學校代碼", code, "現行校參照歧義：" + ex.Message,
                x => SchoolCode(x) == code); }
        }
        var shaped = new List<TeacherActualMoreThanBasicHoursProcessGroup>(effective.Length);
        foreach (var group in effective)
        {
            var first = group.First();
            var cells = first.OriginalCells;
            var period = periodKeys.GetValueOrDefault(cells[0] + ":" + Semester(first)) ?? "";
            var school = schoolKeys.GetValueOrDefault(SchoolCode(first)) ?? "";
            try
            {
                var targets = boundary.ShapeGroup(group.ToArray(), period, school);
                if (targets.Count != 4) throw new InvalidDataException("教20-1有效群展列數不符。");
                shaped.Add(new(group.ToArray(), targets, "preview", "既存衝突未檢查，不能視為可提交"));
            }
            catch (InvalidDataException ex) when (TeacherActualMoreThanBasicHoursValidationError.Issues(ex) is not null)
            {
                foreach (var issue in TeacherActualMoreThanBasicHoursValidationError.Issues(ex)!)
                    if (!issue.Reason.StartsWith("查無唯一", StringComparison.Ordinal)
                        || !issues.Any(x => x.SourceRow == issue.SourceRow && x.ColumnName == issue.ColumnName))
                        issues.Add(issue);
            }
        }
        foreach (var duplicate in shaped.GroupBy(x => NaturalGroupKey(x.Targets[0]), StringComparer.Ordinal)
            .Where(x => x.Count() > 1))
            issues.AddRange(duplicate.SelectMany(x => x.Originals).Select(x =>
                new TeacherActualMoreThanBasicHoursIssue(x.OriginalRowNumber, x.DataSource,
                    "學系名稱", x.OriginalCells[x.DataSource == "TVEDB" ? 7 : 5],
                    "來源群在正式自然鍵重複", x.OriginalCells)));
        if (issues.Count > 0) throw TeacherActualMoreThanBasicHoursValidationError.Create(issues);
        if (target == "json") return (0, ResultJson(source.DataSource, originals.Count,
            excluded, shaped, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教20-1 SQL persistence 不可用。");
        var run = persistence.Commit(shaped, boundary);
        return (run.ExitCode, ResultJson(source.DataSource, originals.Count,
            excluded, run.Groups,
            run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));

        void ReferenceIssues(string column, string raw, string reason,
            Func<TeacherActualMoreThanBasicHoursSourceRow, bool> applies)
        {
            issues.AddRange(effective.SelectMany(x => x).Where(applies).Select(x =>
                new TeacherActualMoreThanBasicHoursIssue(x.OriginalRowNumber, x.DataSource,
                    column, raw, reason, x.OriginalCells)));
        }
    }

    private (string DataSource, IReadOnlyList<TeacherActualMoreThanBasicHoursSourceRow> Rows) ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var doc = JsonDocument.Parse(manifestText);
        var m = doc.RootElement;
        var id = Get(m, "configId");
        if (id is not (TeacherActualMoreThanBasicHoursContractBoundary.TvedbConfigId
                or TeacherActualMoreThanBasicHoursContractBoundary.MoeConfigId))
            throw new InvalidDataException("教20-1 mapping 不在核定來源內。");
        var tech = id == TeacherActualMoreThanBasicHoursContractBoundary.TvedbConfigId;
        var sourcePath = tech ? TvedbPath : MoePath;
        var sourceSha = tech ? TeacherActualMoreThanBasicHoursContractBoundary.TvedbSourceSha
            : TeacherActualMoreThanBasicHoursContractBoundary.MoeSourceSha;
        var configSha = tech ? TvedbConfigSha : MoeConfigSha;
        var checksum = tech ? TvedbDataChecksum : MoeDataChecksum;
        var sheet = tech ? "教20-1" : "工作表3";
        var first = tech ? 8 : 2;
        var count = tech ? 5456 : 20497;
        var width = tech ? 13 : 11;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(m, "sourcePath") != sourcePath || Get(m, "sourceSha256") != sourceSha
            || Get(m, "sourceSheet") != sheet
            || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(sourcePath) != sourceSha
            || Hash(paths.Config) != configSha
            || m.GetProperty("sourceDataStartRow").GetInt32() != first
            || m.GetProperty("sourceDataEndRow").GetInt32() != first + count - 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual(tech ? [2, 3] : [1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, width))
            || !Strings(m, "allowedDataRowTransforms").SequenceEqual(tech ? ["skipLeadingSourceRows"] : [])
            || !Strings(m, "appliedDataRowTransforms").SequenceEqual(tech ? ["skipLeadingSourceRows"] : []))
            throw new InvalidDataException("教20-1 manifest、mapping 或來源範圍不符。");
        using var configDoc = JsonDocument.Parse(File.ReadAllText(paths.Config));
        if (Get(configDoc.RootElement, "schema") != "ipweb.teacher.normalization-config.v1"
            || configDoc.RootElement.GetProperty("mappings").GetArrayLength() != 1
            || Get(configDoc.RootElement.GetProperty("mappings")[0], "id") != id)
            throw new InvalidDataException("教20-1 JSON mapping 不符。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(sourceSha, id, sheet, flat.Headers, first, flat.Rows.Count);
        VerifyApprovedDataChecksum(tech ? "TVEDB" : "MOE", Get(m, "sourceDataChecksum"),
            Get(m, "dataChecksum"), Get(m, "expectedDataChecksum"), flat.Rows.Select(x => x.Cells).ToArray());
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "sourcePath") != sourcePath || Get(report, "sourceSheet") != sheet
            || Get(report, "configSha256") != Hash(paths.Config)
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教20-1轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText, Hash(paths.Config),
            Hash(paths.File), Hash(reportPath), Enumerable.Range(first, count).ToArray());
        var originals = new TeacherActualMoreThanBasicHoursSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            if (flat.Rows[i].RowNumber != i + 2 || flat.Rows[i].Cells.Count != width)
                throw new InvalidDataException($"教20-1平面第 {i + 2} 列追溯無效。");
            originals[i] = new(first + i, flat.Rows[i].Cells, tech ? "TVEDB" : "MOE");
        }
        return (tech ? "TVEDB" : "MOE", originals);
    }

    public static void VerifyApprovedDataChecksum(string dataSource,
        string sourceDataChecksum, string dataChecksum, string expectedDataChecksum,
        IReadOnlyList<IReadOnlyList<string>> flatCells)
    {
        var approved = dataSource switch
        { "TVEDB" => TvedbDataChecksum, "MOE" => MoeDataChecksum,
            _ => throw new InvalidDataException("教20-1來源別不在核定範圍。") };
        var json = JsonSerializer.Serialize(flatCells.Select(x => x.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var actual = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        if (sourceDataChecksum != approved || dataChecksum != approved
            || expectedDataChecksum != approved || actual != approved)
            throw new InvalidDataException("教20-1平面資料格與核定原件 checksum 不符。");
    }

    private static string ResultJson(string dataSource, int original,
        IReadOnlyList<TeacherActualMoreThanBasicHoursSourceRow> excluded,
        IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> groups,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed", report = "teacher-actual-more-than-basic-hours",
            dataSource, sourceSha256 = dataSource == "TVEDB"
                ? TeacherActualMoreThanBasicHoursContractBoundary.TvedbSourceSha
                : TeacherActualMoreThanBasicHoursContractBoundary.MoeSourceSha,
            transactionStatus = status, existingConflictCheck, committable,
            excludedRows = excluded.Select(x => new { dataSource = x.DataSource,
                sourceRowNumber = x.OriginalRowNumber, originalCells = x.OriginalCells,
                reason = "助教不在核准四職級範圍" }),
            totals = new { original, excluded = excluded.Count, groups = groups.Count,
                expanded = groups.Sum(x => x.Targets.Count), written,
                ignored = groups.Where(x => x.Status.StartsWith("ignored", StringComparison.Ordinal)).Sum(x => x.Targets.Count),
                rejected = groups.Where(x => x.Status == "rejected").Sum(x => x.Targets.Count) },
            groups = groups.Select(x => new { sourceRows = x.Originals.Select(y => new
                { sourceRowNumber = y.OriginalRowNumber, originalCells = y.OriginalCells }),
                status = x.Status, reason = x.Reason, targets = x.Targets })
        });

    private static string GroupKey(TeacherActualMoreThanBasicHoursSourceRow row)
    {
        var x = row.OriginalCells;
        var tech = row.DataSource == "TVEDB";
        if (x.Count != (tech ? 13 : 11))
            throw TeacherActualMoreThanBasicHoursValidationError.Create(
                [new(row.OriginalRowNumber, row.DataSource, "欄數", x.Count.ToString(), "來源欄數不符", x)]);
        return string.Join("|", row.DataSource, x[0], x[1], x[tech ? 4 : 2],
            x[tech ? 5 : 3], x[tech ? 6 : 4], x[tech ? 7 : 5].Trim(), x[tech ? 8 : 6]);
    }

    private static string NaturalGroupKey(TeacherActualMoreThanBasicHoursTargetRow row)
        => string.Join("|", row.SerialNumber, row.PeriodKey, row.DataSource,
            row.UniversityKey, row.IscedId, row.DepartmentName, row.Class);

    private static string Rank(TeacherActualMoreThanBasicHoursSourceRow row)
        => row.OriginalCells[row.DataSource == "TVEDB" ? 8 : 6];
    private static string SchoolCode(TeacherActualMoreThanBasicHoursSourceRow row)
        => row.OriginalCells[row.DataSource == "TVEDB" ? 4 : 2];
    private static string Semester(TeacherActualMoreThanBasicHoursSourceRow row)
        => row.OriginalCells[1] == "下" ? "2" : row.OriginalCells[1] == "上" ? "1" : row.OriginalCells[1];
    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string[] Strings(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
