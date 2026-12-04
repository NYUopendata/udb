using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using IPWeb.Ulist.Application.ExpertiseReview;
[assembly: InternalsVisibleTo("IPWeb.Ulist.UnitTests")]
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class ReviewHttpTransport : IReviewTransport, IDisposable
{
    private readonly HttpClient client;
    private readonly string apiKey;
    internal ReviewHttpTransport(HttpMessageHandler handler,string apiKey)
    {
        ValidateKey(apiKey);this.apiKey=apiKey;
        client=new(handler,true){Timeout=Timeout.InfiniteTimeSpan};
    }
    internal static SocketsHttpHandler CreateHandler()=>new(){AllowAutoRedirect=false,UseCookies=false};
    public static ReviewHttpTransport Create(string apiKey)
    {
        ValidateKey(apiKey);return new(CreateHandler(),apiKey);
    }
    private static void ValidateKey(string key)
    {
        if(string.IsNullOrWhiteSpace(key)||key.Any(c=>char.IsWhiteSpace(c)||char.IsControl(c)))
            throw new ArgumentException("ExpertiseReview.ApiKeyInvalid");
    }
    public async Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken cancellationToken=default)
    {
        if(!Enum.IsDefined(stage)||body.IsEmpty||timeoutSeconds is <1 or >600)throw new ArgumentException("ExpertiseReview.HttpRequestInvalid");
        var watch=Stopwatch.StartNew();
        if(cancellationToken.IsCancellationRequested)return new([],new(ReviewHttpOutcome.NotSent,watch.ElapsedMilliseconds,ErrorCode:"CancelledBeforeSend",CompletedAt:DateTimeOffset.UtcNow));
        using var request=new HttpRequestMessage(HttpMethod.Post,"https://api.openai.com/v1/"+(stage==ReviewStage.Decision?"decisions":"responses"))
            {Content=new ByteArrayContent(body.ToArray()),Version=HttpVersion.Version11,VersionPolicy=HttpVersionPolicy.RequestVersionExact};
        request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",apiKey);
        request.Headers.ConnectionClose=true;
        request.Content.Headers.ContentType=new MediaTypeHeaderValue("application/json");
        using var budget=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);budget.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        using var bytes=new MemoryStream();int? status=null;string? requestId=null,retryAfter=null;
        ReviewHttpExchange Result(ReviewHttpOutcome outcome,string? error=null)=>new(bytes.ToArray(),new(outcome,watch.ElapsedMilliseconds,status,requestId,retryAfter,error,DateTimeOffset.UtcNow));
        try
        {
            using var response=await client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,budget.Token);
            status=(int)response.StatusCode;
            requestId=Header(response,"x-request-id");retryAfter=Header(response,"Retry-After");
            await using var stream=await response.Content.ReadAsStreamAsync(budget.Token);
            await stream.CopyToAsync(bytes,budget.Token);
            return Result(ReviewHttpOutcome.Received);
        }
        catch(OperationCanceledException){return Result(ReviewHttpOutcome.Unknown,cancellationToken.IsCancellationRequested?"Cancelled":"Timeout");}
        catch(Exception error) when(error is HttpRequestException or IOException)
        {return Result(ReviewHttpOutcome.Unknown,"TransportFailure");}
    }
    private static string? Header(HttpResponseMessage response,string name)
        =>response.Headers.TryGetValues(name,out var values)?string.Join(", ",values):null;
    public void Dispose()=>client.Dispose();
}
