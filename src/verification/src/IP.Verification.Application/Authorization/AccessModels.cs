namespace IP.Verification.Application.Authorization;

// Business classifications supplied by a trusted mapping adapter, never parsed from role strings.
public enum BusinessRole { School, DataProvider, Workgroup, SystemAdministrator }
public enum VerificationOperation
{
    ReadSchoolProgress, ReadReportCheck, RespondReportCheck, WithdrawReportCheck,
    DownloadSignatureSummary, UploadSignature, RespondInternalCheck, CloseReportConfig, ReadReportConfig, CreateReportConfig,
    CreateVerificationStage, ReadVerificationStage, ListVerificationStages, ListReportConfigs, ListSchoolVerifications,
    InitializeSchoolAssignments, ListReportChecks, UpdateReportConfig, ReadCheckResponseHistory,
    BatchRespondReportChecks, ReadBatchOperation, CreateUnlockGrant, ReadUnlockGrant, ListUnlockGrants,
    CreateReminder, ReadReminder, DeleteSignatureAttachment, ChangeSchoolApplicability,
    ReadSignatureAttachment
}
public enum AccessStatus { Allowed, Denied, Unavailable }

public sealed record VerificationActor(string Issuer, Guid Subject, string LegacyUserKey);
public sealed record ResourceGrant(BusinessRole Role, VerificationOperation Operation, string ResourceName, bool Active);
public sealed record AccessSnapshot(VerificationActor Actor, bool AccountActive,
    IReadOnlyList<string> SchoolIds, IReadOnlyList<ResourceGrant> Grants);
public sealed record AccessDecision(AccessStatus Status, VerificationActor? Actor);

public interface IAccessGrantSource
{
    // Must resolve current effective memberships/capabilities and scopes, including all active predicates.
    Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken);
}

public sealed class AccessSourceUnavailableException : Exception
{
    public AccessSourceUnavailableException() : base("Verification access source is unavailable.") { }
}

public sealed class UnconfiguredAccessGrantSource : IAccessGrantSource
{
    public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        => throw new AccessSourceUnavailableException();
}
