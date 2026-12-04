using System.Text;
using System.Globalization;

namespace IPWeb.Ulist.Domain.ExpertiseReview;

public sealed record RemarkEvidence(string Field, string Quote, string? Code = null);
public sealed record RemarkResult(string Status, string Note, bool? CategorySupported, bool NeedsReview,
    IReadOnlyList<RemarkEvidence> Evidence, string Executor = "", string ResponseId = "", double ElapsedSeconds = 0,
    string Timestamp = "");
public sealed record RemarkJob(string JobId, string Code);
public sealed record OptionRemark(string Code, RemarkResult Result);
public sealed record RemarkAggregate(string CaseId, string Status, IReadOnlyList<OptionRemark> Items, string Note,
    bool? CategorySupported, bool NeedsReview, IReadOnlyList<RemarkEvidence> Evidence, string Executor,
    string ResponseId, double ElapsedSeconds, string Timestamp);

public static class ExpertiseRemarkRules
{
    public static RemarkResult Validate(string code, string previous, string current, string note,
        bool supported, bool needsReview, IReadOnlyList<RemarkEvidence> evidence)
    {
        ValidateGeneratedNote(note);
        foreach (var item in evidence)
        {
            var original = item.Field switch { "previous_expertise" => previous, "current_expertise" => current, _ => null };
            if (original is null || IsBlank(item.Quote) || !original.Contains(item.Quote, StringComparison.Ordinal))
                throw new ArgumentException("Responses引用不在原文中，需人工確認。");
        }
        if ((!supported || code == "REVIEW") && !needsReview)
            throw new ArgumentException("Responses備註缺少必要的人工確認標記。");
        if (supported && code is not ("A" or "REVIEW") && !(code == "B" && IsBlank(current))
            && !evidence.Any(e => e.Field == "current_expertise"))
            throw new ArgumentException("Responses支持錯誤類別但未引用今年原文。");
        return new("ok", note, supported, needsReview, evidence.ToArray());
    }

    public static IReadOnlyList<RemarkJob> Plan(string method, string caseId, Classification classification,
        IReadOnlySet<string> allowedCodes)
    {
        if (method is not ("single" or "per-option")) throw new ArgumentException("未知備註方法。");
        if (method == "single" && classification.Codes.Count != 1)
            throw new ArgumentException("single備註方法只接受單一選項，請使用per-option。");
        if (classification.Status != "ok" || classification.Codes.Count == 0
            || classification.Codes.Any(c => c != "REVIEW" && !allowedCodes.Contains(c)))
            throw new ArgumentException("未取得合法分類，不能生成個案備註。");
        return classification.Codes.Select(code => new RemarkJob(method == "single" ? caseId : caseId + "__" + code, code)).ToArray();
    }

    public static RemarkAggregate Aggregate(string caseId, IReadOnlyList<RemarkJob> jobs,
        IReadOnlyDictionary<string, RemarkResult> results)
    {
        var pending = new RemarkResult("pending", "尚未生成備註", null, true, []);
        var items = jobs.Select(j => new OptionRemark(j.Code, results.GetValueOrDefault(j.JobId, pending))).ToArray();
        var status = new[] { "error", "pending", "refusal" }.FirstOrDefault(s => items.Any(i => i.Result.Status == s)) ?? "ok";
        bool? supported = items.Any(i => i.Result.CategorySupported == false) ? false
            : items.All(i => i.Result.CategorySupported == true) ? true : null;
        return new(caseId, status, items, string.Join("\n", items.Select(i => i.Code + "：" + i.Result.Note)), supported,
            items.Any(i => i.Result.NeedsReview), items.SelectMany(i => i.Result.Evidence.Select(e => e with { Code = i.Code })).ToArray(),
            string.Join("；", items.Select(i => i.Result.Executor).Where(x => x.Length > 0).Distinct().Order(StringComparer.Ordinal)),
            string.Join("；", items.Select(i => i.Result.ResponseId).Where(x => x.Length > 0)),
            Math.Round(items.Sum(i => i.Result.ElapsedSeconds), 3, MidpointRounding.ToEven),
            items.Select(i => i.Result.Timestamp).Order(StringComparer.Ordinal).LastOrDefault() ?? "");
    }

    public static string Redact(string? text, string? teacherName, string? teacherSourceId, string? university, string? teacherKey = null)
    {
        var result = text ?? "";
        foreach (var value in new[] { teacherName, teacherSourceId, university, teacherKey })
            if (!string.IsNullOrEmpty(value)) result = result.Replace(value, "[已隱去]", StringComparison.Ordinal);
        return result;
    }

    public static void ValidateGeneratedNote(string note)
    {
        if (note is null || IsBlank(note) || note.EnumerateRunes().Count() > 75)
            throw new ArgumentException("Responses備註須為1至75字。");
        if (note.EnumerateRunes().Any(r => Rune.GetUnicodeCategory(r) is UnicodeCategory.OtherSymbol or UnicodeCategory.ModifierSymbol
            || r.Value is 0x200d or 0x20e3 or 0xfe0f or 0x203c or 0x2049 or 0x2139 or 0x3030 or 0x303d))
            throw new ArgumentException("Responses備註不得含表情符號。");
    }

    public static void ValidateManualCommentCapacity(string text, int utf16Capacity = 200)
    {
        if (utf16Capacity < 1) throw new ArgumentOutOfRangeException(nameof(utf16Capacity));
        if (text.EnumerateRunes().Count() > 200 || text.Length > utf16Capacity)
            throw new ArgumentException("備註超過語意字數或SQL容量，不得截斷。");
    }

    private static bool IsBlank(string text) => text.EnumerateRunes().All(r => Rune.IsWhiteSpace(r) || r.Value is >= 0x1c and <= 0x1f);
}
