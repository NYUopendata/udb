using System.Net;
using System.Text;
using System.Text.Json;
using IP.Verification.Api.External;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Tests;

public sealed class NotificationV2PreviewClientTests
{
    [Fact]
    public async Task Preview_uses_injected_route_and_trusted_test_credential_without_sending()
    {
        using var handler = new RecordingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://mail-test.example.invalid/") };
        var client = Client(http, "synthetic-test-token");
        var request = new NotificationReminderPreviewRequest(115, "測試學校", new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            false, [new("R1", "測試表冊")], ["school@example.invalid"], []);

        var result = await client.PreviewAsync(request);
        using var sent = JsonDocument.Parse(handler.Body!);

        Assert.Equal(NotificationReminderPreviewStatus.Success, result.Status);
        Assert.Equal("test-v1", result.TemplateRevision);
        Assert.Equal("測試提醒", result.Subject);
        Assert.Equal("https://mail-test.example.invalid/api/v2/Mail/preview", handler.Url);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("synthetic-test-token", handler.Bearer);
        Assert.Equal("OpenDataVerificationReminder", sent.RootElement.GetProperty("type").GetString());
        Assert.Equal("school@example.invalid", sent.RootElement.GetProperty("recipients")[0].GetString());
        Assert.Equal("R1", sent.RootElement.GetProperty("payload").GetProperty("reports")[0].GetProperty("code").GetString());
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task Missing_dedicated_credential_does_not_call_notification()
    {
        using var handler = new RecordingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://mail-test.example.invalid/") };
        var result = await Client(http, null).PreviewAsync(Sample());

        Assert.Equal(NotificationReminderPreviewStatus.Unavailable, result.Status);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task Connection_loss_does_not_claim_preview_success()
    {
        using var handler = new RecordingHandler { Disconnect = true };
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://mail-test.example.invalid/") };
        var result = await Client(http, "synthetic-test-token").PreviewAsync(Sample());

        Assert.Equal(NotificationReminderPreviewStatus.Unavailable, result.Status);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task Provider_rejection_is_not_a_successful_preview()
    {
        using var handler = new RecordingHandler { Reject = true };
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://mail-test.example.invalid/") };
        var result = await Client(http, "synthetic-test-token").PreviewAsync(Sample());

        Assert.Equal(NotificationReminderPreviewStatus.Rejected, result.Status);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task Invalid_report_does_not_request_a_credential_or_call_provider()
    {
        using var handler = new RecordingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://mail-test.example.invalid/") };
        var request = Sample() with { Reports = [null!] };
        var result = await Client(http, "synthetic-test-token").PreviewAsync(request);

        Assert.Equal(NotificationReminderPreviewStatus.Rejected, result.Status);
        Assert.Equal(0, handler.Calls);
    }

    private static NotificationReminderPreviewRequest Sample() => new(115, "測試學校",
        new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), false,
        [new("R1", "測試表冊")], ["school@example.invalid"], []);

    private static NotificationV2PreviewClient Client(HttpClient http, string? bearer)
        => new(new SingleClientFactory(http), Options.Create(new NotificationApiOptions
        { Mode = "Configured", BaseUri = "https://mail-test.example.invalid/" }), new TestBearer(bearer));

    private sealed class SingleClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => name == "NotificationV2" ? client
            : throw new InvalidOperationException("Unexpected client name.");
    }

    private sealed class TestBearer(string? value) : INotificationBearerSource
    {
        public Task<string?> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(value);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public bool Disconnect { get; init; }
        public bool Reject { get; init; }
        public string? Url { get; private set; }
        public HttpMethod? Method { get; private set; }
        public string? Bearer { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Url = request.RequestUri?.AbsoluteUri;
            Method = request.Method;
            Bearer = request.Headers.Authorization?.Parameter;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            if (Disconnect) throw new HttpRequestException("Synthetic disconnection.");
            if (Reject) return new(HttpStatusCode.UnprocessableEntity);
            return new(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {"type":"OpenDataVerificationReminder","templateRevision":"test-v1","subject":"測試提醒",
                     "htmlBody":"<p>測試</p>","textBody":"測試","attachments":[]}
                    """, Encoding.UTF8, "application/json")
            };
        }
    }
}
