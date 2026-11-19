using IP.Verification.Application.Reminders;

namespace IP.Verification.Api.Tests;

public sealed class NotificationV2SubmissionResultTests
{
    [Fact]
    public void Accepted_submission_keeps_provider_receipt_without_calling_it_delivery()
    {
        var result = NotificationV2SubmissionResult.FromResponse(200, """
            {"requestId":"11111111-1111-4111-8111-111111111111","messageId":"<mail-1@example.invalid>",
             "status":"submitted","type":"OpenDataVerificationReminder","templateRevision":"1.0.0",
             "submittedAt":"2026-11-19T08:00:00Z"}
            """);

        Assert.Equal(ReminderDeliveryState.Accepted, result.State);
        Assert.Equal(Guid.Parse("11111111-1111-4111-8111-111111111111"), result.ProviderRequestId);
        Assert.Equal("<mail-1@example.invalid>", result.MessageId);
        Assert.NotNull(result.SubmittedAt);
    }

    [Fact]
    public void Explicit_not_attempted_failure_can_be_recorded_without_claiming_a_send()
    {
        var result = NotificationV2SubmissionResult.FromResponse(503, """
            {"type":"about:blank","title":"Unavailable","status":503,"code":"mail_type_unavailable",
             "traceId":"trace-1","submissionState":"notAttempted"}
            """);

        Assert.Equal(ReminderDeliveryState.Failed, result.State);
        Assert.Equal("mail_type_unavailable", result.ErrorCode);
        Assert.Equal("trace-1", result.TraceId);
        Assert.Null(result.MessageId);
    }

    [Fact]
    public void Accepted_then_disconnected_or_ambiguous_response_remains_unknown()
    {
        var providerProblem = NotificationV2SubmissionResult.FromResponse(502, """
            {"type":"about:blank","title":"SMTP interrupted","status":502,"code":"smtp_unknown",
             "traceId":"trace-2","submissionState":"unknown","messageId":"<mail-2@example.invalid>"}
            """);
        Assert.Equal(ReminderDeliveryState.Unknown, providerProblem.State);
        Assert.Equal("<mail-2@example.invalid>", providerProblem.MessageId);

        var disconnected = NotificationV2SubmissionResult.FromResponse(null, null);
        Assert.Equal(ReminderDeliveryState.Unknown, disconnected.State);
        Assert.Equal("PROVIDER_RESULT_UNAVAILABLE", disconnected.ErrorCode);

        var malformedSuccess = NotificationV2SubmissionResult.FromResponse(200,
            "{\"status\":\"submitted\",\"type\":\"OpenDataVerificationReminder\"}");
        Assert.Equal(ReminderDeliveryState.Unknown, malformedSuccess.State);
    }
}
