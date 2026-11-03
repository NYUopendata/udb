using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPrivateInsideSalarySourceRow(
    int OriginalRowNumber,
    string SourceFileSha256,
    string SourceSheet,
    IReadOnlyList<string> OriginalCells,
    IReadOnlyList<string> NormalizedCells);

public sealed record TeacherPrivateInsideSalaryTargetRow(
    int OriginalRowNumber,
    string UniversityId,
    string UniversityKey,
    string ContractRank,
    string AvgSalary,
    string AvgRatio);

public sealed record TeacherPrivateInsideSalaryProcessRow(
    TeacherPrivateInsideSalarySourceRow Original,
    string Status,
    string Reason,
    IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> Targets,
    IReadOnlyList<TeacherPrivateInsideSalaryRankResult>? RankResults = null);

public sealed record TeacherPrivateInsideSalaryRankResult(
    TeacherPrivateInsideSalaryTargetRow Target, string Status, string Reason);

public sealed record TeacherPrivateInsideSalaryWritePlan(
    IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> Rows,
    int Written,
    int Ignored,
    int Rejected,
    int RolledBack);

public sealed record TeacherPrivateInsideSalaryBatchRunResult(
    int ExitCode,
    string TransactionStatus,
    IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> Rows);

public sealed class TeacherPrivateInsideSalaryContractBoundary
{
    public const string ApprovedSourceSha256 = "5b20e2e76c438fa0a54ea6d59bae5f35f8c899154a5c7cf142ebd2d7a2d20b2c";
    public const string ApprovedConfigId = "teacher-private-inside-salary-114-moe-second";
    public static readonly string[] Headers = [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "編制內/外", "教師類別",
        "專任教授平均支給數額", "專任教授與公立學校支給數額相較之比率",
        "專任副教授平均支給數額", "專任副教授與公立學校支給數額相較之比率",
        "專任助理教授平均支給數額", "專任助理教授與公立學校支給數額相較之比率",
        "專任講師平均支給數額", "專任講師與公立學校支給數額相較之比率"
    ];
    public static readonly string[] Ranks = ["PROF", "AP", "Asst Prof", "INSTRUCTOR"];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        IReadOnlyList<string> headers, int sourceStartRow, int rowCount)
    {
        if (!sourceSha256.Equals(ApprovedSourceSha256, StringComparison.OrdinalIgnoreCase)
            || configId != ApprovedConfigId || sourceStartRow != 2 || rowCount != 100
            || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教9平面來源或 manifest 不符合核定契約。");
        return true;
    }

    public IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> ProcessRows(
        IReadOnlyList<TeacherPrivateInsideSalarySourceRow> rows)
    {
        var output = new List<TeacherPrivateInsideSalaryProcessRow>(rows.Count);
        foreach (var row in rows)
        {
            if (row.OriginalRowNumber < 2 || row.NormalizedCells.Count != 15 || row.OriginalCells.Count != 15
                || row.NormalizedCells[0] != "114")
                throw new InvalidDataException($"教9第 {row.OriginalRowNumber} 列來源結構或年度不符。");
            var cells = row.NormalizedCells;
            var errors = new List<string>();
            if (cells[5] != "編制內") errors.Add($"編制內/外原值「{cells[5]}」無效");
            if (cells[6] != "一般教師") errors.Add($"教師類別原值「{cells[6]}」無效");
            if (string.IsNullOrWhiteSpace(cells[3])) errors.Add("學校代碼空白");
            var ranks = new (string Rank, int Salary, int Ratio)[]
            { ("PROF", 7, 8), ("AP", 9, 10), ("Asst Prof", 11, 12), ("INSTRUCTOR", 13, 14) };
            var targets = new List<TeacherPrivateInsideSalaryTargetRow>(4);
            foreach (var (rank, salaryIndex, ratioIndex) in ranks)
            {
                if (!TrySalary(cells[salaryIndex], out var salary))
                    errors.Add($"{Headers[salaryIndex]}原值「{cells[salaryIndex]}」須為非負整數元");
                if (!TryRatio(cells[ratioIndex], out var ratio))
                    errors.Add($"{Headers[ratioIndex]}原值「{cells[ratioIndex]}」須為非負百分點且至多兩位小數");
                if (salary is not null && ratio is not null)
                    targets.Add(new(row.OriginalRowNumber, cells[3], "", rank, salary, ratio));
            }
            output.Add(errors.Count > 0
                ? new(row, "rejected", string.Join("；", errors), [])
                : new(row, "ready", "", targets));
        }
        return output;
    }

    public IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> ResolveSchools(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows,
        Func<string, string?> resolveUniversityKey)
    {
        var output = new List<TeacherPrivateInsideSalaryProcessRow>(rows.Count);
        foreach (var row in rows)
        {
            if (row.Status == "rejected") { output.Add(row); continue; }
            var id = row.Targets[0].UniversityId;
            string? key;
            try { key = resolveUniversityKey(id); }
            catch (InvalidOperationException)
            {
                output.Add(row with { Status = "rejected", Reason = $"學校代碼「{id}」來源主檔不唯一", Targets = [] });
                continue;
            }
            if (string.IsNullOrWhiteSpace(key))
                output.Add(row with { Status = "rejected", Reason = $"學校代碼「{id}」查無唯一來源主檔", Targets = [] });
            else output.Add(row with { Targets = row.Targets.Select(x => x with { UniversityKey = key }).ToArray() });
        }
        return output;
    }

    public TeacherPrivateInsideSalaryWritePlan PlanAgainstExisting(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows,
        IReadOnlyList<TeacherPrivateInsideSalaryTargetRow> existing)
    {
        var byKey = existing.ToDictionary(Key, StringComparer.Ordinal);
        var output = new List<TeacherPrivateInsideSalaryProcessRow>(rows.Count);
        var written = 0;
        var ignored = 0;
        var rejected = 0;
        foreach (var row in rows)
        {
            if (row.Status == "rejected") { output.Add(row); rejected += 4; continue; }
            var rankResults = new List<TeacherPrivateInsideSalaryRankResult>();
            foreach (var target in row.Targets)
            {
                if (byKey.TryGetValue(Key(target), out var prior))
                {
                    ignored++;
                    var differences = new List<string>();
                    if (prior.AvgSalary != target.AvgSalary) differences.Add("金額");
                    if (prior.AvgRatio != target.AvgRatio) differences.Add("比率");
                    rankResults.Add(new(target, "ignored", differences.Count == 0
                        ? "自然鍵已存在，忽略" : $"自然鍵已存在，保留既存值；{string.Join("、", differences)}字串差異"));
                }
                else { written++; rankResults.Add(new(target, "written", "")); }
            }
            var status = rankResults.All(x => x.Status == "ignored") ? "ignored"
                : rankResults.All(x => x.Status == "written") ? "written" : "partial";
            output.Add(row with { Status = status,
                Reason = string.Join("；", rankResults.Where(x => x.Reason.Length > 0).Select(x => x.Reason).Distinct()),
                RankResults = rankResults });
        }
        return new(output, written, ignored, rejected, 0);
    }

    public void ValidatePreparedNaturalKeys(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows)
    {
        var seen = new Dictionary<string, TeacherPrivateInsideSalaryTargetRow>(StringComparer.Ordinal);
        foreach (var target in rows.Where(x => x.Status != "rejected").SelectMany(x => x.Targets))
        {
            var key = Key(target);
            if (seen.TryGetValue(key, out var prior))
                throw new InvalidDataException($"教9來源第 {prior.OriginalRowNumber} 與 {target.OriginalRowNumber} 列對應同一正式自然鍵。");
            seen.Add(key, target);
        }
    }

    public string ProjectResultJson(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows, string transactionStatus)
    {
        var issues = rows.Where(x => x.Status is "ignored" or "rejected" or "partial" or "rolled_back")
            .OrderBy(x => x.Original.OriginalRowNumber)
            .Select(row => new
            {
                sourceFileSha256 = row.Original.SourceFileSha256,
                sourceSheet = row.Original.SourceSheet,
                sourceRowNumber = row.Original.OriginalRowNumber,
                originalValues = Headers.Zip(row.Original.OriginalCells,
                    (header, value) => (header, value)).ToDictionary(x => x.header, x => x.value),
                status = row.Status,
                reason = row.Reason,
                ranks = row.Status == "rejected"
                    ? Ranks.Select(rank => new { rank, status = "rejected", reason = row.Reason }).ToArray()
                    : (row.RankResults ?? row.Targets.Select(t => new TeacherPrivateInsideSalaryRankResult(
                        t, row.Status, row.Reason)).ToArray())
                        .Select(r => new { rank = r.Target.ContractRank, status = r.Status, reason = r.Reason }).ToArray()
            }).ToArray();
        var results = rows.SelectMany(row => row.RankResults ?? row.Targets.Select(t =>
            new TeacherPrivateInsideSalaryRankResult(t, row.Status, row.Reason)).ToArray()).ToArray();
        return JsonSerializer.Serialize(new
        {
            source = "MOE", year = 114, transactionStatus,
            totals = new
            {
                originalRows = rows.Count,
                ready = results.Count(x => x.Status == "ready"),
                written = results.Count(x => x.Status == "written"),
                ignored = results.Count(x => x.Status == "ignored"),
                rejected = rows.Count(x => x.Status == "rejected") * 4,
                rolledBack = results.Count(x => x.Status == "rolled_back"),
                valueDifferences = results.Count(x => x.Reason.Contains("字串差異", StringComparison.Ordinal))
            },
            issues
        }, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    private static string Key(TeacherPrivateInsideSalaryTargetRow row)
        => string.Join('\u001f', "114", "MOE", row.UniversityKey, "In", "Normal", row.ContractRank);

    private static bool TrySalary(string text, out string? value)
    {
        value = null;
        if (!Regex.IsMatch(text, @"^(0|[1-9]\d*)$")
            || !long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            || number < 0) return false;
        var formatted = number.ToString("#,0", CultureInfo.InvariantCulture);
        if (formatted.Length > 10) return false;
        value = formatted;
        return true;
    }

    private static bool TryRatio(string text, out string? value)
    {
        value = null;
        if (text.Length > 10 || !Regex.IsMatch(text, @"^(0|[1-9]\d*)(\.\d{2})?$")
            || !decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number)
            || number < 0) return false;
        value = text;
        return true;
    }
}

public sealed class TeacherPrivateInsideSalarySqlFaultException(
    string message, IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> plannedRows,
    Exception innerException) : Exception(message, innerException)
{
    public IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> PlannedRows { get; } = plannedRows;
}

public sealed class TeacherPrivateInsideSalaryBatchBoundary
{
    public TeacherPrivateInsideSalaryBatchRunResult Run(
        IReadOnlyList<TeacherPrivateInsideSalaryProcessRow> rows,
        Func<IReadOnlyList<TeacherPrivateInsideSalaryProcessRow>,
            IReadOnlyList<TeacherPrivateInsideSalaryProcessRow>> commit)
    {
        try { return new(0, "committed", commit(rows)); }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            var planned = error is TeacherPrivateInsideSalarySqlFaultException fault ? fault.PlannedRows : rows;
            var rolled = planned.Select(row =>
            {
                if (row.Status == "rejected") return row;
                var ranks = (row.RankResults ?? row.Targets.Select(t =>
                    new TeacherPrivateInsideSalaryRankResult(t, "written", "")).ToArray())
                    .Select(x => x.Status == "ignored" ? x : x with
                    { Status = "rolled_back", Reason = $"SQL 故障，已回滾：{error.Message}" }).ToArray();
                return row with
                {
                    Status = ranks.Any(x => x.Status == "rolled_back") ? "rolled_back" : "ignored",
                    Reason = ranks.Any(x => x.Status == "rolled_back") ? $"SQL 故障，已回滾：{error.Message}" : row.Reason,
                    RankResults = ranks
                };
            }).ToArray();
            return new(2, "rolled_back", rolled);
        }
    }
}
