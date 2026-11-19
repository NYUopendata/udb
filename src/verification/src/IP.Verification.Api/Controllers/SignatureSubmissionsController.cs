using System.Globalization;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class SignatureSubmissionsController(SignatureUploadRuntime runtime,
    SignatureHistoryRuntime history, ResourceAuthorizer authorizer) : ControllerBase
{
    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions")]
    [VerificationAccess(VerificationOperation.ReadSignatureAttachment)]
    public async Task<IActionResult> List(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(x => x is not ("pageSize" or "pageToken"))
            || !Single("pageSize", out var sizeText) || !Single("pageToken", out var token))
            return BadRequest(ApiErrors.InvalidRequest());
        var size = 0;
        if (sizeText is not null && !int.TryParse(sizeText, NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out size)) return BadRequest(ApiErrors.InvalidRequest());
        if (history.ListService is null) return StatusCode(503, ApiErrors.SignatureUploadUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(history.OperationTimeout);
        SignatureHistoryListPage result;
        try { result = await history.ListService.ListAsync(actor,
            new($"verificationPeriods/{period}/schoolVerifications/{school}", size, token ?? ""), timeout.Token); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.SignatureDataUnavailable()); }
        return result.Outcome switch
        {
            SignatureHistoryListOutcome.Success => Ok(new ListSignatureSubmissionsResponse(
                result.Submissions.Select(SignatureSubmissionHistoryResource.From).ToArray(), result.NextPageToken)),
            SignatureHistoryListOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            SignatureHistoryListOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SignatureHistoryListOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SignatureHistoryListOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            SignatureHistoryListOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => StatusCode(503, ApiErrors.SignatureDataUnavailable())
        };
    }

    [HttpGet("/v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions/{submission}")]
    [VerificationAccess(VerificationOperation.ReadSignatureAttachment)]
    public async Task<IActionResult> Get(string period, string school, string submission,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0 || !Guid.TryParseExact(submission, "N", out var id) || id == Guid.Empty)
            return BadRequest(ApiErrors.InvalidRequest());
        if (history.Repository is null) return StatusCode(503, ApiErrors.SignatureUploadUnavailable());
        var name = $"verificationPeriods/{period}/schoolVerifications/{school}";
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(history.OperationTimeout);
        SignatureSubmissionHistoryResult result;
        try { result = await history.Repository.ReadAsync(name, id, timeout.Token); }
        catch (VerificationPersistenceUnavailableException) { return StatusCode(503, ApiErrors.PersistenceUnavailable()); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.SignatureDataUnavailable()); }
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        VerificationTarget.TryParse(name, out var target);
        AccessDecision currentAccess;
        try { currentAccess = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadSignatureAttachment,
            target!, timeout.Token); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.AccessUnavailable()); }
        if (currentAccess.Status == AccessStatus.Unavailable) return StatusCode(503, ApiErrors.AccessUnavailable());
        if (currentAccess.Status != AccessStatus.Allowed) return StatusCode(403, ApiErrors.PermissionDenied());
        return result.Status switch
        {
            SignatureSubmissionHistoryStatus.Found => Ok(SignatureSubmissionHistoryResource.From(result.Submission!)),
            SignatureSubmissionHistoryStatus.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            _ => StatusCode(503, ApiErrors.SignatureDataUnavailable())
        };
    }

    private bool Single(string name, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        if (values.Count != 1) return false;
        value = values[0] ?? "";
        return true;
    }

    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions")]
    [VerificationAccess(VerificationOperation.UploadSignature)]
    [RequestSizeLimit(SignatureUploadJson.MaximumBodyBytes)]
    public async Task<IActionResult> Create(string period, string school, CancellationToken cancellationToken)
    {
        if (Request.Query.Keys.Any(key => key != "requestId")) return BadRequest(ApiErrors.InvalidRequest());
        Guid? requestId = null;
        if (Request.Query.TryGetValue("requestId", out var values))
        {
            if (values.Count != 1 || values[0] is not { Length: 36 } text || !Guid.TryParseExact(text, "D", out var parsed)
                || text[14] != '4' || !"89abAB".Contains(text[19])) return BadRequest(ApiErrors.InvalidRequest());
            requestId = parsed;
        }
        if (runtime.Service is null) return StatusCode(503, ApiErrors.SignatureUploadUnavailable());
        SignatureUploadParseResult parsedBody;
        try { parsedBody = await SignatureUploadJson.ReadAsync(Request, $"verificationPeriods/{period}/schoolVerifications/{school}", requestId, cancellationToken); }
        catch (BadHttpRequestException e) when (e.StatusCode == 413) { return StatusCode(413, ApiErrors.SignatureRequestTooLarge()); }
        if (parsedBody.Failure is { } failure) return failure switch
        {
            SignatureUploadBodyFailure.TooLarge => StatusCode(413, ApiErrors.SignatureRequestTooLarge()),
            SignatureUploadBodyFailure.UnsupportedMediaType => StatusCode(415, ApiErrors.SignatureMediaTypeUnsupported()),
            _ => BadRequest(ApiErrors.InvalidRequest())
        };
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(runtime.OperationTimeout);
        SignatureUploadResult result;
        try { result = await runtime.Service.UploadAsync(actor, parsedBody.Request!, timeout.Token); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(503, ApiErrors.SignatureUploadUnavailable()); }
        return result.Outcome switch
        {
            SignatureUploadOutcome.Success => Ok(SignatureSubmissionResource.From(result)),
            SignatureUploadOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            SignatureUploadOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SignatureUploadOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SignatureUploadOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            SignatureUploadOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            SignatureUploadOutcome.SummaryOutdated => BadRequest(ApiErrors.SignatureSummaryOutdated()),
            SignatureUploadOutcome.ChecksIncomplete => BadRequest(ApiErrors.SignatureChecksIncomplete()),
            SignatureUploadOutcome.SignatureNotApplicable => BadRequest(ApiErrors.SignatureNotApplicable()),
            SignatureUploadOutcome.PeriodNotOpen => BadRequest(ApiErrors.PeriodNotOpen()),
            SignatureUploadOutcome.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            SignatureUploadOutcome.PostUploadPolicyRequired => BadRequest(ApiErrors.SignatureLocked()),
            SignatureUploadOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            SignatureUploadOutcome.FilesUnavailable => StatusCode(503, ApiErrors.SignatureFilesUnavailable()),
            SignatureUploadOutcome.FileIntegrityMismatch or SignatureUploadOutcome.FileConflict => StatusCode(500, ApiErrors.SignatureFilesInvalid()),
            SignatureUploadOutcome.FileCleanupRequired => StatusCode(503, ApiErrors.SignatureFileCleanupRequired()),
            SignatureUploadOutcome.DataUnavailable => StatusCode(503, ApiErrors.SignatureDataUnavailable()),
            _ => throw new InvalidOperationException("Unknown signature upload result.")
        };
    }
}

