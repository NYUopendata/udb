using System.Globalization;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherPromotionSourceRow(
    int OriginalRowNumber, string Year, string DataSource, string UniversityId,
    string MoeAuthorize, string PromotionType, string AppliedCount,
    string ProfessorCount, string AssociateCount, string AssistantCount);

public sealed record TeacherPromotionTargetRow(
    int OriginalRowNumber, int Year, string DataSource, string UniversityId,
    string MoeAuthorize, string OriginalPromotionType, string PromotionType,
    string PromotionStatus, string Rank, int Count);

public sealed record TeacherPromotionExistingRow(
    int Year, string DataSource, string UniversityId, string MoeAuthorize,
    string PromotionType, string PromotionStatus, string Rank, int Count);

public sealed record TeacherPromotionWritePlan(
    IReadOnlyList<TeacherPromotionTargetRow> Inserted,
    IReadOnlyList<TeacherPromotionTargetRow> Ignored,
    int IgnoredCountDifferences);

public sealed class TeacherPromotionContractBoundary
{
    public const string ApprovedTechSourceSha256 = "50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152";
    public const string ApprovedHedbSourceSha256 = "06ec22601ee05bb23f21f111c130c2f79009d5a235c1bff1170ea1be9720b63a";
    public const string ApprovedConfigSha256 = "2144cef8912ad4daa8fec5b071106c557a079fa1a79ead79dcffe6c34cfc18ae";
    public static readonly string[] Headers = [
        "學年度", "學校代碼", "學校名稱", "是否為教育部全部授權自審學校",
        "升等方式", "申請升等人數", "升等教授人數", "升等副教授人數", "升等助理教授人數"
    ];

