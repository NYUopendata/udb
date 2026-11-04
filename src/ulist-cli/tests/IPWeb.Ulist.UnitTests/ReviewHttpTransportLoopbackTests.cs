using System.Collections.Concurrent;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewHttpTransportLoopbackTests
{
    private sealed class Server(int status=200,string mode="complete") : IAsyncDisposable
    {
        private readonly TcpListener listener=new(IPAddress.Loopback,0);
        private readonly CancellationTokenSource stop=new();
        private readonly ConcurrentBag<Task> clients=[];
        private readonly X509Certificate2 certificate=Certificate();
        private Task? accepting;
        public ConcurrentQueue<(string Line,bool Auth,byte[] Body)> Requests {get;}=new();
        public TaskCompletionSource PrefixSent {get;}=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
        public byte[] Prefix {get;}=Encoding.UTF8.GetBytes("{\"usage\":{\"input_tokens\":12},");
        public void Start(){listener.Start();accepting=Accept();}
        private static X509Certificate2 Certificate()
        {
            using var rsa=RSA.Create(2048);
            var request=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
            return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddDays(1));
        }
        private async Task Accept()
        {
            try{while(!stop.IsCancellationRequested)clients.Add(Serve(await listener.AcceptTcpClientAsync(stop.Token)));}
            catch(OperationCanceledException) when(stop.IsCancellationRequested){}
            catch(SocketException) when(stop.IsCancellationRequested){}
        }
        private async Task Serve(TcpClient tcp)
        {
            using(tcp)
            await using(var ssl=new SslStream(tcp.GetStream()))
            try
            {
                await ssl.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=certificate},stop.Token);
                using var headerBytes=new MemoryStream();var one=new byte[1];var tail="";
                while(!tail.EndsWith("\r\n\r\n",StringComparison.Ordinal))
                {
                    if(await ssl.ReadAsync(one,stop.Token)==0)return;
                    headerBytes.WriteByte(one[0]);tail=(tail+(char)one[0]);if(tail.Length>4)tail=tail[^4..];
                    if(headerBytes.Length>16384)throw new InvalidDataException("SyntheticHeaderTooLong");
                }
                var lines=Encoding.ASCII.GetString(headerBytes.ToArray()).Split("\r\n",StringSplitOptions.RemoveEmptyEntries);
                var length=int.Parse((lines.FirstOrDefault(x=>x.StartsWith("Content-Length:",StringComparison.OrdinalIgnoreCase))??"Content-Length:0").Split(':')[1],System.Globalization.CultureInfo.InvariantCulture);
                var body=new byte[length];await ssl.ReadExactlyAsync(body,stop.Token);
                var auth=lines.Contains("Authorization: Bearer synthetic-key",StringComparer.Ordinal);
                Requests.Enqueue((lines[0],auth,body));
                if(mode=="drop")return;
                var effectiveStatus=lines[0].Contains(" /v1/trap ",StringComparison.Ordinal)?200:status;
                var declared=Prefix.Length+(mode=="complete"?0:10);
                var headers=$"HTTP/1.1 {effectiveStatus} Synthetic\r\nConnection: close\r\nContent-Length: {declared}\r\nx-request-id: loopback-request\r\nRetry-After: 17\r\n"
                    +(effectiveStatus is >=300 and <400?"Location: https://api.openai.com/v1/trap\r\n":"")+"\r\n";
                await ssl.WriteAsync(Encoding.ASCII.GetBytes(headers),stop.Token);await ssl.WriteAsync(Prefix,stop.Token);await ssl.FlushAsync(stop.Token);
                PrefixSent.TrySetResult();
                if(mode=="stall")await Task.Delay(Timeout.Infinite,stop.Token);
            }
            catch(OperationCanceledException) when(stop.IsCancellationRequested){}
            catch(IOException){}
        }
        public ReviewHttpTransport Transport(TaskCompletionSource? awaitingRemainder=null)
        {
            var handler=ReviewHttpTransport.CreateHandler();handler.UseProxy=false;
            handler.ConnectCallback=async(context,ct)=>
            {
                Assert.Equal("api.openai.com",context.DnsEndPoint.Host);Assert.Equal(443,context.DnsEndPoint.Port);
                var socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
                try{await socket.ConnectAsync(IPAddress.Loopback,Port,ct);return new NetworkStream(socket,true);}
                catch{socket.Dispose();throw;}
            };
            // This certificate override exists only in this synthetic loopback test.
            handler.SslOptions.RemoteCertificateValidationCallback=(_,_,_,_)=>true;
            return new(awaitingRemainder is null?handler:new ObserveBodyHandler(handler,awaitingRemainder),"synthetic-key");
        }
        public async ValueTask DisposeAsync()
        {
            await stop.CancelAsync();listener.Stop();if(accepting is not null)await accepting;
            await Task.WhenAll(clients);certificate.Dispose();stop.Dispose();
        }
    }
    // Observe the next read, after CopyToAsync has written the preceding bytes.
    // Server-side Flush is not evidence that the client has consumed those bytes.
    private sealed class ObserveBodyHandler(HttpMessageHandler inner,TaskCompletionSource awaitingRemainder) : DelegatingHandler(inner)
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            var response=await base.SendAsync(request,ct);var original=response.Content;
            response.Content=new StreamContent(new ObserveBodyStream(await original.ReadAsStreamAsync(ct),awaitingRemainder,original));
            return response;
        }
    }
    private sealed class ObserveBodyStream(Stream inner,TaskCompletionSource awaitingRemainder,HttpContent owner) : Stream
    {
        private bool received;
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken ct=default)
        {
            if(received)awaitingRemainder.TrySetResult();
            var n=await inner.ReadAsync(buffer,ct);received|=n>0;return n;
        }
        public override Task<int> ReadAsync(byte[] buffer,int offset,int count,CancellationToken ct)
            =>ReadAsync(buffer.AsMemory(offset,count),ct).AsTask();
        public override bool CanRead=>true;
        public override bool CanSeek=>false;
        public override bool CanWrite=>false;
        public override long Length=>throw new NotSupportedException();
        public override long Position {get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
        public override int Read(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
        public override void Flush()=>throw new NotSupportedException();
        public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();
        public override void SetLength(long value)=>throw new NotSupportedException();
        public override void Write(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
        protected override void Dispose(bool disposing){if(disposing)owner.Dispose();base.Dispose(disposing);}
    }
    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task RealTlsRedirectNeverDispatchesSecondRequest(int status)
    {
        await using var server=new Server(status);server.Start();using var transport=server.Transport();
        var response=await transport.SendAsync(ReviewStage.Decision,new byte[]{123,125},5);
        Assert.Equal(ReviewHttpOutcome.Received,response.Metadata.Outcome);Assert.Equal(status,response.Metadata.HttpStatus);
        var request=Assert.Single(server.Requests);Assert.Equal("POST /v1/decisions HTTP/1.1",request.Line);Assert.True(request.Auth);
        Assert.Equal(new byte[]{123,125},request.Body);Assert.Equal(server.Prefix,response.Body);
    }
    [Theory]
    [InlineData("drop")]
    [InlineData("partial")]
    public async Task RealTlsDisconnectLeavesUnknownWithoutResendingPost(string mode)
    {
        await using var server=new Server(mode:mode);server.Start();using var transport=server.Transport();
        var result=await transport.SendAsync(ReviewStage.Remarks,new byte[]{123,125},5);
        Assert.Single(server.Requests);Assert.Equal(ReviewHttpOutcome.Unknown,result.Metadata.Outcome);
        Assert.Equal("TransportFailure",result.Metadata.ErrorCode);
        if(mode=="drop"){Assert.Null(result.Metadata.HttpStatus);Assert.Empty(result.Body);}
        else
        {
            Assert.Equal(200,result.Metadata.HttpStatus);Assert.Equal(server.Prefix,result.Body);
            Assert.Equal("loopback-request",result.Metadata.ProviderRequestId);Assert.Equal("17",result.Metadata.RetryAfter);
        }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BodyReadIsCoveredByTimeoutAndCancellationWithPartialBytesRetained(bool cancel)
    {
        var awaitingRemainder=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var server=new Server(mode:"stall");server.Start();using var transport=server.Transport(cancel?awaitingRemainder:null);using var cts=new CancellationTokenSource();
        var pending=transport.SendAsync(ReviewStage.Remarks,new byte[]{123,125},cancel?5:1,cts.Token);
        await server.PrefixSent.Task.WaitAsync(TimeSpan.FromSeconds(5));
        if(cancel){await awaitingRemainder.Task.WaitAsync(TimeSpan.FromSeconds(5));cts.Cancel();}
        var response=await pending.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Single(server.Requests);Assert.Equal(ReviewHttpOutcome.Unknown,response.Metadata.Outcome);
        Assert.Equal(cancel?"Cancelled":"Timeout",response.Metadata.ErrorCode);Assert.Equal(200,response.Metadata.HttpStatus);
        Assert.Equal(server.Prefix,response.Body);Assert.Equal("loopback-request",response.Metadata.ProviderRequestId);
    }
}
