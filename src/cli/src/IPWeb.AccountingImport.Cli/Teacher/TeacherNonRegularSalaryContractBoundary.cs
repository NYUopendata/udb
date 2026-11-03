using System.Globalization;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherNonRegularSalarySourceRow(
    int OriginalRowNumber, string SourceSha256, string SourceSheet,
    IReadOnlyList<string> OriginalCells, IReadOnlyList<string> FlatCells);

public sealed record TeacherNonRegularSalaryTargetRow(
    int OriginalRowNumber, string UniversityId, string UniversityKey,
    string DataSource, string TeacherKind, string ContractRank,
    string AvgSalary, string AvgRatio);

public sealed record TeacherNonRegularSalaryRankResult(
    string Rank, string Status, string Reason);

public sealed record TeacherNonRegularSalaryProcessRow(
    TeacherNonRegularSalarySourceRow Original, string Status, string Reason,
    IReadOnlyList<TeacherNonRegularSalaryTargetRow> Targets,
    IReadOnlyList<TeacherNonRegularSalaryRankResult> Ranks);

public sealed record TeacherNonRegularSalaryWritePlan(
    IReadOnlyList<TeacherNonRegularSalaryProcessRow> Rows,
    int Written, int Ignored, int Rejected);

public sealed record TeacherNonRegularSalaryBatchResult(
    int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherNonRegularSalaryProcessRow> Rows);

