using System.Text.RegularExpressions;

namespace IPWeb.Ulist.Domain.Rules;

/// <summary>拒絕原式涵蓋的編碼片段及核定補齊的完整HTML編碼；不解碼或改寫原文。</summary>
public static partial class HtmlEncodingMustBeAbsent
{
    // Preserve the supplied fragment expression; the second alternative covers
    // complete named, decimal and hexadecimal references, including uppercase.
    [GeneratedRegex(@"(?<!&)(?:\b(?:[a-z]{2,8}\d{0,2})|#[0-9a-f]+);|&(?:[A-Za-z][A-Za-z0-9]*|#[0-9]+|#[xX][0-9A-Fa-f]+);",
        RegexOptions.CultureInvariant, 1000)]
    private static partial Regex EncodingPattern();

    public static RuleResult Apply(string? value)
    {
        if (string.IsNullOrEmpty(value)) return new(RuleOutcome.Passed);
        try
        {
            return EncodingPattern().IsMatch(value)
                ? new(RuleOutcome.Violated, new RuleIssue("UL-R26", "html-encoding", "ERROR_HTML", "欄位含HTML編碼，請修正原始資料"))
                : new(RuleOutcome.Passed);
        }
        catch (RegexMatchTimeoutException)
        {
            return new(RuleOutcome.Indeterminate, new RuleIssue("UL-R26", "html-encoding-timeout", "ERROR_HTML",
                "HTML編碼檢查逾時，無法確認欄位有效"));
        }
    }
}
