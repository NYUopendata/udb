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

    public static ApiErrorEnvelope ConfigurationListUnavailable() => Create(503, "UNAVAILABLE", "CONFIGURATION_LIST_UNAVAILABLE",
        "Configuration lists are not available.", "設定清單服務目前無法使用。");

    public static ApiErrorEnvelope SchoolProgressUnavailable() => Create(503, "UNAVAILABLE", "SCHOOL_PROGRESS_UNAVAILABLE",
        "School progress is not available.", "學校檢核進度服務目前無法使用。");

    public static ApiErrorEnvelope SchoolProgressDataUnavailable() => Create(503, "UNAVAILABLE", "SCHOOL_PROGRESS_DATA_UNAVAILABLE",
        "School progress cannot be verified. Retry later.", "暫時無法確認學校檢核進度，請稍後再試。");

    public static ApiErrorEnvelope ReportCheckUnavailable() => Create(503, "UNAVAILABLE", "REPORT_CHECK_UNAVAILABLE",
        "Report check reads are not available.", "表冊檢核查詢服務目前無法使用。");
    public static ApiErrorEnvelope ReportCheckDataUnavailable() => Create(503, "UNAVAILABLE", "REPORT_CHECK_DATA_UNAVAILABLE",
        "Current report check data cannot be verified. Retry later.", "暫時無法確認目前表冊檢核資料，請稍後再試。");

    public static ApiErrorEnvelope VerificationSummaryUnavailable() => Create(503, "UNAVAILABLE", "VERIFICATION_SUMMARY_UNAVAILABLE",
        "Verification summary reads are not available.", "核章總表查詢服務目前無法使用。");
    public static ApiErrorEnvelope VerificationSummaryDataUnavailable() => Create(503, "UNAVAILABLE", "VERIFICATION_SUMMARY_DATA_UNAVAILABLE",
        "The complete current school summary cannot be verified.", "暫時無法確認全校目前核章總表資料。");
    public static ApiErrorEnvelope ChecksIncomplete() => Create(400, "FAILED_PRECONDITION", "CHECKS_INCOMPLETE",
        "All applicable first-stage checks must be complete before reading the summary.", "須先完成全校第一階段所有適用表冊的檢核，才能取得核章總表。");
    public static ApiErrorEnvelope SignatureNotApplicable() => Create(400, "FAILED_PRECONDITION", "SIGNATURE_NOT_APPLICABLE",
        "The school has no applicable first-stage checks and does not require a signature summary.", "本校沒有適用的第一階段表冊，無需檢核或核章。");

    public static ApiErrorEnvelope SummaryDownloadUnavailable() => Create(503, "UNAVAILABLE", "SUMMARY_DOWNLOAD_UNAVAILABLE",
        "Summary downloads are not configured.", "核章總表下載服務尚未設定。");

    public static ApiErrorEnvelope SignatureUploadUnavailable() => Create(503, "UNAVAILABLE", "SIGNATURE_UPLOAD_UNAVAILABLE",
        "Signature upload is not available. Reconcile using the same request identifier.", "核章上傳目前無法完成，請使用相同請求識別重試確認結果。");
    public static ApiErrorEnvelope SignatureRequestTooLarge() => Create(413, "RESOURCE_EXHAUSTED", "SIGNATURE_REQUEST_TOO_LARGE",
        "The signature HTTP request exceeds the transport limit.", "核章上傳請求超過傳輸容量限制。");
    public static ApiErrorEnvelope SignatureMediaTypeUnsupported() => Create(415, "INVALID_ARGUMENT", "SIGNATURE_MEDIA_TYPE_UNSUPPORTED",
        "Use uncompressed UTF-8 JSON for signature uploads.", "核章上傳請使用未壓縮的 UTF-8 JSON。");
    public static ApiErrorEnvelope SignatureSummaryOutdated() => Create(400, "FAILED_PRECONDITION", "SUMMARY_OUTDATED",
        "The signature requirement or summary has changed. Obtain the current summary.", "核章要求或總表已變更，請重新取得目前核章總表。");
    public static ApiErrorEnvelope SignatureChecksIncomplete() => Create(400, "FAILED_PRECONDITION", "CHECKS_INCOMPLETE",
        "Complete all applicable first-stage checks before uploading the signature group.", "須先完成全校第一階段所有適用表冊的檢核，才能上傳核章檔。");
    public static ApiErrorEnvelope SignatureLocked() => Create(400, "FAILED_PRECONDITION", "SIGNATURE_LOCKED",
        "Signature submission has already ended this school operation.", "本校已完成核章上傳並結束作業。");
    public static ApiErrorEnvelope UnlockUnavailable() => Create(503, "UNAVAILABLE", "UNLOCK_UNAVAILABLE",
        "School unlock creation is not available.", "學校解鎖服務目前無法使用。");
    public static ApiErrorEnvelope UnlockReadUnavailable() => Create(503, "UNAVAILABLE", "UNLOCK_READ_UNAVAILABLE",
        "School unlock reads are not available.", "學校解鎖查詢服務目前無法使用。");
    public static ApiErrorEnvelope UnlockDataUnavailable() => Create(503, "UNAVAILABLE", "UNLOCK_DATA_UNAVAILABLE",
        "The current school unlock facts cannot be verified.", "暫時無法確認學校目前的解鎖資料。");
    public static ApiErrorEnvelope ReminderReadUnavailable() => Create(503, "UNAVAILABLE", "REMINDER_READ_UNAVAILABLE",
        "Reminder reads are not available.", "催辦查詢服務目前無法使用。");
    public static ApiErrorEnvelope ReminderCreateUnavailable() => Create(503, "UNAVAILABLE", "REMINDER_CREATE_UNAVAILABLE",
        "Reminder creation is not available.", "催辦建立服務目前無法使用。");
    public static ApiErrorEnvelope ReminderPolicyPending() => Create(503, "UNAVAILABLE", "REMINDER_POLICY_PENDING",
        "Outstanding reminders await an approved recipient and delivery policy.", "待辦催辦仍待核定收件與派送政策。");
    public static ApiErrorEnvelope ReminderDataUnavailable() => Create(503, "UNAVAILABLE", "REMINDER_DATA_UNAVAILABLE",
        "The reminder request and attempts cannot be verified.", "暫時無法確認催辦與派送紀錄。");
    public static ApiErrorEnvelope UnlockNotSigned() => Create(400, "FAILED_PRECONDITION", "UNLOCK_NOT_SIGNED",
        "Only a currently signed school can be unlocked.", "只有目前已完成核章的學校才能解除鎖定。");
    public static ApiErrorEnvelope SignatureFilesUnavailable() => Create(503, "UNAVAILABLE", "SIGNATURE_FILES_UNAVAILABLE",
        "The complete signature file group could not be saved or read.", "核章檔案整組尚未完成保存或讀回確認。");
    public static ApiErrorEnvelope SignatureFilesInvalid() => Create(500, "DATA_LOSS", "SIGNATURE_FILES_INVALID",
        "The stored signature file group could not be verified.", "核章檔案內容無法通過完整性校驗。");
    public static ApiErrorEnvelope SignatureFileCleanupRequired() => Create(503, "UNAVAILABLE", "SIGNATURE_FILE_CLEANUP_REQUIRED",
        "Signature storage requires reconciliation before completion.", "核章儲存需要先完成對帳處理。");
    public static ApiErrorEnvelope SignatureDataUnavailable() => Create(503, "UNAVAILABLE", "SIGNATURE_DATA_UNAVAILABLE",
        "The signature submission facts could not be verified.", "暫時無法確認核章提交資料。");
    public static ApiErrorEnvelope SignatureAttachmentDeletionUnavailable() => Create(503, "UNAVAILABLE", "SIGNATURE_ATTACHMENT_DELETION_UNAVAILABLE",
        "Signature attachment deletion is not available.", "核章附件刪除服務目前無法使用。");
    public static ApiErrorEnvelope SignatureAttachmentNotCurrent() => Create(400, "FAILED_PRECONDITION", "SIGNATURE_ATTACHMENT_NOT_CURRENT",
        "Only an attachment in the current signature group can be deleted.", "只能刪除目前核章檔案組中的附件。");
    public static ApiErrorEnvelope SummaryDocumentUnavailable() => Create(503, "UNAVAILABLE", "SUMMARY_DOCUMENT_UNAVAILABLE",
        "The summary document provider is not available.", "核章總表文件來源目前無法使用。");
    public static ApiErrorEnvelope SummaryDocumentInvalid() => Create(503, "UNAVAILABLE", "SUMMARY_DOCUMENT_INVALID",
        "The supplied summary document could not be verified.", "核章總表文件的內容或版本無法驗證。");
    public static ApiErrorEnvelope SummaryOutdated() => Create(400, "FAILED_PRECONDITION", "SUMMARY_OUTDATED",
        "The summary document definition has changed. Request a current document.", "核章總表的版面或內容來源版本已變更，請重新取得目前文件。");

    public static ApiErrorEnvelope CheckResponseHistoryUnavailable() => Create(503, "UNAVAILABLE", "CHECK_RESPONSE_HISTORY_UNAVAILABLE",
        "Check response history reads are not available.", "表冊回報歷史查詢服務目前無法使用。");
    public static ApiErrorEnvelope CheckResponseHistoryDataUnavailable() => Create(503, "UNAVAILABLE", "CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE",
        "Check response history cannot be verified. Retry later.", "暫時無法確認表冊回報歷史資料，請稍後再試。");

    public static ApiErrorEnvelope BatchExecutionUnavailable() => Create(503, "UNAVAILABLE", "BATCH_EXECUTION_UNAVAILABLE",
        "Batch execution is not configured.", "批次執行服務尚未設定。");
    public static ApiErrorEnvelope BatchOperationListUnavailable() => Create(503, "UNAVAILABLE", "BATCH_OPERATION_LIST_UNAVAILABLE",
        "Batch operation lists are not configured.", "批次作業清單服務尚未設定。");
    public static ApiErrorEnvelope BatchOperationDataUnavailable() => Create(503, "UNAVAILABLE", "BATCH_OPERATION_DATA_UNAVAILABLE",
        "The batch operation journal cannot be verified.", "暫時無法確認批次作業紀錄。");
    public static ApiErrorEnvelope MethodUnimplemented() => Create(501, "UNIMPLEMENTED", "METHOD_UNIMPLEMENTED",
        "This operation method is not implemented.", "此作業方法目前尚未提供。");
    public static ApiErrorEnvelope BatchItemStorageRolledBack() => Create(500, "INTERNAL", "BATCH_ITEM_STORAGE_ROLLED_BACK",
        "The item could not be stored; its transaction was rolled back.", "此筆儲存失敗，其交易已確認回滾。");
    public static ApiErrorEnvelope BatchOperationFailed() => Create(500, "INTERNAL", "BATCH_OPERATION_FAILED",
        "The batch operation stopped. Confirmed item results are retained.", "批次作業已停止，已確認的逐筆結果仍保留。");
    public static ApiErrorEnvelope BatchOperationUnavailable() => Create(503, "UNAVAILABLE", "BATCH_OPERATION_UNAVAILABLE",
        "The batch operation could not finish. Confirmed item results are retained.", "批次作業無法繼續完成，已確認的逐筆結果仍保留。");
    public static ApiErrorEnvelope BatchOperationCorrupt() => Create(500, "DATA_LOSS", "BATCH_OPERATION_JOURNAL_CORRUPT",
        "The batch operation stopped because its journal could not be verified.", "批次作業因紀錄無法驗證而停止。");

    public static ApiErrorEnvelope ConfigExists() => Create(409, "ALREADY_EXISTS", "REPORT_CONFIG_EXISTS",
        "The report configuration already exists.", "此期別的表冊設定已存在。");
    public static ApiErrorEnvelope CatalogNotFound() => Create(404, "NOT_FOUND", "CATALOG_REFERENCE_NOT_FOUND",
        "The referenced period or report was not found in the catalog.", "目錄中找不到指定期別或表冊。");
    public static ApiErrorEnvelope CatalogUnavailable() => Create(503, "UNAVAILABLE", "CATALOG_UNAVAILABLE",
        "The verification catalog is not available.", "暫時無法查核期別與表冊目錄。");
    public static ApiErrorEnvelope CatalogIneligible() => Create(400, "FAILED_PRECONDITION", "CATALOG_NOT_ELIGIBLE",
        "The period or report is not eligible for this stage.", "指定期別或表冊目前不適用此階段。");
    public static ApiErrorEnvelope StageExists() => Create(409, "ALREADY_EXISTS", "STAGE_EXISTS",
        "The stage policy already exists.", "此期別的階段期程已存在。");
    public static ApiErrorEnvelope StageMissing() => Create(400, "FAILED_PRECONDITION", "STAGE_NOT_CONFIGURED",
        "The stage policy must be configured first.", "此階段尚未設定作業期程。");
    public static ApiErrorEnvelope PeriodClosed() => Create(400, "FAILED_PRECONDITION", "PERIOD_CLOSED",
        "The operation period has ended.", "作業期程已結束。");
    public static ApiErrorEnvelope PeriodNotOpen() => Create(400, "FAILED_PRECONDITION", "PERIOD_NOT_OPEN",
        "The operation period has not started.", "作業期程尚未開始。");
    public static ApiErrorEnvelope DataRevisionChanged() => Create(400, "FAILED_PRECONDITION", "DATA_REVISION_CHANGED",
        "The report data version has changed. Review the current data before responding.", "表冊資料版本已變更，請確認目前資料後重新檢核。");
    public static ApiErrorEnvelope CheckLocked() => Create(400, "FAILED_PRECONDITION", "CHECK_LOCKED",
        "This check cannot currently be changed after signature submission.", "完成核章上傳後，目前無法修改此表冊。");
    public static ApiErrorEnvelope CheckNotCompleted() => Create(400, "FAILED_PRECONDITION", "CHECK_NOT_COMPLETED",
        "Only a completed current check can be withdrawn.", "只有目前已完成檢核的表冊才能撤回。");
    public static ApiErrorEnvelope UnboundChecks() => Create(400, "FAILED_PRECONDITION", "UNBOUND_CHECKS",
        "Existing checks require configuration reconciliation before creation.", "既有檢核與設定尚未完成對帳，無法直接建立。");

    public static ApiErrorEnvelope InitialAssignmentUnavailable() => Create(503, "UNAVAILABLE", "INITIAL_ASSIGNMENT_UNAVAILABLE",
        "Initial school assignments are not available.", "初始學校適用集合服務目前無法使用。");
    public static ApiErrorEnvelope InitialAssignmentSourceUnavailable() => Create(503, "UNAVAILABLE", "INITIAL_ASSIGNMENT_SOURCE_UNAVAILABLE",
        "The complete initial assignment source cannot be verified.", "暫時無法確認完整學校名單與適用表冊來源。");
    public static ApiErrorEnvelope InitialAssignmentsExist() => Create(409, "ALREADY_EXISTS", "INITIAL_ASSIGNMENTS_EXIST",
        "Existing assignment facts prevent initialization.", "此期別已有檢核資料，無法重新初始化。");
    public static ApiErrorEnvelope InitialAssignmentConfigurationChanged() => Create(409, "ABORTED", "INITIAL_ASSIGNMENT_CONFIG_CHANGED",
        "The initial assignment configuration has changed. Retry with a fresh source.", "來源與目前表冊設定不一致，請更新來源後重新操作。");
    public static ApiErrorEnvelope InitialAssignmentSourceExpired() => Create(409, "ABORTED", "INITIAL_ASSIGNMENT_SOURCE_EXPIRED",
        "The initialization source expired before commit. Retry with a fresh source.", "初始化來源已超過有效時間，請重新操作以取得新來源。");

    public static ApiErrorEnvelope ApplicabilityChangeUnavailable() => Create(503, "UNAVAILABLE", "APPLICABILITY_CHANGE_UNAVAILABLE",
        "School applicability changes are not configured.", "學校適用表冊調整服務尚未設定。");
    public static ApiErrorEnvelope ApplicabilitySourceUnavailable() => Create(503, "UNAVAILABLE", "APPLICABILITY_SOURCE_UNAVAILABLE",
        "The complete school applicability source cannot be verified.", "暫時無法確認學校完整適用表冊來源。");
    public static ApiErrorEnvelope ApplicabilityConfigurationChanged() => Create(409, "ABORTED", "APPLICABILITY_CONFIG_CHANGED",
        "The report configuration changed. Read current data before retrying.", "表冊設定已變更，請重新讀取後操作。");
    public static ApiErrorEnvelope ApplicabilitySourceExpired() => Create(409, "ABORTED", "APPLICABILITY_SOURCE_EXPIRED",
        "The applicability source expired before commit.", "適用表冊來源已逾有效時間，請重新操作。");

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
