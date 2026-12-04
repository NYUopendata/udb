namespace IPWeb.Ulist.Domain.Rules;

public enum UrlCheckStatus { Accessible, NotProvided, InvalidUrl, HttpError, Timeout, ConnectionError, RedirectLimit, InvalidRedirect, DestinationBlocked }

public static class UrlMustBeReachable
{
    /// <summary>Recorded when administrative review confirms a URL as broken although the archived check reached it.</summary>
    public const string AdministrativeConfirmedMessage = "網址連結無效，行政覆核確認";

    /// <summary>
    /// Every SBR_IMPORT_ERROR comment that represents a URL-check error (UL-R23 plus administrative confirmation).
    /// These errors are reported only on the three URL sheets; field-format sheets exclude them.
    /// </summary>
    public static IReadOnlyList<string> CheckMessages { get; } = Array.AsReadOnly(Enum.GetValues<UrlCheckStatus>()
        .SelectMany(s => Apply(s).Issues).Select(i => i.Message).Append(AdministrativeConfirmedMessage)
        .Distinct(StringComparer.Ordinal).ToArray());

    public static RuleResult Apply(UrlCheckStatus status) => status switch
    {
        UrlCheckStatus.Accessible => new(RuleOutcome.Passed),
        UrlCheckStatus.NotProvided => new(RuleOutcome.NotApplicable),
        _ => new(RuleOutcome.Violated, new RuleIssue("UL-R23", "url-" + status, "ERROR_WEBSITE", status switch
        {
            UrlCheckStatus.InvalidUrl => "網址須為有效HTTP或HTTPS位址",
            UrlCheckStatus.HttpError => "網址回應非成功HTTP狀態，詳見UrlChecks",
            UrlCheckStatus.Timeout => "網址連線逾時，詳見UrlChecks",
            UrlCheckStatus.ConnectionError => "網址連線失敗，詳見UrlChecks",
            UrlCheckStatus.RedirectLimit => "網址重新導向超過上限，詳見UrlChecks",
            UrlCheckStatus.InvalidRedirect => "網址重新導向位址無效，詳見UrlChecks",
            UrlCheckStatus.DestinationBlocked => "網址目的地非允許的公開網路，未發出該目的地請求，詳見UrlChecks",
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        }))
    };
}
