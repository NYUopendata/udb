using System.Globalization;
using System.Text;

namespace IPWeb.Ulist.Domain.ExpertiseReview;

public sealed record LengthCheck(int Version, double ReportingLength, int Limit, bool Exceeded);
public sealed record Classification(
    string Status,
    IReadOnlyList<string> Codes,
    IReadOnlyDictionary<string, double> Probabilities,
    double? Probability,
    double? Confidence,
    string Note,
    bool NeedsReview = false,
    IReadOnlyList<string>? ReviewReasons = null,
    IReadOnlyList<string>? RefusedCodes = null,
    LengthCheck? LengthCheck = null,
    Classification? ModelResult = null,
    string? ClassificationSource = null,
    IReadOnlyDictionary<string, string>? CodeSources = null);
public sealed record PredicateAnswer(string Code, double? Probability, bool Refused = false);

public static class ExpertiseReviewRules
{
    public static LengthCheck CheckLength(string? text)
    {
        var length = 0.0;
        foreach (var rune in (text ?? "").EnumerateRunes())
            length += rune.Value is >= 'A' and <= 'Z' or >= 'a' and <= 'z' ? 0.5 : 1;
        return new(2, length, 35, length > 35);
    }

    public static Classification MergeLength(Classification result, string? currentText)
    {
        var check = CheckLength(currentText);
        var original = result with { LengthCheck = check, ClassificationSource = "decisions" };
        if (!check.Exceeded) return original;
        var codes = result.Codes.Where(c => c is not ("A" or "K")).ToList();
        if (result.Status != "ok" && !codes.Contains("REVIEW")) codes.Add("REVIEW");
        codes.Add("K");
        var probabilities = result.Probabilities.ToDictionary(x => x.Key, x => x.Value);
        if (result.Codes.Count == 1 && result.Probability is double probability)
            probabilities[result.Codes[0]] = probability;
        return original with
        {
            Codes = codes.ToArray(), Probabilities = probabilities,
            Probability = null, Confidence = null, ModelResult = original,
            ClassificationSource = "decisions+local_length_check",
            CodeSources = codes.Distinct().ToDictionary(c => c, c => c == "K" ? "Python" : "Decisions"),
            Note = result.Note + "；Python字數檢核：" + check.ReportingLength.ToString("G", CultureInfo.InvariantCulture)
                + "中文字當量，超過35字（K）。"
        };
    }

    public static void ValidateThreshold(double threshold)
    {
        if (!double.IsFinite(threshold) || threshold <= 0.5 || threshold > 1)
            throw new ArgumentOutOfRangeException(nameof(threshold), "predicate門檻須大於0.5且不超過1。");
    }

    public static Classification EvaluatePredicates(IReadOnlyList<PredicateAnswer> answers, double threshold,
        IReadOnlyDictionary<string, string> standards)
    {
        ValidateThreshold(threshold);
        if (answers.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != answers.Count)
            throw new ArgumentException("重複的predicate類別。", nameof(answers));
        var probabilities = new Dictionary<string, double>(StringComparer.Ordinal);
        var refused = new List<string>();
        foreach (var answer in answers)
        {
            if (answer.Refused) { refused.Add(answer.Code); continue; }
            if (answer.Probability is not double probability || !double.IsFinite(probability) || probability < 0 || probability > 1)
                throw new ArgumentException("機率值格式不合法。", nameof(answers));
            probabilities.Add(answer.Code, probability);
        }
        var low = Math.Round(1 - threshold, 12, MidpointRounding.ToEven);
        var selected = probabilities.Where(x => x.Key is not ("A" or "REVIEW") && x.Value >= threshold).Select(x => x.Key).ToList();
        var uncertain = probabilities.Where(x => x.Key != "A" && x.Value > low && x.Value < threshold).Select(x => x.Key).ToArray();
        var reasons = new List<string>();
        if (refused.Count > 0) reasons.Add("部分類別拒答：" + string.Join("、", refused));
        if (uncertain.Length > 0) reasons.Add("類別機率落於不確定區間：" + string.Join("、", uncertain));
        if (probabilities.GetValueOrDefault("REVIEW") >= threshold) reasons.Add("模型判定需要人工確認");
        if (selected.Count > 0 && probabilities.GetValueOrDefault("A") > low) reasons.Add("無誤與錯誤判定矛盾");
        if (selected.Count == 0 && (probabilities.GetValueOrDefault("A") < threshold || reasons.Count > 0))
        {
            if (reasons.Count == 0) reasons.Add("尚不足以判定無誤");
        }
        if (selected.Count == 0 && reasons.Count == 0) selected.Add("A");
        if (reasons.Count > 0) selected.Add("REVIEW");
        return new("ok", selected.ToArray(), probabilities, null, null,
            string.Join("；", selected.Select(c => c + "：" + standards.GetValueOrDefault(c, ""))),
            reasons.Count > 0, reasons.ToArray(), refused.ToArray());
    }
}
