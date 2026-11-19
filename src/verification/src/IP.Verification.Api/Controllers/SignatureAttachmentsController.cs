using System.Text.Json.Serialization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class SignatureAttachmentsController(SignatureAttachmentDeletionRuntime runtime,
    SignatureHistoryRuntime history, ResourceAuthorizer authorizer) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions/{submission}/attachments/{attachment}")]
    [VerificationAccess(VerificationOperation.ReadSignatureAttachment)]
    public async Task<IActionResult> Get(string period, string school, string submission, string attachment,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0 || !Guid.TryParseExact(submission, "N", out var submissionId)
            || submissionId == Guid.Empty || !Guid.TryParseExact(attachment, "N", out var attachmentId)
            || attachmentId == Guid.Empty) return BadRequest(ApiErrors.InvalidRequest());
        if (history.Repository is null) return StatusCode(503, ApiErrors.SignatureUploadUnavailable());
        var name = $"verificationPeriods/{period}/schoolVerifications/{school}";
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(history.OperationTimeout);
        SignatureAttachmentContentResult result;
        try { result = await history.Repository.ReadAttachmentAsync(name, submissionId, attachmentId, timeout.Token); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.SignatureFilesUnavailable()); }
        if (result.Status == SignatureAttachmentContentStatus.Found)
        {
            var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
            var target = VerificationTarget.TryParse(name, out var schoolTarget) ? schoolTarget! :
                throw new InvalidOperationException("Invalid verified school target.");
            AccessDecision currentAccess;
            try { currentAccess = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadSignatureAttachment,
                target, timeout.Token); }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            { return StatusCode(503, ApiErrors.AccessUnavailable()); }
            if (currentAccess.Status == AccessStatus.Unavailable) return StatusCode(503, ApiErrors.AccessUnavailable());
            if (currentAccess.Status != AccessStatus.Allowed) return StatusCode(403, ApiErrors.PermissionDenied());
        }
        return result.Status switch
        {
            SignatureAttachmentContentStatus.Found => File(result.Content!, "application/octet-stream",
                attachmentId.ToString("N") + ".bin"),
            SignatureAttachmentContentStatus.NotFound or SignatureAttachmentContentStatus.Deleted =>
                NotFound(ApiErrors.ResourceNotFound()),
            SignatureAttachmentContentStatus.FilesUnavailable => StatusCode(503, ApiErrors.SignatureFilesUnavailable()),
            SignatureAttachmentContentStatus.IntegrityMismatch => StatusCode(500, ApiErrors.SignatureFilesInvalid()),
            _ => StatusCode(503, ApiErrors.SignatureDataUnavailable())
        };
    }

    [HttpDelete("/v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions/{submission}/attachments/{attachment}")]
    [VerificationAccess(VerificationOperation.DeleteSignatureAttachment)]
    public async Task<IActionResult> Delete(string period, string school, string submission, string attachment,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key != "requestId")
            || !Request.Query.TryGetValue("requestId", out var values) || values.Count != 1
            || values[0] is not { Length: 36 } requestText
            || !Guid.TryParseExact(requestText, "D", out var requestId)
            || requestText[14] != '4' || !"89abAB".Contains(requestText[19])
            || !Guid.TryParseExact(submission, "N", out var submissionId) || submissionId == Guid.Empty
            || !Guid.TryParseExact(attachment, "N", out var attachmentId) || attachmentId == Guid.Empty)
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Repository is null) return StatusCode(503, ApiErrors.SignatureAttachmentDeletionUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var request = new SignatureAttachmentDeletionRequest(
            $"verificationPeriods/{period}/schoolVerifications/{school}", submissionId, attachmentId, requestId);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(runtime.OperationTimeout);
        SignatureAttachmentDeletionResult result;
        try { result = await runtime.Repository.DeleteAsync(actor, request, timeout.Token); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.SignatureAttachmentDeletionUnavailable()); }
        return result.Status switch
        {
            SignatureAttachmentDeletionStatus.Deleted or SignatureAttachmentDeletionStatus.Replayed
                or SignatureAttachmentDeletionStatus.AlreadyDeleted => Ok(SignatureAttachmentDeletionResource.From(result)),
            SignatureAttachmentDeletionStatus.CleanupPending => StatusCode(202, SignatureAttachmentDeletionResource.From(result)),
            SignatureAttachmentDeletionStatus.InvalidRequest or SignatureAttachmentDeletionStatus.RequestIdReused =>
                BadRequest(result.Status == SignatureAttachmentDeletionStatus.RequestIdReused
                    ? ApiErrors.RequestIdReused() : ApiErrors.InvalidRequest()),
            SignatureAttachmentDeletionStatus.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SignatureAttachmentDeletionStatus.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SignatureAttachmentDeletionStatus.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            SignatureAttachmentDeletionStatus.NotCurrent => BadRequest(ApiErrors.SignatureAttachmentNotCurrent()),
            SignatureAttachmentDeletionStatus.PeriodNotOpen => BadRequest(ApiErrors.PeriodNotOpen()),
            SignatureAttachmentDeletionStatus.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            SignatureAttachmentDeletionStatus.DataUnavailable => StatusCode(503, ApiErrors.SignatureDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown signature attachment deletion result.")
        };
    }
}

public sealed record SignatureAttachmentDeletionResource(string Name, string DeletionId, int FileSizeBytes,
    string FileSha256, string State, string ContentState, string DeleteTime,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ContentDeleteTime,
    CheckResponseActorResource Actor)
{
    public static SignatureAttachmentDeletionResource From(SignatureAttachmentDeletionResult result)
    {
        var receipt = result.Receipt ?? throw new InvalidOperationException("Missing deletion receipt.");
        return new(receipt.SchoolName + "/signatureSubmissions/" + receipt.SubmissionId.ToString("N")
            + "/attachments/" + receipt.AttachmentId.ToString("N"), receipt.DeletionId.ToString("N"),
            receipt.FileSizeBytes, receipt.FileSha256, "DELETED",
            receipt.ContentDeletedAt is null ? "PENDING" : "DELETED", StageTimestamp.Format(receipt.RequestedAt),
            receipt.ContentDeletedAt is null ? null : StageTimestamp.Format(receipt.ContentDeletedAt.Value),
            new(receipt.Actor.Issuer, receipt.Actor.Subject.ToString("D"), receipt.Actor.LegacyUserKey));
    }
}
