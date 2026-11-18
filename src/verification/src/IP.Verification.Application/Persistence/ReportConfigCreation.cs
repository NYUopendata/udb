using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;

namespace IP.Verification.Application.Persistence;

public sealed record CreateReportConfig(string Parent, string? ReportConfigId, string Report, string Section,
    int DisplayOrder, Guid? RequestId);
public sealed record ReportConfigCreationWrite(string Name, string ReportId, string Section, int DisplayOrder, Guid? RequestId)
{
    public string Parent => Name[..Name.LastIndexOf("/reportConfigs/", StringComparison.Ordinal)];
    public bool IsValid() => ReportConfigName.TryParse(Name, out _) &&
        ReportConfigName.TryParse("verificationPeriods/validation/reportConfigs/" + ReportId, out _) &&
        Section is "first" or "second" && ValidRequestId(RequestId);
    public static bool ValidRequestId(Guid? id) => id is null ||
        (id.Value.ToString("D")[14] == '4' && "89ab".Contains(id.Value.ToString("D")[19]));
}
public enum ConfigCreateStatus { Committed, Replayed, AlreadyExists, RequestIdReused, StageMissing, PeriodClosed, UnboundChecks }
public sealed record ConfigCreateResult(ConfigCreateStatus Status, ReportConfigSnapshot? Resource = null);
public interface IReportConfigCreationRepository
{
    // Read an unexpired receipt before catalog eligibility: a successful replay is historical, not a new create.
    Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken);
    Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken);
}
