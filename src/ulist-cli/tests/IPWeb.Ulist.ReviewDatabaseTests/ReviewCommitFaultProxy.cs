using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.ReviewDatabaseTests;

public enum ReviewCommitFault { BeforeRequest, AfterResponse, AfterResponseAndReconnectUnavailable }

/// <summary>
/// 沿用 IntegrationTests/CommitFaultProxy.cs 的封包邊界邏輯，改用AI隔離庫marker並檢查額外重連／提交。
/// 僅測試用 loopback TDS 代理：不記錄封包內容，在 TM_COMMIT_XACT 邊界切斷真實 TCP。
/// 測試先驗證容器 marker；只在此測試連線使用 Encrypt=Optional，產品連線設定不變。
/// MS-TDS 2.2.6.9：0x0E，ALL_HEADERS 後 USHORT request=7。
/// </summary>
internal sealed class ReviewCommitFaultProxy : IAsyncDisposable
{
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource stop = new(TimeSpan.FromSeconds(90));
    private readonly List<Task> sessions = [];
    private readonly int targetPort;
    private readonly ReviewCommitFault fault;
    private readonly Task accept;
    private int claimed;
    public string ConnectionString { get; }
    public int CommitRequests { get; private set; }
    public int AcceptedConnections { get; private set; }
    public int DroppedResponseBytes { get; private set; }
    public bool CommitForwarded { get; private set; }
    public bool FaultInjected { get; private set; }

    private ReviewCommitFaultProxy(string direct, ReviewCommitFault fault)
    {
        this.fault = fault;
        var builder = new SqlConnectionStringBuilder(direct);
        if (!builder.DataSource.StartsWith("127.0.0.1,", StringComparison.Ordinal) || builder.InitialCatalog != "UlistExpertiseReviewAcceptance")
            throw new InvalidOperationException("IsolatedContainerRequired");
        targetPort = int.Parse(builder.DataSource.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture);
        listener.Start();
        builder.DataSource = "127.0.0.1," + ((IPEndPoint)listener.LocalEndpoint).Port;
        builder.Encrypt = SqlConnectionEncryptOption.Optional;
        builder.Pooling = false;
        builder.MultipleActiveResultSets = false;
        builder.ConnectRetryCount = 0;
        builder.ConnectTimeout = 3;
        ConnectionString = builder.ConnectionString;
        accept = AcceptAsync();
    }

    public static async Task<ReviewCommitFaultProxy> StartAsync(string direct, ReviewCommitFault fault)
    {
        var verified = await ReviewRunDatabaseTests.ConnectionAsync();
        var expected = new SqlConnectionStringBuilder(verified);
        var requested = new SqlConnectionStringBuilder(direct);
        if (requested.DataSource != expected.DataSource || requested.InitialCatalog != expected.InitialCatalog)
            throw new InvalidOperationException("ContainerTargetMismatch");
        return new(direct, fault);
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (!stop.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(stop.Token);
                AcceptedConnections++;
                sessions.Add(RelayAsync(client));
            }
        }
        catch (Exception e) when (e is OperationCanceledException or SocketException or ObjectDisposedException) { }
    }

    private async Task RelayAsync(TcpClient client)
    {
        using (client)
        using (var server = new TcpClient())
        using (var session = CancellationTokenSource.CreateLinkedTokenSource(stop.Token))
        {
            await server.ConnectAsync(IPAddress.Loopback, targetPort, session.Token);
            var waitingCommit = 0;
            async Task CopyAsync(bool upstream)
            {
                var source = (upstream ? client : server).GetStream();
                var destination = (upstream ? server : client).GetStream();
                while (!session.IsCancellationRequested)
                {
                    var frame = await FrameAsync(source, session.Token);
                    if (frame is null) return;
                    if (upstream && IsCommit(frame))
                    {
                        CommitRequests++;
                        if(Interlocked.CompareExchange(ref claimed,1,0)!=0)throw new InvalidDataException("UnexpectedAdditionalCommit");
                        if (fault == ReviewCommitFault.BeforeRequest) { FaultInjected = true; return; }
                        Volatile.Write(ref waitingCommit, 1);
                        CommitForwarded = true;
                    }
                    if (!upstream && Volatile.Read(ref waitingCommit) == 1)
                    {
                        if (frame[0] != 0x04) throw new InvalidDataException("ExpectedPlaintextCommitResponse");
                        DroppedResponseBytes += frame.Length;
                        if ((frame[1] & 1) != 0)
                        {
                            FaultInjected = true;
                            if (fault == ReviewCommitFault.AfterResponseAndReconnectUnavailable) listener.Stop();
                            return;
                        }
                        continue;
                    }
                    await destination.WriteAsync(frame, session.Token);
                }
            }
            var outgoing = CopyAsync(true);
            var incoming = CopyAsync(false);
            await Task.WhenAny(outgoing, incoming);
            session.Cancel();
            client.Close(); server.Close();
            try { await Task.WhenAll(outgoing, incoming); }
            catch (Exception e) when (e is IOException or SocketException or OperationCanceledException or ObjectDisposedException) { }
        }
    }

    private static bool IsCommit(byte[] frame)
    {
        if (frame[0] != 0x0e) return false;
        // Transaction manager messages here fit one packet; fail rather than inject at a guessed boundary.
        if ((frame[1] & 1) == 0 || frame.Length < 14) throw new InvalidDataException("FragmentedTransactionRequest");
        var headers = BinaryPrimitives.ReadUInt32LittleEndian(frame.AsSpan(8, 4));
        if (headers < 4 || headers > frame.Length - 10) throw new InvalidDataException("InvalidTransactionHeaders");
        return BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(8 + (int)headers, 2)) == 7;
    }

    private static async Task<byte[]?> FrameAsync(NetworkStream stream, CancellationToken ct)
    {
        var prefix = new byte[1];
        if (await stream.ReadAsync(prefix, ct) == 0) return null;
        // Login-only TLS can use raw TLS records as well as TDS-wrapped handshake records.
        var tls = prefix[0] is 0x14 or 0x15 or 0x16 or 0x17;
        var header = new byte[tls ? 5 : 8]; header[0] = prefix[0];
        await stream.ReadExactlyAsync(header.AsMemory(1), ct);
        var length = BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(tls ? 3 : 2, 2)) + (tls ? 5 : 0);
        if (length < header.Length) throw new InvalidDataException("InvalidFrameLength");
        var frame = new byte[length]; header.CopyTo(frame, 0);
        await stream.ReadExactlyAsync(frame.AsMemory(header.Length), ct);
        return frame;
    }

    public void AssertInjected()
    {
        Assert.True(FaultInjected); Assert.Equal(1, CommitRequests); Assert.Equal(1, AcceptedConnections);
        Assert.Equal(fault != ReviewCommitFault.BeforeRequest, CommitForwarded);
        Assert.Equal(fault != ReviewCommitFault.BeforeRequest, DroppedResponseBytes > 0);
    }

    public async ValueTask DisposeAsync()
    {
        stop.Cancel(); listener.Stop();
        await accept;
        await Task.WhenAll(sessions);
        stop.Dispose();
    }
}
