using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class HttpUrlAccessibilityTests
{
    [Theory]
    [InlineData("/ok", UrlCheckStatus.Accessible, 200)]
    [InlineData("/missing", UrlCheckStatus.HttpError, 404)]
    [InlineData("/denied", UrlCheckStatus.HttpError, 403)]
    [InlineData("/redirect", UrlCheckStatus.Accessible, 200)]
    [InlineData("/loop", UrlCheckStatus.RedirectLimit, 302)]
    [InlineData("/invalid", UrlCheckStatus.InvalidRedirect, 302)]
    [InlineData("/headers-only", UrlCheckStatus.Accessible, 200)]
    public async Task RealHttpClassifiesStatusRedirectsAndDoesNotDownloadBody(string path, UrlCheckStatus expected, int code)
    {
        await using var server = new LoopbackHttpServer(line => line.Split(' ')[1] switch
        {
            "/missing" => new(404), "/denied" => new(403), "/redirect" => new(302, "/ok"),
            "/loop" => new(302, "/loop"), "/invalid" => new(302, "file:///etc/passwd"),
            "/headers-only" => new(200, BodyLength: 1_000_000), _ => new()
        });
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false });
        var result = await new HttpUrlAccessibilityProbe(http, TimeSpan.FromSeconds(3), 2)
            .CheckAsync(new Uri(server.BaseUrl + path), default);
        Assert.Equal(expected, result.Status); Assert.Equal(code, result.HttpStatus);
        Assert.All(server.Requests, request => Assert.StartsWith("GET ", request));
        if (path == "/redirect") Assert.Equal(server.BaseUrl + "/ok", result.FinalUrl);
        if (path == "/loop") Assert.Equal(3, server.Requests.Count);
    }
    [Fact]
    public async Task TimeoutIsAnOutcomeButCallerCancellationIsPropagated()
    {
        await using var server = new LoopbackHttpServer(_ => new(DelayMs: 500));
        using var http = new HttpClient(new HttpClientHandler { UseProxy = false });
        var probe = new HttpUrlAccessibilityProbe(http, TimeSpan.FromMilliseconds(100));
        var result = await probe.CheckAsync(new Uri(server.BaseUrl), default);
        Assert.Equal(UrlCheckStatus.Timeout, result.Status);
        using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => probe.CheckAsync(new Uri(server.BaseUrl), cancellation.Token));
    }
    [Fact]
    public async Task ConnectionFailureIsNotReportedAsHttpSuccess()
    {
        var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start(); var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port; listener.Stop();
        using var http = new HttpClient(new HttpClientHandler { UseProxy = false });
        var result = await new HttpUrlAccessibilityProbe(http).CheckAsync(new Uri($"http://127.0.0.1:{port}/"), default);
        Assert.Equal(UrlCheckStatus.ConnectionError, result.Status);
        Assert.Null(result.HttpStatus);
    }
}
