using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
namespace IPWeb.Ulist.ReviewDatabaseTests;

internal sealed record ReviewProxyRequest(string Path,byte[] Body);
internal sealed record ReviewProxyReply(int Status,byte[] Body,string? RetryAfter=null);
// No upstream connection exists: every CONNECT terminates in this synthetic TLS server.
internal sealed class ReviewHttpsProxy : IAsyncDisposable
{
    private readonly TcpListener listener=new(IPAddress.Loopback,0);
    private readonly CancellationTokenSource stop=new();
    private readonly List<Task> sessions=[];
    private readonly X509Certificate2 certificate;
    private readonly Task accept;
    internal ConcurrentQueue<ReviewProxyRequest> Requests {get;}=new();
    internal string RootCertificate {get;}
    internal string Address=>"http://127.0.0.1:"+((IPEndPoint)listener.LocalEndpoint).Port;
    internal Func<ReviewProxyRequest,CancellationToken,Task<ReviewProxyReply>> Reply {get;set;}=(r,_)=>Task.FromResult(Success(r));
    internal ReviewHttpsProxy(string directory)
    {
        using var rootKey=RSA.Create(2048);var ca=new CertificateRequest("CN=Ulist synthetic test root",rootKey,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        ca.CertificateExtensions.Add(new X509BasicConstraintsExtension(true,false,0,true));
        ca.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign,true));
        using var root=ca.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1),DateTimeOffset.UtcNow.AddDays(1));
        RootCertificate=Path.Combine(directory,"synthetic-root.pem");File.WriteAllText(RootCertificate,root.ExportCertificatePem());
        using var key=RSA.Create(2048);var request=new CertificateRequest("CN=api.openai.com",key,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false,false,0,true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature|X509KeyUsageFlags.KeyEncipherment,true));
        request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection{new("1.3.6.1.5.5.7.3.1")},true));
        var san=new SubjectAlternativeNameBuilder();san.AddDnsName("api.openai.com");request.CertificateExtensions.Add(san.Build());
        using var leaf=request.Create(root,DateTimeOffset.UtcNow.AddHours(-1),DateTimeOffset.UtcNow.AddHours(1),RandomNumberGenerator.GetBytes(16));
        certificate=leaf.CopyWithPrivateKey(key);listener.Start();accept=Accept();
    }
    private async Task Accept()
    {
        try{while(!stop.IsCancellationRequested)sessions.Add(Serve(await listener.AcceptTcpClientAsync(stop.Token)));}
        catch(Exception e) when(e is OperationCanceledException or SocketException or ObjectDisposedException) { }
    }
    private static async Task<string[]> Headers(Stream stream,CancellationToken ct)
    {
        using var bytes=new MemoryStream();var one=new byte[1];var tail="";
        while(!tail.EndsWith("\r\n\r\n",StringComparison.Ordinal))
        {
            if(await stream.ReadAsync(one,ct)==0)throw new IOException("SyntheticConnectionClosed");
            bytes.WriteByte(one[0]);tail=(tail+(char)one[0]);if(tail.Length>4)tail=tail[^4..];
            if(bytes.Length>32768)throw new InvalidDataException("SyntheticHeadersTooLong");
        }
        return Encoding.ASCII.GetString(bytes.ToArray()).Split("\r\n",StringSplitOptions.RemoveEmptyEntries);
    }
    private async Task Serve(TcpClient tcp)
    {
        using(tcp)
        try
        {
            var network=tcp.GetStream();var connect=await Headers(network,stop.Token);
            Assert.Equal("CONNECT api.openai.com:443 HTTP/1.1",connect[0]);
            await network.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 Connection Established\r\n\r\n"),stop.Token);
            await using var tls=new SslStream(network,false);
            await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=certificate},stop.Token);
            var headers=await Headers(tls,stop.Token);Assert.Contains("Authorization: Bearer synthetic-test-key",headers);
            var line=headers[0].Split(' ');Assert.Equal("POST",line[0]);Assert.Contains(line[1],new[]{"/v1/decisions","/v1/responses"});
            var length=int.Parse(headers.Single(x=>x.StartsWith("Content-Length:",StringComparison.OrdinalIgnoreCase)).Split(':')[1],CultureInfo.InvariantCulture);
            Assert.InRange(length,1,1048576);var body=new byte[length];await tls.ReadExactlyAsync(body,stop.Token);
            Assert.DoesNotContain("合成姓名",Encoding.UTF8.GetString(body));Assert.DoesNotContain("same-teacher",Encoding.UTF8.GetString(body));
            var incoming=new ReviewProxyRequest(line[1],body);Requests.Enqueue(incoming);
            var reply=await Reply(incoming,stop.Token);
            var response=$"HTTP/1.1 {reply.Status} Synthetic\r\nContent-Type: application/json\r\nContent-Length: {reply.Body.Length}\r\nConnection: close\r\nx-request-id: synthetic-id\r\n";
            if(reply.RetryAfter is not null)response+="Retry-After: "+reply.RetryAfter+"\r\n";
            await tls.WriteAsync(Encoding.ASCII.GetBytes(response+"\r\n"),stop.Token);await tls.WriteAsync(reply.Body,stop.Token);await tls.FlushAsync(stop.Token);
        }
        catch(Exception e) when(e is IOException or AuthenticationException or OperationCanceledException) { }
    }
    internal static ReviewProxyReply Success(ReviewProxyRequest incoming)
    {
        using var doc=JsonDocument.Parse(incoming.Body);var request=doc.RootElement;
        if(incoming.Path=="/v1/decisions")
        {
            var question=request.GetProperty("questions")[0];var options=question.GetProperty("choices").EnumerateArray().Select(x=>x.GetProperty("value").GetString()!).ToArray();
            return new(200,JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=question.GetProperty("name").GetString(),type="choice",choice="A",confidence=.9,
                probabilities=options.Select(x=>new{value=x,probability=x=="A"?1d:0d}).ToArray()}},usage=new{input_tokens=10,output_tokens=5}}));
        }
        using var input=JsonDocument.Parse(request.GetProperty("input")[0].GetProperty("content").GetString()!);
        var text=JsonSerializer.Serialize(new{remark="專長內容明確",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote=input.RootElement.GetProperty("current_expertise").GetString()}}});
        return new(200,JsonSerializer.SerializeToUtf8Bytes(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}},usage=new{input_tokens=10,output_tokens=5}}));
    }
    public async ValueTask DisposeAsync()
    {
        await stop.CancelAsync();listener.Stop();await accept;await Task.WhenAll(sessions);certificate.Dispose();stop.Dispose();
    }
}
