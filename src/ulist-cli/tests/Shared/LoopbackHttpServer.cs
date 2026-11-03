using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace IPWeb.Ulist.TestSupport;

/// <summary>只在本機接受HTTP測試連線，從不轉送請求至外部網站。</summary>
public sealed class LoopbackHttpServer : IAsyncDisposable
{
    public sealed record Reply(int Status = 200, string? Location = null, int DelayMs = 0, int BodyLength = 0);
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource stop = new();
    private readonly ConcurrentBag<Task> clients = [];
    private readonly Task accepting;
    private readonly Func<string, Reply> respond;
    public ConcurrentQueue<string> Requests { get; } = new();
    public string BaseUrl { get; }
    public LoopbackHttpServer(Func<string, Reply>? respond = null)
    {
        this.respond = respond ?? (line => new(line.StartsWith("CONNECT ", StringComparison.Ordinal) ? 503 : 200));
        listener.Start();
        BaseUrl = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port;
        accepting = AcceptAsync();
    }
    private async Task AcceptAsync()
    {
        try { while (!stop.IsCancellationRequested) clients.Add(ServeAsync(await listener.AcceptTcpClientAsync(stop.Token))); }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (SocketException) when (stop.IsCancellationRequested) { }
    }
    private async Task ServeAsync(TcpClient client)
    {
        using (client)
        try
        {
            using var reader = new StreamReader(client.GetStream(), Encoding.ASCII, leaveOpen: true);
            var line = await reader.ReadLineAsync(stop.Token);
            if (line is null) return;
            while (await reader.ReadLineAsync(stop.Token) is { Length: > 0 }) { }
            Requests.Enqueue(line);
            var reply = respond(line);
            await Task.Delay(reply.DelayMs, stop.Token);
            var headers = $"HTTP/1.1 {reply.Status} Test\r\nConnection: close\r\nContent-Length: {reply.BodyLength}\r\n"
                + (reply.Location is null ? "" : "Location: " + reply.Location + "\r\n") + "\r\n";
            await client.GetStream().WriteAsync(Encoding.ASCII.GetBytes(headers), stop.Token);
            if (reply.BodyLength > 0) await Task.Delay(Timeout.Infinite, stop.Token);
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (IOException) { }
    }
    public async ValueTask DisposeAsync()
    {
        await stop.CancelAsync(); listener.Stop();
        await accepting; await Task.WhenAll(clients);
        stop.Dispose();
    }
}
