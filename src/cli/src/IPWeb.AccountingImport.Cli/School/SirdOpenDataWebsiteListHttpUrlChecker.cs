using System.Diagnostics;
using System.Net;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.Cli.School;

public sealed class SirdOpenDataWebsiteListHttpUrlChecker(HttpMessageHandler? handler = null) : ISirdOpenDataWebsiteListUrlChecker
{
    public IReadOnlyList<SirdOpenDataWebsiteListUrlCheck> Check(IReadOnlyList<SirdOpenDataWebsiteListUrlRequest> requests, SirdOpenDataWebsiteListReportOptions options)
    {
        if (options.TimeoutMilliseconds <= 0 || options.MaxConcurrency is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(options));
        using var client = new HttpClient(handler ?? new HttpClientHandler { AllowAutoRedirect = true, MaxAutomaticRedirections = 10 }, disposeHandler: handler is null) { Timeout = Timeout.InfiniteTimeSpan };
        using var limit = new SemaphoreSlim(options.MaxConcurrency);
        return Task.WhenAll(requests.Select(async request =>
        {
            await limit.WaitAsync().ConfigureAwait(false);
            try { return await CheckOne(client, request, options).ConfigureAwait(false); }
            finally { limit.Release(); }
        })).GetAwaiter().GetResult();
    }

    private static async Task<SirdOpenDataWebsiteListUrlCheck> CheckOne(HttpClient client, SirdOpenDataWebsiteListUrlRequest request, SirdOpenDataWebsiteListReportOptions options)
    {
        var address = request.RawUrl.Trim();
        var started = DateTimeOffset.UtcNow;
        var watch = Stopwatch.StartNew();
        SirdOpenDataWebsiteListUrlCheck Result(string result, string reason, bool problem, int? status = null, string? final = null) => new(request, address, result, status, reason, final, started, watch.ElapsedMilliseconds, problem);
        if (options.SkipUrlChecks) return Result("NotEvaluated", "已明示略過網址連線檢查；尚未確認可達性。", false);
        if (address.Length == 0) return request.Category == "PURCHASE2" ? Result("OptionalBlank", "選填網址空白，未發送請求。", false) : Result("Blank", "必填網址空白，未發送請求。", true);
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            return Result("InvalidUrl", "網址必須是完整 HTTP 或 HTTPS 位址，未自動修補。", true);
        using var timeout = new CancellationTokenSource(options.TimeoutMilliseconds);
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, uri);
            using var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
            var code = (int)response.StatusCode;
            var reason = response.IsSuccessStatusCode ? "HTTP 請求成功。" : code == 403 ? "HTTP 403：本次請求遭拒絕，不能據此判定網站不存在。" : $"HTTP {code}：收到非成功回應。";
            return Result(response.IsSuccessStatusCode ? "Success" : "HttpError", reason, !response.IsSuccessStatusCode, code, response.RequestMessage?.RequestUri?.AbsoluteUri ?? uri.AbsoluteUri);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested) { return Result("Timeout", $"超過 {options.TimeoutMilliseconds} 毫秒未完成回應（包含重新導向）。", true); }
        catch (HttpRequestException ex)
        {
            var (code, reason) = ex.HttpRequestError switch
            {
                HttpRequestError.NameResolutionError => ("DnsError", "DNS 名稱解析失敗。"),
                HttpRequestError.SecureConnectionError => ("TlsError", "TLS 憑證或握手失敗。"),
                _ => ("ConnectionError", "連線失敗，無法確認更細原因。")
            };
            return Result(code, reason, true);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { return Result("ConnectionError", "連線失敗，無法確認更細原因。", true); }
    }
}
