using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public sealed record UnlockGrantReadFact(string Name, string Scope, string? ReportCheck, string Reason,
    string ETag, DateTimeOffset CreateTime, Guid? ConsumedSubmissionId, DateTimeOffset? ConsumedAt,
    VerificationActor Actor);

public sealed record UnlockGrantReadSnapshot(string SchoolName, DateTimeOffset SnapshotTime, StageSnapshot? FirstStage,
    bool IntegrityValid, Guid? CurrentGrantId, IReadOnlyList<UnlockGrantReadFact> Grants);

public interface IUnlockGrantReadRepository
{
    Task<UnlockGrantReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken);
}

public enum UnlockGrantReadOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, NotFound, PersistenceUnavailable, DataUnavailable
}

public sealed record UnlockGrantReadView(string Name, string Scope, string? ReportCheck, string Reason,
    string ETag, string State, DateTimeOffset CreateTime, DateTimeOffset ExpireTime, VerificationActor Actor);

public sealed record UnlockGrantReadResult(UnlockGrantReadOutcome Outcome, UnlockGrantReadView? Resource = null);
public sealed record UnlockGrantListRequest(string Parent, int PageSize = 0, string PageToken = "", string Filter = "", string OrderBy = "");
public sealed record UnlockGrantListPage(UnlockGrantReadOutcome Outcome, IReadOnlyList<UnlockGrantReadView> Grants,
    string NextPageToken = "");
public static class UnlockGrantRepresentationVersion
{
    public static string Compute(string grantVersion, string stageVersion, string state)
        => "\"unlock-v1." + Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new { grantVersion, stageVersion, state }))) + "\"";
}
