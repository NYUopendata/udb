using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IP.Verification.Application.Reminders;

// Classifies one Notification v2 response. This does not authorize or perform a send.
public sealed record NotificationV2SubmissionResult(
    ReminderDeliveryState State,
    string? ErrorCode = null,
    Guid? ProviderRequestId = null,
    string? MessageId = null,
    string? TraceId = null,
    DateTimeOffset? SubmittedAt = null)
{
    public static NotificationV2SubmissionResult FromResponse(int? statusCode, string? body)
    {
        if (statusCode is null || string.IsNullOrWhiteSpace(body))
            return Unknown("PROVIDER_RESULT_UNAVAILABLE");

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return Unknown("INVALID_PROVIDER_RESPONSE");

            if (statusCode == 200)
            {
                if (ReadString(root, "status") != "submitted"
                    || ReadString(root, "type") != "OpenDataVerificationReminder"
                    || !Guid.TryParse(ReadString(root, "requestId"), out var requestId)
                    || requestId == Guid.Empty
                    || ReadString(root, "messageId") is not { Length: > 0 and <= 320 } acceptedMessageId
                    || ReadString(root, "submittedAt") is not { } timestamp
                    || !HasExplicitOffset(timestamp)
                    || !DateTimeOffset.TryParse(timestamp, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var submittedAt))
                    return Unknown("INVALID_PROVIDER_RESPONSE");

                return new(ReminderDeliveryState.Accepted, ProviderRequestId: requestId,
                    MessageId: acceptedMessageId, SubmittedAt: submittedAt);
            }

            if (statusCode is < 400 or > 599
                || ReadString(root, "code") is not { Length: > 0 } code
                || ReadString(root, "traceId") is not { Length: > 0 } traceId
                || !root.TryGetProperty("status", out var responseStatus)
                || responseStatus.ValueKind != JsonValueKind.Number
                || !responseStatus.TryGetInt32(out var declaredStatus)
                || declaredStatus != statusCode)
                return Unknown("INVALID_PROVIDER_RESPONSE");

            var messageId = ReadString(root, "messageId");
            if (messageId is { Length: 0 or > 320 })
                return Unknown("INVALID_PROVIDER_RESPONSE");

            return ReadString(root, "submissionState") switch
            {
                "notAttempted" => new(ReminderDeliveryState.Failed, code, TraceId: traceId),
                "unknown" => new(ReminderDeliveryState.Unknown, code,
                    MessageId: messageId, TraceId: traceId),
                _ => Unknown("INVALID_PROVIDER_RESPONSE")
            };
        }
        catch (JsonException)
        {
            return Unknown("INVALID_PROVIDER_RESPONSE");
        }
    }

    private static NotificationV2SubmissionResult Unknown(string code)
        => new(ReminderDeliveryState.Unknown, code);

    private static string? ReadString(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;

    private static bool HasExplicitOffset(string timestamp)
        => timestamp.EndsWith('Z') || Regex.IsMatch(timestamp, @"[+-]\d{2}:\d{2}$",
            RegexOptions.CultureInvariant);
}
