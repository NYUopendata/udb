using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;
using System.Net;
using System.Net.Sockets;

namespace IPWeb.Ulist.UnitTests;

public sealed class HttpDestinationSecurityTests
{
    [Theory]
    [InlineData("0.0.0.0")]
    [InlineData("127.0.0.1")]
    [InlineData("127.9.8.7")]
    [InlineData("10.0.0.1")]
    [InlineData("172.16.0.1")]
    [InlineData("192.168.0.1")]
    [InlineData("169.254.169.254")]
    [InlineData("100.100.100.200")]
    [InlineData("168.63.129.16")]
    [InlineData("192.0.2.1")]
    [InlineData("198.18.0.1")]
    [InlineData("224.0.0.1")]
    [InlineData("255.255.255.255")]
    [InlineData("::1")]
    [InlineData("::")]
    [InlineData("fc00::1")]
    [InlineData("fe80::1")]
    [InlineData("ff02::1")]
    [InlineData("::ffff:127.0.0.1")]
    [InlineData("::ffff:192.168.0.1")]
    [InlineData("64:ff9b::7f00:1")]
    [InlineData("2002:7f00:1::1")]
    [InlineData("2001:db8::1")]
    [InlineData("3fff::1")]
    public void NonPublicAndTransitionAddressesAreBlocked(string value) => Assert.False(PublicHttpConnection.IsPublic(IPAddress.Parse(value)));

    [Theory]
    [InlineData("8.8.8.8")]
    [InlineData("140.125.1.1")]
    [InlineData("2606:4700:4700::1111")]
    [InlineData("2001:4860:4860::8888")]
    [InlineData("::ffff:8.8.8.8")]
    public void PublicAddressesAreAllowed(string value) => Assert.True(PublicHttpConnection.IsPublic(IPAddress.Parse(value)));

    [Fact]
    public async Task DefaultTransportNeverRequestsLoopbackService()
    {
        await using var server = new LoopbackHttpServer();
        using var client = HttpUrlAccessibilityProbe.CreateClient();
        var result = await new HttpUrlAccessibilityProbe(client).CheckAsync(new Uri(server.BaseUrl), default);
        Assert.Equal("DestinationBlocked", result.Status.ToString());
        Assert.Empty(server.Requests);
    }

    [Theory]
    [InlineData("http://2130706433/")]
    [InlineData("http://0x7f000001/")]
    [InlineData("http://127.1/")]
    [InlineData("http://[::ffff:127.0.0.1]/")]
    public async Task AlternateLiteralFormsCannotBypassDestinationCheck(string url)
    {
        using var client = HttpUrlAccessibilityProbe.CreateClient();
        var result = await new HttpUrlAccessibilityProbe(client).CheckAsync(new Uri(url), default);
        Assert.Equal("DestinationBlocked", result.Status.ToString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PrivateOrMixedDnsAnswersNeverReachConnector(bool mixed)
    {
        var connects = 0;
        var transport = new PublicHttpConnection((_, _) => Task.FromResult(mixed
            ? new[] { IPAddress.Parse("8.8.8.8"), IPAddress.Loopback } : new[] { IPAddress.Parse("169.254.169.254") }),
            (_, _) => { connects++; return ValueTask.FromResult<Stream>(new MemoryStream()); });
        await Assert.ThrowsAsync<HttpDestinationBlockedException>(async () => await transport.ConnectAsync(new("school.test", 80), default));
        Assert.Equal(0, connects);
    }

    [Fact]
    public async Task ResolvedAddressIsPinnedAndNextConnectionRevalidatesDns()
    {
        var resolutions = 0; var connected = new List<IPAddress>();
        var transport = new PublicHttpConnection((_, _) => Task.FromResult(++resolutions == 1
            ? new[] { IPAddress.Parse("8.8.8.8") } : new[] { IPAddress.Loopback }),
            (endpoint, _) => { connected.Add(endpoint.Address); return ValueTask.FromResult<Stream>(new MemoryStream()); });
        using var stream = await transport.ConnectAsync(new("school.test", 80), default);
        Assert.Equal(IPAddress.Parse("8.8.8.8"), Assert.Single(connected)); Assert.Equal(1, resolutions);
        await Assert.ThrowsAsync<HttpDestinationBlockedException>(async () => await transport.ConnectAsync(new("school.test", 80), default));
        Assert.Single(connected); Assert.Equal(2, resolutions);
    }

    [Theory]
    [InlineData("http://127.0.0.1/private")]
    [InlineData("http://metadata.test/private")]
    public async Task RedirectIsBlockedBeforeAnyRequestToItsPrivateDestination(string location)
    {
        await using var server = new LoopbackHttpServer(_ => new(302, location));
        var connects = 0;
        var transport = new PublicHttpConnection((host, _) => Task.FromResult(new[] { IPAddress.Parse(host == "school.test" ? "8.8.8.8" : "169.254.169.254") }),
            async (endpoint, ct) =>
            {
                Assert.Equal(IPAddress.Parse("8.8.8.8"), endpoint.Address); connects++;
                var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                await socket.ConnectAsync(IPAddress.Loopback, new Uri(server.BaseUrl).Port, ct);
                return new NetworkStream(socket, ownsSocket: true);
            });
        using var client = HttpUrlAccessibilityProbe.CreateClient(transport);
        var result = await new HttpUrlAccessibilityProbe(client).CheckAsync(new Uri("http://school.test/start"), default);
        Assert.Equal("DestinationBlocked", result.Status.ToString());
        Assert.Single(server.Requests); Assert.Equal(1, connects);
    }

    [Theory]
    [InlineData("Server=140.125.1.1;Database=UlistSchemaAcceptance", "http://127.0.0.1:1234")]
    [InlineData("Server=127.0.0.1;Database=production", "http://127.0.0.1:1234")]
    [InlineData("Server=127.0.0.1;Database=UlistSchemaAcceptance", "http://10.0.0.1:1234")]
    public void TestProxyRequiresExplicitIsolatedDatabaseAndLoopbackAddress(string connection, string proxy)
        => Assert.Throws<ArgumentException>(() => ImportHttpClientFactory.Create(connection, proxy));

    [Fact]
    public async Task ExplicitTestProxyOnlyAcceptsSyntheticTestHosts()
    {
        await using var server = new LoopbackHttpServer();
        using var client = ImportHttpClientFactory.Create("Server=127.0.0.1;Database=UlistSchemaAcceptance", server.BaseUrl);
        using var response = await client.GetAsync("http://school.test/ok");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("http://127.0.0.1/private"));
        Assert.Single(server.Requests);
    }
}
