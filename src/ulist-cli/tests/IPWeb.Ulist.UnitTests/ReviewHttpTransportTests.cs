using System.Net;
using System.Text;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewHttpTransportTests
{
    private sealed class Handler(Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {Interlocked.Increment(ref Calls);return send(request,ct);}
    }
    [Theory]
    [InlineData(ReviewStage.Decision,"decisions")]
    [InlineData(ReviewStage.Remarks,"responses")]
    public async Task PostsExactBodyToFixedEndpointWithPerRequestAuthentication(ReviewStage stage,string path)
    {
        byte[] body=Encoding.UTF8.GetBytes("{\"input\":\"合成\"}");
        var handler=new Handler(async(request,ct)=>
        {
            Assert.Equal(HttpMethod.Post,request.Method);Assert.Equal("https://api.openai.com/v1/"+path,request.RequestUri!.AbsoluteUri);
            Assert.Equal("Bearer",request.Headers.Authorization!.Scheme);Assert.Equal("synthetic-key",request.Headers.Authorization.Parameter);
            Assert.Equal("application/json",request.Content!.Headers.ContentType!.MediaType);
            Assert.Equal(body,await request.Content.ReadAsByteArrayAsync(ct));
            return new(HttpStatusCode.OK){Content=new ByteArrayContent([0xff,123,34])};
        });
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        var result=await transport.SendAsync(stage,body,5);
        Assert.Equal(1,handler.Calls);Assert.Equal(ReviewHttpOutcome.Received,result.Metadata.Outcome);
        Assert.Equal(200,result.Metadata.HttpStatus);Assert.Equal(new byte[]{0xff,123,34},result.Body);
        Assert.Null(result.Metadata.ErrorCode);Assert.Null(result.Metadata.ProviderRequestId);
    }
    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(429)]
    [InlineData(500)]
    [InlineData(503)]
    public async Task AllHttpStatusesKeepRawBodyAndHeadersWithoutRetry(int status)
    {
        var raw=Encoding.UTF8.GetBytes("{\"usage\":{\"input_tokens\":12},\"private\":\"synthetic-data\"");
        var handler=new Handler((_,_)=>
        {
            var response=new HttpResponseMessage((HttpStatusCode)status){Content=new ByteArrayContent(raw)};
            response.Headers.TryAddWithoutValidation("x-request-id","request-test");response.Headers.TryAddWithoutValidation("Retry-After","Wed, 04 Nov 2026 00:00:00 GMT");
            return Task.FromResult(response);
        });
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        var result=await transport.SendAsync(ReviewStage.Decision,new byte[]{123,125},5);
        Assert.Equal(1,handler.Calls);Assert.Equal(raw,result.Body);Assert.Equal(status,result.Metadata.HttpStatus);
        Assert.Equal("request-test",result.Metadata.ProviderRequestId);Assert.Equal("Wed, 04 Nov 2026 00:00:00 GMT",result.Metadata.RetryAfter);
        Assert.Equal(ReviewHttpOutcome.Received,result.Metadata.Outcome);Assert.True(result.Metadata.ElapsedMs>=0);
    }
    [Fact]
    public async Task CancellationBeforeSendIsProvablyNotSent()
    {
        using var cancel=new CancellationTokenSource();cancel.Cancel();
        var handler=new Handler((_,_)=>throw new InvalidOperationException("MustNotSend"));
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        var result=await transport.SendAsync(ReviewStage.Decision,new byte[]{123,125},5,cancel.Token);
        Assert.Equal(0,handler.Calls);Assert.Equal(ReviewHttpOutcome.NotSent,result.Metadata.Outcome);
        Assert.Equal("CancelledBeforeSend",result.Metadata.ErrorCode);Assert.Empty(result.Body);Assert.Null(result.Metadata.HttpStatus);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CancellationOrTimeoutAfterDispatchIsUnknownAndNeverRetried(bool callerCancel)
    {
        using var cancel=new CancellationTokenSource();var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler=new Handler(async(_,ct)=>{entered.SetResult();await Task.Delay(Timeout.Infinite,ct);throw new InvalidOperationException("Unreachable");});
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        var pending=transport.SendAsync(ReviewStage.Remarks,new byte[]{123,125},callerCancel?5:1,cancel.Token);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));if(callerCancel)cancel.Cancel();
        var result=await pending.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(1,handler.Calls);Assert.Equal(ReviewHttpOutcome.Unknown,result.Metadata.Outcome);
        Assert.Equal(callerCancel?"Cancelled":"Timeout",result.Metadata.ErrorCode);Assert.Null(result.Metadata.HttpStatus);
        if(!callerCancel)Assert.InRange(result.Metadata.ElapsedMs,900,5000);
    }
    [Fact]
    public async Task NetworkExceptionDoesNotEchoSecretsOrAssumeNoCharge()
    {
        var handler=new Handler((_,_)=>throw new HttpRequestException("synthetic-key private-original"));
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        var result=await transport.SendAsync(ReviewStage.Decision,new byte[]{123,125},5);
        Assert.Equal(1,handler.Calls);Assert.Equal(ReviewHttpOutcome.Unknown,result.Metadata.Outcome);
        Assert.Equal("TransportFailure",result.Metadata.ErrorCode);Assert.DoesNotContain("synthetic",result.Metadata.ToString());
    }
    [Theory]
    [InlineData(0)]
    [InlineData(601)]
    public async Task InvalidTimeoutDoesNotDispatch(int seconds)
    {
        var handler=new Handler((_,_)=>throw new InvalidOperationException("MustNotSend"));using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        await Assert.ThrowsAsync<ArgumentException>(()=>transport.SendAsync(ReviewStage.Decision,new byte[]{123,125},seconds));Assert.Equal(0,handler.Calls);
    }
    [Fact]
    public void ProductionHandlerDisablesRedirectsAndCookiesWithoutWeakeningTls()
    {
        using var handler=ReviewHttpTransport.CreateHandler();Assert.False(handler.AllowAutoRedirect);Assert.False(handler.UseCookies);
        Assert.Null(handler.SslOptions.RemoteCertificateValidationCallback);Assert.Null(handler.Credentials);
    }
    [Theory]
    [InlineData("")]
    [InlineData(" synthetic-key")]
    [InlineData("synthetic-key\r\nInjected:value")]
    public void InvalidCredentialFailsWithoutEcho(string key)
        =>Assert.Equal("ExpertiseReview.ApiKeyInvalid",Assert.Throws<ArgumentException>(()=>ReviewHttpTransport.Create(key)).Message);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InvalidStageOrEmptyBodyCannotDispatch(bool invalidStage)
    {
        var handler=new Handler((_,_)=>throw new InvalidOperationException("MustNotSend"));using var transport=new ReviewHttpTransport(handler,"synthetic-key");
        await Assert.ThrowsAsync<ArgumentException>(()=>transport.SendAsync(invalidStage?(ReviewStage)99:ReviewStage.Decision,invalidStage?new byte[]{123,125}:Array.Empty<byte>(),5));
        Assert.Equal(0,handler.Calls);
    }
    [Fact]
    public async Task CallerBufferMutationAfterDispatchDoesNotChangeSentBody()
    {
        var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var proceed=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler=new Handler(async(request,ct)=>
        {
            entered.SetResult();await proceed.Task.WaitAsync(ct);
            Assert.Equal(new byte[]{123,125},await request.Content!.ReadAsByteArrayAsync(ct));
            return new(HttpStatusCode.OK){Content=new ByteArrayContent([])};
        });
        using var transport=new ReviewHttpTransport(handler,"synthetic-key");byte[] body=[123,125];
        var pending=transport.SendAsync(ReviewStage.Decision,body,5);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));body[0]=1;proceed.SetResult();
        Assert.Equal(ReviewHttpOutcome.Received,(await pending).Metadata.Outcome);Assert.Equal(1,handler.Calls);
    }
}
