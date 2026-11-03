namespace IPWeb.Ulist.Domain.Rules;

public enum UrlCheckStatus { Accessible, NotProvided, InvalidUrl, HttpError, Timeout, ConnectionError, RedirectLimit, InvalidRedirect, DestinationBlocked }

public static class UrlMustBeReachable
{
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
