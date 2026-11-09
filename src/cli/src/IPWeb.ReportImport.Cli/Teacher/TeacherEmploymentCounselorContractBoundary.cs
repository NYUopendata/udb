using System.Globalization;
using System.Text.Json;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherEmploymentCounselorSourceRow(
    int OriginalRowNumber, string DataSource, string Year, string Semester,
    string UniversityId, string UniversityName, string ServiceKind, string HaveLicense,
    string Counselor, string EmploymentCounselor,
    string SourceFileSha256 = "", string SourceSheet = "")
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourcePath { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSheet { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSha256 { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? OriginalSourceRowNumber { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? OriginalSourceCells { get; init; }
}


public sealed record TeacherEmploymentCounselorTargetRow(
    int OriginalRowNumber, string DataSource, string PeriodKey, string UniversityKey,
    string ServiceKind, string HaveLicense, int Counselor, int EmploymentCounselor);

public sealed record TeacherEmploymentCounselorProcessRow(
    TeacherEmploymentCounselorSourceRow Original,
    string Status, string 錯誤原因,
    TeacherEmploymentCounselorTargetRow? Target);

public sealed record TeacherEmploymentCounselorWritePlan(
    IReadOnlyList<TeacherEmploymentCounselorProcessRow> Rows,
    int Written, int Ignored, int Rejected, int RolledBack);

public sealed class TeacherEmploymentCounselorContractBoundary
{
    public const string ApprovedTechSourceSha256 = "b5e84d776b92e1a3d877d494daec9e0e5ea493ece8adc37b486f36ff8b2306f6";
    public const string ApprovedHedbSourceSha256 = "eee6aa1b04d2bc9e6cb583115d932fd094b819fb945f37c62a7b212d36988ae8";
    public const string ApprovedConfigSha256 = "25383ac34d18f0d205ce9e8eeeaaf85fba9e5769de4e6f7b98d753afe2533faa";
    public static readonly string[] Headers = [
        "學年度", "學期", "學校代碼", "學校名稱", "專兼任", "是否具有專業證照", "輔導人員數", "就業輔導人員數"
    ];

    public bool HasExpectedHeaders(IReadOnlyList<string> headers)
        => headers.SequenceEqual(Headers, StringComparer.Ordinal);

    public bool VerifyNormalizedContract(string sourceSha256, string configSha256,
        string configId, IReadOnlyList<string> headers, int sourceStartRow, int rowCount)
    {
        var validSource = (configId == "teacher-employment-counselor-113-tvedb-third"
            && sourceSha256.Equals(ApprovedTechSourceSha256, StringComparison.OrdinalIgnoreCase)
            && rowCount == 584)
            || (configId == "teacher-employment-counselor-113-hedb-third"
            && sourceSha256.Equals(ApprovedHedbSourceSha256, StringComparison.OrdinalIgnoreCase)
            && rowCount == 450);
        if (!validSource || !configSha256.Equals(ApprovedConfigSha256, StringComparison.OrdinalIgnoreCase)
            || !HasExpectedHeaders(headers) || sourceStartRow != 2)
            throw new InvalidDataException("教8平面來源或 manifest 與核定契約不符。");
        return true;
    }

    public IReadOnlyList<TeacherEmploymentCounselorProcessRow> ProcessRows(
        IReadOnlyList<TeacherEmploymentCounselorSourceRow> rows, bool currentSource = false)
    {
        var result = new List<TeacherEmploymentCounselorProcessRow>(rows.Count);
        foreach (var row in rows)
        {
            if (row.OriginalRowNumber < 2 || (currentSource ? !CurrentTeacherPeriod.IsValid(row.Year, row.Semester) : row.Year != "113")
                || row.DataSource is not ("TVEDB" or "HEDB")
                || row.UniversityId.Length != 4 || string.IsNullOrWhiteSpace(row.UniversityId)
                || row.Semester is not ("上" or "下" or "1" or "2"))
                throw new InvalidDataException($"教8 {row.DataSource} 第 {row.OriginalRowNumber} 列來源年度、學期或學校代碼不符。");
            var kind = row.ServiceKind switch
            {
                "專任" when row.DataSource == "TVEDB" => "Full",
                "兼任" when row.DataSource == "TVEDB" => "Part",
                "Full" when row.DataSource == "HEDB" => "Full",
                "Part" when row.DataSource == "HEDB" => "Part",
                _ => ""
            };
            var license = row.HaveLicense switch
            {
                "是" when row.DataSource == "TVEDB" => "Y",
                "否" when row.DataSource == "TVEDB" => "N",
                "Y" when row.DataSource == "HEDB" => "Y",
                "N" when row.DataSource == "HEDB" => "N",
                _ => ""
            };
            var warnings = new List<string>();
            string NormalizeCount(string value, string field)
            {
                if (!currentSource || row.DataSource != "HEDB" || int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return value;
                warnings.Add($"{field}原值「{value}」解析失敗，依授權補0");
                return "0";
            }
            var errors = new List<string>();
            if (kind.Length == 0) errors.Add($"專兼任原值「{row.ServiceKind}」無效");
            if (license.Length == 0) errors.Add($"是否具有專業證照原值「{row.HaveLicense}」無效");
            if (!TryCount(NormalizeCount(row.Counselor, "輔導人員數"), out var counselor))
                errors.Add($"輔導人員數原值「{row.Counselor}」須為非負整數");
            if (!TryCount(NormalizeCount(row.EmploymentCounselor, "就業輔導人員數"), out var employment))
                errors.Add($"就業輔導人員數原值「{row.EmploymentCounselor}」須為非負整數");
            if (errors.Count > 0)
            {
                result.Add(new(row, "rejected", string.Join("；", warnings.Concat(errors)), null));
                continue;
            }
            var semester = row.Semester switch { "上" => "1", "下" => "2", _ => row.Semester };
            result.Add(new(row, "ready", string.Join("；", warnings), new(row.OriginalRowNumber, row.DataSource,
                semester, row.UniversityId, kind, license, counselor, employment)));
        }
        return result;
    }

    private static bool TryCount(string text, out int count)
        => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out count)
           && count >= 0 && text.All(c => c is >= '0' and <= '9');

    public void ValidatePreparedNaturalKeys(
        IReadOnlyList<TeacherEmploymentCounselorTargetRow> rows)
    {
        var seen = new Dictionary<string, TeacherEmploymentCounselorTargetRow>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var key = Key(row);
            if (seen.TryGetValue(key, out var prior))
                throw new InvalidDataException($"教8第 {prior.OriginalRowNumber} 與 {row.OriginalRowNumber} 列自然鍵碰撞。");
            seen.Add(key, row);
        }
    }

    public TeacherEmploymentCounselorWritePlan PlanAgainstExisting(
        IReadOnlyList<TeacherEmploymentCounselorProcessRow> incoming,
        IReadOnlyList<TeacherEmploymentCounselorTargetRow> existing)
    {
        var byKey = existing.ToDictionary(Key, StringComparer.Ordinal);
        var rows = new List<TeacherEmploymentCounselorProcessRow>(incoming.Count);
        foreach (var item in incoming)
        {
            if (item.Status == "rejected") { rows.Add(item); continue; }
            var target = item.Target ?? throw new InvalidDataException("教8有效列缺目標資料。");
            if (byKey.TryGetValue(Key(target), out var prior))
            {
                var differences = new List<string>();
                if (prior.Counselor != target.Counselor) differences.Add("輔導人員數");
                if (prior.EmploymentCounselor != target.EmploymentCounselor) differences.Add("就業輔導人員數");
                var reason = "自然鍵已存在，忽略";
                if (differences.Count > 0) reason += $"；{string.Join("、", differences)}不同，保留既存值";
                rows.Add(item with { Status = "ignored", 錯誤原因 = reason });
            }
            else rows.Add(item with { Status = "written", 錯誤原因 = "" });
        }
        return new(rows, rows.Count(x => x.Status == "written"),
            rows.Count(x => x.Status == "ignored"), rows.Count(x => x.Status == "rejected"), 0);
    }

    public string ProjectResultJson(
        IReadOnlyList<TeacherEmploymentCounselorProcessRow> rows,
        string transactionStatus)
    {
        var items = rows.Select(row => new
        {
            source = row.Original.DataSource,
            sourceFileSha256 = row.Original.SourceFileSha256,
            sourceSheet = row.Original.SourceSheet,
            sourceRowNumber = row.Original.OriginalRowNumber,
            originalValues = new Dictionary<string, string>
            {
                ["學年度"] = row.Original.Year,
                ["學期"] = row.Original.Semester,
                ["學校代碼"] = row.Original.UniversityId,
                ["學校名稱"] = row.Original.UniversityName,
                ["專兼任"] = row.Original.ServiceKind,
                ["是否具有專業證照"] = row.Original.HaveLicense,
                ["輔導人員數"] = row.Original.Counselor,
                ["就業輔導人員數"] = row.Original.EmploymentCounselor
            },
            status = row.Status,
            錯誤原因 = row.錯誤原因,
            target = row.Target
        }).ToArray();
        return JsonSerializer.Serialize(new
        {
            schema = "teacher8.process-result.v1",
            transactionStatus,
            sources = items.GroupBy(x => x.source).Select(group => new
            {
                dataSource = group.Key,
                sourceFileSha256 = group.First().sourceFileSha256,
                sourceSheet = group.First().sourceSheet,
                sourceRows = group.Count(),
                ready = group.Count(x => x.status == "ready"),
                written = group.Count(x => x.status == "written"),
                ignored = group.Count(x => x.status == "ignored"),
                rejected = group.Count(x => x.status == "rejected"),
                rolledBack = group.Count(x => x.status == "rolled_back")
            }).ToArray(),
            totals = new
            {
                sourceRows = items.Length,
                ready = items.Count(x => x.status == "ready"),
                written = items.Count(x => x.status == "written"),
                ignored = items.Count(x => x.status == "ignored"),
                rejected = items.Count(x => x.status == "rejected"),
                rolledBack = items.Count(x => x.status == "rolled_back")
            },
            rows = items
        });
    }

    private static string Key(TeacherEmploymentCounselorTargetRow row)
        => string.Join('\u001f', row.DataSource, row.PeriodKey, row.UniversityKey,
            row.ServiceKind, row.HaveLicense);
}