public sealed record SignatureSubmissionResource(string Name, string SignatureRequirementRevision,
    IReadOnlyList<SignatureAttachmentResource> Files, CheckResponseActorResource Actor, string CreateTime, string State)
{
    public static SignatureSubmissionResource From(SignatureUploadResult result)
    {
        var r = result.Receipt ?? throw new InvalidOperationException("Missing signature receipt.");
        return new(r.Name, r.RequirementRevision.ToString(CultureInfo.InvariantCulture), result.Files!.Select(f =>
            new SignatureAttachmentResource(f.Id.ToString("N"), f.File.DisplayName, f.File.ContentType, f.File.SizeBytes, f.File.Sha256)).ToArray(),
            new(r.Actor.Issuer, r.Actor.Subject.ToString("D"), r.Actor.LegacyUserKey), StageTimestamp.Format(r.CreateTime),
            result.IsCurrent ? "CURRENT" : "SUPERSEDED");
    }
}
public sealed record SignatureAttachmentResource(string AttachmentId, string DisplayName, string ContentType, int SizeBytes, string Sha256);

public sealed record ListSignatureSubmissionsResponse(
    IReadOnlyList<SignatureSubmissionHistoryResource> SignatureSubmissions, string NextPageToken);

public sealed record SignatureSubmissionHistoryResource(string Name, string SignatureRequirementRevision,
    string SummaryEtag, CheckResponseActorResource Actor, string CreateTime, bool IsCurrentPointer,
    IReadOnlyList<SignatureHistoryAttachmentResource> Files)
{
    public static SignatureSubmissionHistoryResource From(SignatureSubmissionHistory value) => new(
        value.Name, value.RequirementRevision.ToString(CultureInfo.InvariantCulture), value.SummaryEtag,
        new(value.Actor.Issuer, value.Actor.Subject.ToString("D"), value.Actor.LegacyUserKey),
        StageTimestamp.Format(value.CreatedAt), value.IsCurrent,
        value.Files.Select(x => new SignatureHistoryAttachmentResource(x.Id.ToString("N"),
            x.DisplayName, x.ContentType, x.SizeBytes, x.Sha256, x.Deleted)).ToArray());
}

public sealed record SignatureHistoryAttachmentResource(string AttachmentId, string DisplayName,
    string ContentType, int SizeBytes, string Sha256, bool Deleted);
