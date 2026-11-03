using System.Net;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>產品連線採公開IP驗證；隔離容器測試另明示只接本機且不轉送的合成HTTP代理。</summary>
public static class ImportHttpClientFactory
{
    public static HttpClient Create(string connectionString, string? testProxy = null)
    {
        if (testProxy is null) return HttpUrlAccessibilityProbe.CreateClient();
        var sql = new SqlConnectionStringBuilder(connectionString);
        var server = sql.DataSource.Split(',')[0];
        if (!IPAddress.TryParse(server, out var sqlAddress) || !IPAddress.IsLoopback(sqlAddress) ||
            sql.InitialCatalog != "UlistSchemaAcceptance" || !Uri.TryCreate(testProxy, UriKind.Absolute, out var proxy) ||
            proxy.Scheme != "http" || proxy.UserInfo.Length != 0 || proxy.AbsolutePath != "/" || proxy.Query.Length != 0 || proxy.Fragment.Length != 0 ||
            !IPAddress.TryParse(proxy.Host, out var address) || !IPAddress.IsLoopback(address))
            throw new ArgumentException("IsolatedHttpTestConfigurationRequired");
        return new(new SyntheticRequestsOnly(new HttpClientHandler
        {
            AllowAutoRedirect = false, UseCookies = false, UseDefaultCredentials = false,
            UseProxy = true, Proxy = new WebProxy(proxy)
        })) { Timeout = Timeout.InfiniteTimeSpan };
    }

    private sealed class SyntheticRequestsOnly(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.RequestUri is not { } uri || !uri.Host.EndsWith(".test", StringComparison.OrdinalIgnoreCase))
                throw new HttpRequestException("SyntheticHttpHostRequired");
            return base.SendAsync(request, ct);
        }
    }
}
