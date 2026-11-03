using System.Net;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>GET只讀回應標頭；每個網址含重新導向共用逾時，憑證照常驗證，不帶入應用程式帳密。</summary>
public sealed class HttpUrlAccessibilityProbe(HttpClient client, TimeSpan? timeout = null, int maxRedirects = 5) : IUrlAccessibilityProbe
{
    public static HttpClient CreateClient(PublicHttpConnection? connection = null)
    {
        var transport = connection ?? new PublicHttpConnection();
        return new(new SocketsHttpHandler
        {
            AllowAutoRedirect = false, UseCookies = false, UseProxy = false,
            ConnectCallback = (context, ct) => transport.ConnectAsync(context.DnsEndPoint, ct)
        }) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
    }

    public async Task<UrlProbeResult> CheckAsync(Uri uri, CancellationToken cancellationToken)
    {
        if (maxRedirects < 0) throw new ArgumentOutOfRangeException(nameof(maxRedirects));
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(timeout ?? TimeSpan.FromSeconds(10));
        var current = uri;
        UrlProbeResult Result(UrlCheckStatus status, int? code = null, string? error = null)
            => new(status, current.AbsoluteUri, code, error, DateTimeOffset.UtcNow);
        try
        {
            for (var redirects = 0; ; redirects++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (HttpWebsiteAddress.Parse(current.AbsoluteUri) is null) return Result(UrlCheckStatus.InvalidUrl);
                using var request = new HttpRequestMessage(HttpMethod.Get, current);
                request.Headers.UserAgent.ParseAdd("Ulist-UrlCheck/1.0");
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, budget.Token);
                var status = (int)response.StatusCode;
                if (response.IsSuccessStatusCode) return Result(UrlCheckStatus.Accessible, status);
                if (response.StatusCode is not (HttpStatusCode.MovedPermanently or HttpStatusCode.Found or HttpStatusCode.SeeOther
                    or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect))
                    return Result(UrlCheckStatus.HttpError, status);
                if (redirects >= maxRedirects) return Result(UrlCheckStatus.RedirectLimit, status);
                var location = response.Headers.Location;
                if (location is null || !Uri.TryCreate(current, location, out var next) || HttpWebsiteAddress.Parse(next.AbsoluteUri) is not { } address)
                    return Result(UrlCheckStatus.InvalidRedirect, status);
                current = address.Uri;
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return Result(UrlCheckStatus.Timeout, error: "RequestTimeout"); }
        catch (HttpRequestException e)
        {
            cancellationToken.ThrowIfCancellationRequested();
            for (Exception? cause = e; cause is not null; cause = cause.InnerException)
                if (cause is HttpDestinationBlockedException) return Result(UrlCheckStatus.DestinationBlocked, error: "HttpDestinationBlocked");
            return Result(UrlCheckStatus.ConnectionError, error: e.HttpRequestError.ToString());
        }
    }
}