public sealed class TeacherNonRegularSalaryContractBoundary
{
    public const string TvedbSourceSha256 = "e192ae61b5e8145ddca0e83ab98a057459367664fc13ea39012ac715835138e8";
    public const string HedbSourceSha256 = "bee5a1268928039652434e4afb0fdb307e834497d95cb9fda9c76b3498dc43bf";
    public const string TvedbConfigId = "teacher-nonregular-salary-114-tvedb";
    public const string HedbConfigId = "teacher-nonregular-salary-114-hedb";
    public static readonly string[] Ranks = ["PROF", "AP", "Asst Prof", "INSTRUCTOR"];
    public static readonly string[] Headers = [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "教師類別",
        "專任教授平均支給數額", "專任教授與公立學校支給數額相較之比率",
        "專任副教授平均支給數額", "專任副教授與公立學校支給數額相較之比率",
        "專任助理教授平均支給數額", "專任助理教授與公立學校支給數額相較之比率",
        "專任講師平均支給數額", "專任講師與公立學校支給數額相較之比率"
    ];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int sourceStartRow, int rowCount)
    {
        var tvedb = sourceSha256.Equals(TvedbSourceSha256, StringComparison.OrdinalIgnoreCase)
            && configId == TvedbConfigId && sourceSheet == "教10" && sourceStartRow == 7 && rowCount == 119;
        var hedb = sourceSha256.Equals(HedbSourceSha256, StringComparison.OrdinalIgnoreCase)
            && configId == HedbConfigId && sourceSheet == "★教10-給校庫 (修正)"
            && sourceStartRow == 5 && rowCount == 148;
        if (!(tvedb || hedb) || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教10來源、mapping、sheet、表頭或列範圍不符核定契約。");
        return true;
    }

    public IReadOnlyList<TeacherNonRegularSalaryProcessRow> ProcessRows(
        string dataSource, IReadOnlyList<TeacherNonRegularSalarySourceRow> rows)
    {
        if (dataSource is not ("TVEDB" or "HEDB"))
            throw new InvalidDataException("教10資料來源須為 TVEDB 或 HEDB。");
        var output = new List<TeacherNonRegularSalaryProcessRow>(rows.Count);
        var numericFailure = false;
        foreach (var row in rows)
        {
            var cells = row.FlatCells;
            if (cells.Count != 14 || row.OriginalCells.Count != 14 || cells[0] != "114")
                throw new InvalidDataException($"教10原件第 {row.OriginalRowNumber} 列結構或年度無效。");
            var kind = cells[5] switch
            {
                "專案教學人員" => "Project", "專業技術人員" => "Technical",
                "專業技術教師" => "TechnicalTeacher", _ => ""
            };
            var errors = new List<string>();
            var targets = new List<TeacherNonRegularSalaryTargetRow>(4);
            if (kind.Length == 0) errors.Add($"教師類別「{cells[5]}」無效");
            for (var i = 0; i < 4; i++)
            {
                var salaryText = cells[6 + i * 2];
                var ratioText = cells[7 + i * 2];
                var salary = FormatSalary(salaryText, dataSource);
                var ratio = FormatRatio(ratioText, dataSource, salaryText);
                if (salary is null) { errors.Add($"{Ranks[i]} 金額「{salaryText}」無效"); numericFailure = true; }
                if (ratio is null) { errors.Add($"{Ranks[i]} 比率「{ratioText}」無效"); numericFailure = true; }
                if (salary is not null && ratio is not null && kind.Length > 0)
                    targets.Add(new(row.OriginalRowNumber, cells[3], "", dataSource, kind,
                        Ranks[i], salary, ratio));
            }
            output.Add(errors.Count == 0
                ? new(row, "ready", "", targets, [])
                : new(row, "rejected", string.Join("；", errors), [], []));
        }
        if (numericFailure)
            return output.Select(row => row with { Status = "rejected", Targets = [],
                Reason = row.Reason.Length > 0 ? row.Reason : "來源批金額或比率驗證失敗，整批拒絕" }).ToArray();
        return output;
    }

    public IReadOnlyList<TeacherNonRegularSalaryProcessRow> ResolveSchools(
        IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows,
        Func<string, string?> resolveCurrentUniversityKey)
    {
        var result = new List<TeacherNonRegularSalaryProcessRow>(rows.Count);
        foreach (var row in rows)
        {
            if (row.Status == "rejected") { result.Add(row); continue; }
            var id = row.Targets[0].UniversityId;
            string? key;
            try { key = resolveCurrentUniversityKey(id); }
            catch (InvalidOperationException)
            {
                result.Add(row with { Status = "rejected", Reason = $"學校代碼 {id} 參照歧義", Targets = [] });
                continue;
            }
            result.Add(string.IsNullOrWhiteSpace(key)
                ? row with { Status = "rejected", Reason = $"學校代碼 {id} 查無唯一參照", Targets = [] }
                : row with { Targets = row.Targets.Select(target => target with { UniversityKey = key }).ToArray() });
        }
        return result;
    }

    public TeacherNonRegularSalaryWritePlan PlanAgainstExisting(
        IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows,
        IReadOnlyList<TeacherNonRegularSalaryTargetRow> existing)
    {
        var known = existing.ToDictionary(NaturalKey, StringComparer.Ordinal);
        var result = new List<TeacherNonRegularSalaryProcessRow>(rows.Count);
        var written = 0; var ignored = 0; var rejected = 0;
        foreach (var row in rows)
        {
            if (row.Status == "rejected") { result.Add(row); rejected += 4; continue; }
            var ranks = new List<TeacherNonRegularSalaryRankResult>(4);
            foreach (var target in row.Targets)
            {
                if (known.TryGetValue(NaturalKey(target), out var old))
                {
                    ignored++;
                    var difference = new List<string>();
                    if (old.AvgSalary != target.AvgSalary) difference.Add("金額");
                    if (old.AvgRatio != target.AvgRatio) difference.Add("比率");
                    ranks.Add(new(target.ContractRank, "ignored", difference.Count == 0
                        ? "自然鍵已存在，忽略" : $"自然鍵已存在，保留既存值；{string.Join("、", difference)}字串差異"));
                }
                else { written++; ranks.Add(new(target.ContractRank, "written", "")); }
            }
            var status = ranks.All(x => x.Status == "ignored") ? "ignored"
                : ranks.All(x => x.Status == "written") ? "written" : "partial";
            result.Add(row with { Status = status,
                Reason = string.Join("；", ranks.Where(x => x.Reason.Length > 0).Select(x => x.Reason).Distinct()),
                Ranks = ranks });
        }
        return new(result, written, ignored, rejected);
    }

    public string ProjectResultJson(
        IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows,
        string transactionStatus, bool includePreviewRows = false)
    {
        var issues = rows.Where(x => x.Status is "ignored" or "rejected" or "partial" or "rolled_back")
            .OrderBy(x => x.Original.OriginalRowNumber).Select(row => new
            {
                sourceFileSha256 = row.Original.SourceSha256,
                sourceSheet = row.Original.SourceSheet,
                sourceRowNumber = row.Original.OriginalRowNumber,
                originalValues = Headers.Zip(row.Original.OriginalCells,
                    (name, value) => (name, value)).ToDictionary(x => x.name, x => x.value),
                status = row.Status,
                reason = row.Reason,
                ranks = (row.Ranks.Count > 0 ? row.Ranks : Ranks.Select(rank =>
                    new TeacherNonRegularSalaryRankResult(rank, row.Status, row.Reason)).ToArray())
                    .Select(x => new { rank = x.Rank, status = x.Status, reason = x.Reason }).ToArray()
            }).ToArray();
        var ranks = rows.SelectMany(row => row.Ranks.Count > 0 ? row.Ranks :
            Ranks.Select(rank => new TeacherNonRegularSalaryRankResult(rank, row.Status, row.Reason))).ToArray();
        var businessTransformations = rows
            .Where(row => row.Original.SourceSha256 == TvedbSourceSha256 && row.Status != "rejected")
            .SelectMany(row => Enumerable.Range(0, 4).SelectMany(index =>
                new[] { (Column: 6 + index * 2, Field: "AVG_SALARY", Rank: Ranks[index]),
                        (Column: 7 + index * 2, Field: "AVG_RATIO", Rank: Ranks[index]) }
                    .Where(item => decimal.TryParse(row.Original.OriginalCells[item.Column],
                        NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) && value == 0)
                    .Select(item => new { sourceRowNumber = row.Original.OriginalRowNumber,
                        rank = item.Rank, field = item.Field,
                        sourceValue = row.Original.OriginalCells[item.Column], targetValue = "無" })))
            .ToArray();
        var payload = new Dictionary<string, object?>
        {
            ["success"] = transactionStatus is "committed" or "preview",
            ["source"] = rows.FirstOrDefault()?.Original.SourceSha256 == TvedbSourceSha256 ? "TVEDB" : "HEDB",
            ["year"] = 114,
            ["transactionStatus"] = transactionStatus,
            ["totals"] = new { originalRows = rows.Count, written = ranks.Count(x => x.Status == "written"),
                ready = ranks.Count(x => x.Status == "ready"), ignored = ranks.Count(x => x.Status == "ignored"),
                rejected = ranks.Count(x => x.Status == "rejected"),
                rolledBack = ranks.Count(x => x.Status == "rolled_back"),
                valueDifferences = ranks.Count(x => x.Reason.Contains("字串差異", StringComparison.Ordinal)) },
            ["businessTransformations"] = businessTransformations,
            ["issues"] = issues
        };
        if (includePreviewRows)
            payload["previewRows"] = rows.Where(row => row.Status == "ready")
                .SelectMany(row => row.Targets.Select(target => new
                {
                    sourceRowNumber = target.OriginalRowNumber,
                    NON_REGULAR_AVG_SALARY_SERIAL_KEY = 1,
                    YEAR = 114,
                    DATA_SOURCE = target.DataSource,
                    UNIVERSITY_KEY = target.UniversityKey,
                    OFFICIAL_POST = "Out",
                    TEACHER_KIND = target.TeacherKind,
                    CONTRACT_RANK = target.ContractRank,
                    AVG_SALARY = target.AvgSalary,
                    AVG_RATIO = target.AvgRatio,
                    HAVE_DATA = "Y",
                    ACTIVE = "N",
                    TRX_USER_KEY = "Robot",
                    TRX_USER_SERIAL_KEY = 1
                })).ToArray();
        return JsonSerializer.Serialize(payload,
            new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    public TeacherNonRegularSalaryBatchResult RunSourceBatch(
        IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows,
        Func<IReadOnlyList<TeacherNonRegularSalaryProcessRow>,
            IReadOnlyList<TeacherNonRegularSalaryProcessRow>> commit)
    {
        try { return new(0, "committed", commit(rows)); }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            var planned = error is TeacherNonRegularSalarySqlFaultException fault ? fault.PlannedRows : rows;
            var rolled = planned.Select(row =>
            {
                if (row.Status == "rejected") return row;
                var ranks = row.Ranks.Count > 0 ? row.Ranks : Ranks.Select(rank =>
                    new TeacherNonRegularSalaryRankResult(rank, "written", "")).ToArray();
                var results = ranks.Select(rank => rank.Status == "ignored" ? rank : rank with
                    { Status = "rolled_back", Reason = $"SQL 故障，已回滾：{error.Message}" }).ToArray();
                return row with { Status = results.Any(x => x.Status == "rolled_back") ? "rolled_back" : "ignored",
                    Reason = results.Any(x => x.Status == "rolled_back")
                        ? $"SQL 故障，已回滾：{error.Message}" : row.Reason,
                    Ranks = results };
            }).ToArray();
            return new(2, "rolled_back", rolled);
        }
    }

    public void ValidatePreparedNaturalKeys(IReadOnlyList<TeacherNonRegularSalaryProcessRow> rows)
    {
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var target in rows.Where(x => x.Status == "ready").SelectMany(x => x.Targets))
        {
            var key = NaturalKey(target);
            if (seen.TryGetValue(key, out var prior))
                throw new InvalidDataException($"教10來源第 {prior} 與 {target.OriginalRowNumber} 列對應同一正式自然鍵。");
            seen.Add(key, target.OriginalRowNumber);
        }
    }

    private static string NaturalKey(TeacherNonRegularSalaryTargetRow row)
        => string.Join('\u001f', "114", row.DataSource, row.UniversityKey, "Out", row.TeacherKind, row.ContractRank);

    private static string? FormatSalary(string text, string dataSource)
    {
        if (dataSource == "HEDB" && text == "無") return "無";
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var number) || number < 0 || string.IsNullOrWhiteSpace(text)) return null;
        if (dataSource == "TVEDB" && number == 0) return "無";
        var rounded = decimal.Round(number, 0, MidpointRounding.AwayFromZero);
        var value = rounded.ToString("#,0", CultureInfo.InvariantCulture);
        return value.Length <= 10 ? value : null;
    }

    private static string? FormatRatio(string text, string dataSource, string salaryText)
    {
        if (dataSource == "HEDB" && text == "無" && salaryText == "無") return "無";
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var number) || number < 0 || string.IsNullOrWhiteSpace(text)) return null;
        if (dataSource == "TVEDB" && number == 0) return "無";
        var value = decimal.Round(number, 2, MidpointRounding.AwayFromZero)
            .ToString("0.##", CultureInfo.InvariantCulture);
        return value.Length <= 10 ? value : null;
    }
}
