using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.External;

public sealed record NotificationReminderReport(string Code, string Name);
public sealed record NotificationReminderPreviewRequest(int AcademicYear, string UniversityName,
    DateTimeOffset Deadline, bool SignatureUploaded, IReadOnlyList<NotificationReminderReport> Reports,
    IReadOnlyList<string> Recipients, IReadOnlyList<string> Cc);
public enum NotificationReminderPreviewStatus { Success, Rejected, Unavailable }
public sealed record NotificationReminderPreviewResult(NotificationReminderPreviewStatus Status,
    string? TemplateRevision = null, string? Subject = null, string? HtmlBody = null, string? TextBody = null);

// A worker must obtain a dedicated, trusted test account credential before enabling preview.
// The caller's school JWT is never forwarded to Notification.
public interface INotificationBearerSource
{
    Task<string?> ReadAsync(CancellationToken cancellationToken);
}

public sealed class UnconfiguredNotificationBearerSource : INotificationBearerSource
{
    public Task<string?> ReadAsync(CancellationToken cancellationToken) => Task.FromResult<string?>(null);
}

// Preview only: this client cannot send mail. Recipient policy and dispatch remain gated by Q07.
public sealed class NotificationV2PreviewClient(IHttpClientFactory clients,
    IOptions<NotificationApiOptions> options, INotificationBearerSource bearers)
{
    public async Task<NotificationReminderPreviewResult> PreviewAsync(NotificationReminderPreviewRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (options.Value.Mode != "Configured") return new(NotificationReminderPreviewStatus.Unavailable);
        if (request.AcademicYear <= 0 || string.IsNullOrWhiteSpace(request.UniversityName)
            || request.Reports is null || request.Recipients is null || request.Cc is null
            || request.Recipients.Count == 0
            || request.Reports.Any(report => report is null || string.IsNullOrWhiteSpace(report.Code)
                || string.IsNullOrWhiteSpace(report.Name))
            || request.Recipients.Any(string.IsNullOrWhiteSpace)
            || request.Cc.Any(string.IsNullOrWhiteSpace))
            return new(NotificationReminderPreviewStatus.Rejected);

        // Own the complete message before awaiting a credential. No caller-owned list can change the request mid-flight.
        byte[] body;
        try
        {
            body = JsonSerializer.SerializeToUtf8Bytes(new
            {
                type = "OpenDataVerificationReminder",
                recipients = request.Recipients.ToArray(),
                cc = request.Cc.ToArray(),
                payload = new
                {
                    academicYear = request.AcademicYear,
                    universityName = request.UniversityName,
                    deadline = request.Deadline,
                    signatureUploaded = request.SignatureUploaded,
                    reports = request.Reports.Select(ProjectReport).ToArray()
                }
            });
        }
        catch (Exception error) when (error is ArgumentException or NotSupportedException)
        { return new(NotificationReminderPreviewStatus.Rejected); }

        var bearer = await bearers.ReadAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(bearer) || bearer.Any(char.IsWhiteSpace))
            return new(NotificationReminderPreviewStatus.Unavailable);
        var client = clients.CreateClient("NotificationV2");
        if (client.BaseAddress is null) return new(NotificationReminderPreviewStatus.Unavailable);
        using var message = new HttpRequestMessage(HttpMethod.Post, NotificationApiRoutes.Preview(client.BaseAddress));
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        message.Headers.Accept.ParseAdd("application/json");
        message.Content = new ByteArrayContent(body);
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        try
        {
            using var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                return new((int)response.StatusCode is >= 400 and < 500
                    ? NotificationReminderPreviewStatus.Rejected : NotificationReminderPreviewStatus.Unavailable);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return Parse(content);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception error) when (error is HttpRequestException or IOException or OperationCanceledException)
        { return new(NotificationReminderPreviewStatus.Unavailable); }
    }

    private object ProjectReport(NotificationReminderReport report) => new { code = report.Code, name = report.Name };

    private static NotificationReminderPreviewResult Parse(string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || Value(root, "type") != "OpenDataVerificationReminder"
                || Value(root, "templateRevision") is not { Length: > 0 } revision
                || Value(root, "subject") is not { Length: > 0 } subject
                || Value(root, "htmlBody") is not { Length: > 0 } html
                || Value(root, "textBody") is not { Length: > 0 } plain)
                return new(NotificationReminderPreviewStatus.Unavailable);
            return new(NotificationReminderPreviewStatus.Success, revision, subject, html, plain);
        }
        catch (JsonException) { return new(NotificationReminderPreviewStatus.Unavailable); }
    }

    private static string? Value(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
