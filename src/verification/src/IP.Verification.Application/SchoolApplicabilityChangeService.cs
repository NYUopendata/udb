using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum SchoolApplicabilityChangeOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, RequestIdReused,
    NotFound, VersionConflict, PeriodNotOpen, PeriodClosed,
    ConfigurationChanged, DataUnavailable, PersistenceUnavailable
}

public sealed record SchoolApplicabilityChangeResponse(SchoolApplicabilityChangeOutcome Outcome,
    SchoolApplicabilityChangeSnapshot? Resource = null);

public sealed class SchoolApplicabilityChangeService(ResourceAuthorizer authorizer,
    ISchoolApplicabilityChangeRepository repository)
{
    public async Task<SchoolApplicabilityChangeResponse> ChangeAsync(VerificationActor actor,
        ChangeSchoolApplicability? request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.SchoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification)
            return new(SchoolApplicabilityChangeOutcome.InvalidRequest);

        var access = await authorizer.AuthorizeAsync(actor,
            VerificationOperation.ChangeSchoolApplicability, target, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable
                ? SchoolApplicabilityChangeOutcome.AccessUnavailable : SchoolApplicabilityChangeOutcome.Denied);

        if (!TryCopy(request, target.Period, out var safeRequest))
            return new(SchoolApplicabilityChangeOutcome.InvalidRequest);

        SchoolApplicabilityChangeResult result;
        try { result = await repository.ChangeAsync(access.Actor!, safeRequest!, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(SchoolApplicabilityChangeOutcome.PersistenceUnavailable);
        }
        return Map(result, safeRequest!);
    }

    private static bool TryCopy(ChangeSchoolApplicability request, string period,
        out ChangeSchoolApplicability? copy)
    {
        copy = null;
        if (string.IsNullOrWhiteSpace(request.Reason) || !ValidETag(request.SchoolVerificationEtag)
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)
            || request.DesiredReportConfigs is null) return false;

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in request.DesiredReportConfigs)
            if (!ReportConfigName.TryParse(name, out var config) || config!.Period != period
                || !names.Add(config.Name)) return false;

        copy = request with { DesiredReportConfigs = Array.AsReadOnly(names.Order(StringComparer.Ordinal).ToArray()) };
        return true;
    }

    private static SchoolApplicabilityChangeResponse Map(SchoolApplicabilityChangeResult result,
        ChangeSchoolApplicability request)
    {
        if (result.Status is SchoolApplicabilityChangeStatus.Committed or SchoolApplicabilityChangeStatus.Replayed
            or SchoolApplicabilityChangeStatus.Unchanged)
        {
            var resource = result.Resource;
            if (resource is null || resource.SchoolName != request.SchoolName
                || resource.ApplicabilityRevision <= 0 || resource.SignatureRequirementRevision <= 0
                || resource.ExpectedReportCount != request.DesiredReportConfigs.Count
                || !ValidETag(resource.ETag) || resource.UpdateTime == default)
                throw new InvalidOperationException("Invalid applicability change result.");
            return new(SchoolApplicabilityChangeOutcome.Success, resource);
        }
        if (result.Resource is not null)
            throw new InvalidOperationException("Unexpected applicability failure resource.");
        return new(result.Status switch
        {
            SchoolApplicabilityChangeStatus.RequestIdReused => SchoolApplicabilityChangeOutcome.RequestIdReused,
            SchoolApplicabilityChangeStatus.NotFound => SchoolApplicabilityChangeOutcome.NotFound,
            SchoolApplicabilityChangeStatus.VersionConflict => SchoolApplicabilityChangeOutcome.VersionConflict,
            SchoolApplicabilityChangeStatus.PeriodNotOpen => SchoolApplicabilityChangeOutcome.PeriodNotOpen,
            SchoolApplicabilityChangeStatus.PeriodClosed => SchoolApplicabilityChangeOutcome.PeriodClosed,
            SchoolApplicabilityChangeStatus.ConfigurationChanged => SchoolApplicabilityChangeOutcome.ConfigurationChanged,
            SchoolApplicabilityChangeStatus.DataUnavailable => SchoolApplicabilityChangeOutcome.DataUnavailable,
            _ => throw new InvalidOperationException("Unknown applicability change result.")
        });
    }

    private static bool ValidETag(string? value)
        => value is { Length: 66 } && value[0] == '"' && value[^1] == '"'
            && value.AsSpan(1, 64).IndexOfAnyExcept("0123456789ABCDEF") < 0;
}
