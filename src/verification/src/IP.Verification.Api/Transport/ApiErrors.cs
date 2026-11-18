using System.Text.Json.Serialization;

namespace IP.Verification.Api.Transport;

internal static class ApiErrors
{
    // Logical service identity; independent of environment-specific host names.
    private const string Domain = "verification.udb";

    public static ApiErrorEnvelope Unauthenticated() => Create(401, "UNAUTHENTICATED", "IDENTITY_REQUIRED",
        "A valid identity and active session are required.", "需要有效身分及登入狀態。");

    public static ApiErrorEnvelope PermissionDenied() => Create(403, "PERMISSION_DENIED", "ACCESS_DENIED",
        "The requested operation is not permitted.", "沒有執行此操作的權限。");

    public static ApiErrorEnvelope AccessUnavailable() => Create(503, "UNAVAILABLE", "ACCESS_SOURCE_UNAVAILABLE",
        "Resource authorization is temporarily unavailable.", "暫時無法確認資源權限，請稍後再試。");

    public static ApiErrorEnvelope IdentityUnavailable() => Create(503, "UNAVAILABLE", "IDENTITY_UNAVAILABLE",
        "Identity session verification is temporarily unavailable.", "暫時無法確認登入狀態，請稍後再試。");

    public static ApiErrorEnvelope NotFound() => Create(404, "NOT_FOUND", "ROUTE_NOT_FOUND",
        "The requested API route was not found.", "找不到指定的 API 路由。");

    public static ApiErrorEnvelope ResourceNotFound() => Create(404, "NOT_FOUND", "RESOURCE_NOT_FOUND",
        "The requested resource was not found.", "找不到指定資源。");

    public static ApiErrorEnvelope VersionConflict() => Create(409, "ABORTED", "ETAG_MISMATCH",
        "The resource has changed. Read its current version before retrying.", "資料版本已變更，請重新讀取後再操作。");

    public static ApiErrorEnvelope ConfigClosed() => Create(400, "FAILED_PRECONDITION", "REPORT_CONFIG_CLOSED",
        "The report configuration is already closed.", "此表冊作業已關閉。");

    public static ApiErrorEnvelope RequestIdReused() => Create(400, "INVALID_ARGUMENT", "REQUEST_ID_REUSED",
        "The request identifier was already used with different content.", "相同請求識別已用於不同內容。");

    public static ApiErrorEnvelope PersistenceUnavailable() => Create(503, "UNAVAILABLE", "PERSISTENCE_UNAVAILABLE",
        "Verification persistence is not available.", "檢核資料服務目前無法使用。");

    public static ApiErrorEnvelope InvalidRequest() => Create(400, "INVALID_ARGUMENT", "REQUEST_INVALID",
        "The request could not be parsed or validated.", "請求格式或欄位驗證失敗。",
        new BadRequestDetail([new FieldViolation("request", "Check the request format and required fields.")]));

    public static ApiErrorEnvelope Internal(string requestId) => Create(500, "INTERNAL", "INTERNAL_ERROR",
        "The request could not be completed. Contact support with the request identifier.",
        "系統無法完成請求，請提供追蹤識別以供查詢。", new RequestInfo(requestId));

    private static ApiErrorEnvelope Create(int code, string status, string reason,
        string message, string localized, object? extra = null)
    {
        var details = new List<object>
        {
            new ErrorInfo(reason, Domain), new LocalizedMessage("zh-TW", localized)
        };
        if (extra is not null) details.Add(extra);
        return new(new(code, status, message, details));
    }
}

internal sealed record ApiErrorEnvelope(ApiError Error);
internal sealed record ApiError(int Code, string Status, string Message, IReadOnlyList<object> Details);
internal sealed record ErrorInfo(string Reason, string Domain)
{
    [JsonPropertyName("@type")]
    public string Type => "type.googleapis.com/google.rpc.ErrorInfo";
}
internal sealed record LocalizedMessage(string Locale, string Message)
{
    [JsonPropertyName("@type")]
    public string Type => "type.googleapis.com/google.rpc.LocalizedMessage";
}
internal sealed record RequestInfo(string RequestId)
{
    [JsonPropertyName("@type")]
    public string Type => "type.googleapis.com/google.rpc.RequestInfo";
}
internal sealed record BadRequestDetail(IReadOnlyList<FieldViolation> FieldViolations)
{
    [JsonPropertyName("@type")]
    public string Type => "type.googleapis.com/google.rpc.BadRequest";
}
internal sealed record FieldViolation(string Field, string Description);
