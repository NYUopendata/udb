using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public sealed record SignatureHistoryListRequest(string Parent, int PageSize = 0, string PageToken = "");
public enum SignatureHistoryListOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable
}
public sealed record SignatureHistoryListPage(SignatureHistoryListOutcome Outcome,
    IReadOnlyList<SignatureSubmissionHistory> Submissions, string NextPageToken = "");

public sealed class SignatureHistoryListService(ResourceAuthorizer authorizer,
    ISignatureSubmissionHistoryRepository repository, IPageTokenCodec tokens,
    ConfigurationListPolicy pagination, TimeProvider clock)
{
    public async Task<SignatureHistoryListPage> ListAsync(VerificationActor actor,
        SignatureHistoryListRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification || request.PageSize < 0
            || request.PageToken is null) return Fail(SignatureHistoryListOutcome.InvalidRequest);
        var access = await Authorize(actor, target, cancellationToken);
        if (access is not null) return Fail(access.Value);
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        size = Math.Min(size, 200);
        var context = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        { purpose = "SignatureSubmissionHistory/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey, request.Parent, size })));
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(SignatureHistoryListOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(SignatureHistoryListOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.Checkpoint is null || cursor.Checkpoint.SchoolName != request.Parent
                || cursor.Checkpoint.AfterSubmissionId == Guid.Empty)
                return Fail(SignatureHistoryListOutcome.InvalidRequest);
        }
        SignatureSubmissionHistoryListResult result;
        try { result = await repository.ListAsync(request.Parent, size, cursor?.Checkpoint, cancellationToken); }
        catch (ArgumentException) { return Fail(SignatureHistoryListOutcome.InvalidRequest); }
        catch (VerificationPersistenceUnavailableException) { return Fail(SignatureHistoryListOutcome.PersistenceUnavailable); }
        var currentAccess = await Authorize(actor, target, cancellationToken);
        if (currentAccess is not null) return Fail(currentAccess.Value);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(SignatureHistoryListOutcome.InvalidRequest);
        if (result.Status == SignatureSubmissionHistoryStatus.NotFound) return Fail(SignatureHistoryListOutcome.NotFound);
        if (result.Status != SignatureSubmissionHistoryStatus.Found || result.Submissions is null
            || result.Submissions.Count > size) return Fail(SignatureHistoryListOutcome.DataUnavailable);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var submission in result.Submissions)
            if (!Valid(submission, request.Parent) || !seen.Add(submission.Name))
                return Fail(SignatureHistoryListOutcome.DataUnavailable);
        if (result.NextCursor is not null && (result.Submissions.Count == 0
                || result.NextCursor.SchoolName != request.Parent
                || !result.Submissions[^1].Name.EndsWith(result.NextCursor.AfterSubmissionId.ToString("N"), StringComparison.Ordinal)))
            return Fail(SignatureHistoryListOutcome.DataUnavailable);
        var next = result.NextCursor is null ? "" : tokens.Protect(JsonSerializer.Serialize(new Cursor(1,
            context, result.NextCursor, cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime))));
        return new(SignatureHistoryListOutcome.Success, result.Submissions, next);
    }

    private async Task<SignatureHistoryListOutcome?> Authorize(VerificationActor actor, VerificationTarget target,
        CancellationToken cancellationToken)
    {
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadSignatureAttachment,
            target, cancellationToken);
        return access.Status switch
        {
            AccessStatus.Allowed => null,
            AccessStatus.Unavailable => SignatureHistoryListOutcome.AccessUnavailable,
            _ => SignatureHistoryListOutcome.Denied
        };
    }

    private bool Valid(SignatureSubmissionHistory row, string parent)
    {
        if (row is null || row.Name is null || !row.Name.StartsWith(parent + "/signatureSubmissions/", StringComparison.Ordinal)
            || !Guid.TryParseExact(row.Name[(parent.Length + "/signatureSubmissions/".Length)..], "N", out var id)
            || id == Guid.Empty || row.RequirementRevision <= 0 || row.Files is null
            || row.Files.Count is < 1 or > 5) return false;
        foreach (var file in row.Files)
            if (file is null || file.Id == Guid.Empty || file.SizeBytes <= 0 || file.Sha256 is not { Length: 64 })
                return false;
        return true;
    }

    private static SignatureHistoryListPage Fail(SignatureHistoryListOutcome outcome) => new(outcome, []);
    private sealed record Cursor(int Version, string Context, SignatureSubmissionHistoryCursor Checkpoint,
        DateTimeOffset ExpiresAt);
}
