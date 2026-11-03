using System.Net;
using System.Net.Sockets;

namespace IPWeb.Ulist.Infrastructure;

public sealed class HttpDestinationBlockedException() : IOException("HttpDestinationBlocked");

/// <summary>每次建立連線先解析及驗證全部位址，再直接連已驗證IP，避免DNS重綁定。</summary>
public sealed class PublicHttpConnection(
    Func<string, CancellationToken, Task<IPAddress[]>>? resolve = null,
    Func<IPEndPoint, CancellationToken, ValueTask<Stream>>? connect = null)
{
    // 保守排除IANA特殊用途範圍及雲端平台內部服務位址，不將其視為公開網站。
    private static readonly IPNetwork[] Denied = new[]
    {
        "0.0.0.0/8", "10.0.0.0/8", "100.64.0.0/10", "127.0.0.0/8", "169.254.0.0/16", "172.16.0.0/12",
        "192.0.0.0/24", "192.0.2.0/24", "192.88.99.0/24", "192.168.0.0/16", "198.18.0.0/15",
        "198.51.100.0/24", "203.0.113.0/24", "224.0.0.0/4", "240.0.0.0/4", "168.63.129.16/32",
        "2001::/23", "2001:db8::/32", "2002::/16", "3fff::/20"
    }.Select(IPNetwork.Parse).ToArray();
    private static readonly IPNetwork GlobalV6 = IPNetwork.Parse("2000::/3");

    public static bool IsPublic(IPAddress address)
    {
        if (address.AddressFamily == AddressFamily.InterNetworkV6 && address.ScopeId != 0) return false;
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        return (address.AddressFamily == AddressFamily.InterNetwork ||
                address.AddressFamily == AddressFamily.InterNetworkV6 && GlobalV6.Contains(address)) &&
            !Denied.Any(network => network.Contains(address));
    }

    public async ValueTask<Stream> ConnectAsync(DnsEndPoint endpoint, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var host = endpoint.Host.Trim('[', ']');
        var addresses = IPAddress.TryParse(host, out var literal) ? [literal] :
            await (resolve ?? ((name, token) => Dns.GetHostAddressesAsync(name, token)))(host, ct);
        if (addresses.Length == 0) throw new SocketException((int)SocketError.HostNotFound);
        if (addresses.Any(address => !IsPublic(address))) throw new HttpDestinationBlockedException();
        SocketException? last = null;
        foreach (var address in addresses.Distinct())
        {
            ct.ThrowIfCancellationRequested();
            try { return await (connect ?? ConnectSocketAsync)(new IPEndPoint(address, endpoint.Port), ct); }
            catch (SocketException error) { last = error; }
        }
        throw last!;
    }

    private static async ValueTask<Stream> ConnectSocketAsync(IPEndPoint endpoint, CancellationToken ct)
    {
        var socket = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(endpoint, ct);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch { socket.Dispose(); throw; }
    }
}