    private static readonly IReadOnlyDictionary<string, string> PromotionCodes =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["專門著作"] = "AcademicWork",
            ["專門著作(學術)"] = "AcademicWork-Academic",
            ["專門著作(教學實踐研究)"] = "AcademicWork-PedagogicalPractice",
            ["教學實踐研究(技術報告)"] = "Pedagogical",
            ["學位論文(文憑送審)"] = "Thesis",
            ["技術研發(技術報告)"] = "AppliedTech",
            ["文藝創作展演(作品及成就)"] = "ArtWork",
            ["體育競賽(作品及成就)"] = "Sports"
        };

    public bool HasExpectedHeaders(IReadOnlyList<string> headers)
        => headers.SequenceEqual(Headers, StringComparer.Ordinal);

    public bool VerifyNormalizedContract(
        string sourceSha256, string configSha256, string configId,
        IReadOnlyList<string> headers, int sourceStartRow, int rowCount)
    {
        var technical = configId == "teacher-promotion-113-tvedb-third"
            && sourceSha256.Equals(ApprovedTechSourceSha256, StringComparison.OrdinalIgnoreCase)
            && rowCount == 167;
        var higher = configId == "teacher-promotion-113-hedb-third"
            && sourceSha256.Equals(ApprovedHedbSourceSha256, StringComparison.OrdinalIgnoreCase)
            && rowCount == 145;
        if (!(technical || higher)
            || !configSha256.Equals(ApprovedConfigSha256, StringComparison.OrdinalIgnoreCase)
            || !HasExpectedHeaders(headers) || sourceStartRow != 2)
            throw new InvalidDataException("教7平面來源或 manifest 與核定契約不符。");
        return true;
    }

    public IReadOnlyList<TeacherPromotionTargetRow> Expand(
        IReadOnlyList<TeacherPromotionSourceRow> rows)
    {
        if (rows.Count == 0) throw new InvalidDataException("教7來源沒有資料列。");
        var result = new List<TeacherPromotionTargetRow>(checked(rows.Count * 4));
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var method = row.PromotionType.Trim();
            if (row.OriginalRowNumber < 2 || !int.TryParse(row.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year <= 0
                || row.DataSource is not ("TVEDB" or "HEDB")
                || row.UniversityId.Length != 4 || string.IsNullOrWhiteSpace(row.UniversityId)
                || row.MoeAuthorize is not ("是" or "否")
                || method.Length == 0
                || !TryCount(row.AppliedCount, out var applied)
                || !TryCount(row.ProfessorCount, out var professor)
                || !TryCount(row.AssociateCount, out var associate)
                || !TryCount(row.AssistantCount, out var assistant))
                throw new InvalidDataException($"教7 {row.DataSource} 來源第 {row.OriginalRowNumber} 列不符合契約。");
            var auth = row.MoeAuthorize == "是" ? "Y" : "N";
            var code = PromotionCodes.GetValueOrDefault(method, "Unknown");
            var sourceKey = string.Join('\u001f', year, row.DataSource, row.UniversityId, auth, code);
            if (!seen.Add(sourceKey))
                throw new InvalidDataException($"教7 {row.DataSource} 來源第 {row.OriginalRowNumber} 列自然鍵碰撞。");
            result.Add(new(row.OriginalRowNumber, year, row.DataSource, row.UniversityId, auth,
                row.PromotionType, code, "A", "-", applied));
            result.Add(new(row.OriginalRowNumber, year, row.DataSource, row.UniversityId, auth,
                row.PromotionType, code, "B", "Prof.", professor));
            result.Add(new(row.OriginalRowNumber, year, row.DataSource, row.UniversityId, auth,
                row.PromotionType, code, "B", "A.P.", associate));
            result.Add(new(row.OriginalRowNumber, year, row.DataSource, row.UniversityId, auth,
                row.PromotionType, code, "B", "Asst.Prof.", assistant));
        }
        return result;
    }

    public TeacherPromotionWritePlan PlanAgainstExisting(
        IReadOnlyList<TeacherPromotionTargetRow> incoming,
        IReadOnlyList<TeacherPromotionExistingRow> existing)
    {
        var byKey = existing.ToDictionary(Key, row => row.Count, StringComparer.Ordinal);
        var inserted = new List<TeacherPromotionTargetRow>();
        var ignored = new List<TeacherPromotionTargetRow>();
        var countDifferences = 0;
        foreach (var row in incoming)
        {
            if (byKey.TryGetValue(Key(row), out var count))
            {
                ignored.Add(row);
                if (count != row.Count) countDifferences++;
            }
            else inserted.Add(row);
        }
        return new(inserted, ignored, countDifferences);
    }

    public void ValidatePreparedNaturalKeys(IReadOnlyList<TeacherPromotionPreparedRow> rows)
    {
        var seen = new Dictionary<string, TeacherPromotionPreparedRow>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var source = row.Source;
            var key = string.Join('\u001f', source.Year, source.DataSource, row.UniversityKey,
                source.MoeAuthorize, source.PromotionType, source.PromotionStatus, source.Rank);
            if (seen.TryGetValue(key, out var first))
                throw new InvalidDataException($"教7 {source.DataSource} 來源第 {source.OriginalRowNumber} 列" +
                    $"（校碼 {source.UniversityId}）與第 {first.Source.OriginalRowNumber} 列" +
                    $"（校碼 {first.Source.UniversityId}）解析到同一學校鍵，自然鍵碰撞。");
            seen.Add(key, row);
        }
    }

    private static bool TryCount(string value, out int result)
        => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out result)
           && result >= 0;

    private static string Key(TeacherPromotionTargetRow row)
        => string.Join('\u001f', row.Year, row.DataSource, row.UniversityId,
            row.MoeAuthorize, row.PromotionType, row.PromotionStatus, row.Rank);

    private static string Key(TeacherPromotionExistingRow row)
        => string.Join('\u001f', row.Year, row.DataSource, row.UniversityId,
            row.MoeAuthorize, row.PromotionType, row.PromotionStatus, row.Rank);
}
