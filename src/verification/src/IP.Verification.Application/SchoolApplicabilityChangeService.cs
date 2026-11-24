using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum SchoolApplicabilityChangeOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, RequestIdReused,
    NotFound, VersionConflict, PeriodNotOpen, PeriodClosed,
    ConfigurationChanged, SourceExpired, DataUnavailable, SourceUnavailable, PersistenceUnavailable
}

public sealed record SchoolApplicabilityChangeResponse(SchoolApplicabilityChangeOutcome Outcome,
    SchoolApplicabilityChangeSnapshot? Resource = null);

public sealed class SchoolApplicabilityChangeService(ResourceAuthorizer authorizer,
    ISchoolApplicabilitySource source, ISchoolApplicabilityChangeRepository repository,
    InitialSchoolAssignmentPolicy sourcePolicy, TimeProvider clock)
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

        var safeRequest = CopyRequest(request, target.Period);
        if (safeRequest is null)
            return new(SchoolApplicabilityChangeOutcome.InvalidRequest);

        SchoolApplicabilityChangeResult? replay;
        try { replay = await repository.FindReplayAsync(access.Actor!, safeRequest!, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(SchoolApplicabilityChangeOutcome.PersistenceUnavailable);
        }
        if (replay is not null)
        {
            if (request.RequestId is null || replay.Status is not (SchoolApplicabilityChangeStatus.Replayed
                or SchoolApplicabilityChangeStatus.RequestIdReused))
                throw new InvalidOperationException("Invalid applicability replay result.");
            access = await authorizer.AuthorizeAsync(actor,
                VerificationOperation.ChangeSchoolApplicability, target, cancellationToken);
            if (access.Status != AccessStatus.Allowed)
                return new(access.Status == AccessStatus.Unavailable
                    ? SchoolApplicabilityChangeOutcome.AccessUnavailable : SchoolApplicabilityChangeOutcome.Denied);
            return Map(replay, safeRequest!);
        }
        SchoolApplicabilitySourceSnapshot? raw;
        try { raw = await source.ReadAsync(target.Name, safeRequest!.DesiredReportConfigs, cancellationToken); }
        catch (SchoolApplicabilitySourceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(SchoolApplicabilityChangeOutcome.SourceUnavailable);
        }
        cancellationToken.ThrowIfCancellationRequested();
        var plan = SchoolApplicabilitySourceValidation.CopyValidated(raw, target.Name, safeRequest.DesiredReportConfigs);
        if (plan is null || !Fresh(plan)) return new(SchoolApplicabilityChangeOutcome.SourceUnavailable);
        access = await authorizer.AuthorizeAsync(actor,
            VerificationOperation.ChangeSchoolApplicability, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable
                ? SchoolApplicabilityChangeOutcome.AccessUnavailable : SchoolApplicabilityChangeOutcome.Denied);
        if (!Fresh(plan)) return new(SchoolApplicabilityChangeOutcome.SourceUnavailable);
        SchoolApplicabilityChangeResult result;
        try { result = await repository.ChangeAsync(access.Actor!,
            new(safeRequest, plan, sourcePolicy.MaximumSourceAge), cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(SchoolApplicabilityChangeOutcome.PersistenceUnavailable);
        }
        return Map(result, safeRequest!);
    }

    private bool Fresh(SchoolApplicabilitySourceSnapshot snapshot)
    {
        var age = clock.GetUtcNow() - snapshot.ObservedAt;
        return age >= TimeSpan.Zero && age <= sourcePolicy.MaximumSourceAge;
    }

    private static ChangeSchoolApplicability? CopyRequest(ChangeSchoolApplicability request, string period)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || EmojiTextPolicy.ContainsEmoji(request.Reason)
            || !ValidETag(request.SchoolVerificationEtag)
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)
            || request.DesiredReportConfigs is null) return null;

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in request.DesiredReportConfigs)
            if (!ReportConfigName.TryParse(name, out var config) || config!.Period != period
                || !names.Add(config.Name)) return null;

        return new(request.SchoolName, Array.AsReadOnly(names.Order(StringComparer.Ordinal).ToArray()),
            request.SchoolVerificationEtag, request.Reason, request.RequestId);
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
            SchoolApplicabilityChangeStatus.SourceExpired => SchoolApplicabilityChangeOutcome.SourceExpired,
            SchoolApplicabilityChangeStatus.DataUnavailable => SchoolApplicabilityChangeOutcome.DataUnavailable,
            SchoolApplicabilityChangeStatus.Denied => SchoolApplicabilityChangeOutcome.Denied,
            SchoolApplicabilityChangeStatus.AccessUnavailable => SchoolApplicabilityChangeOutcome.AccessUnavailable,
            _ => throw new InvalidOperationException("Unknown applicability change result.")
        });
    }

    private static bool ValidETag(string? value)
        => value is { Length: 66 } && value[0] == '"' && value[^1] == '"'
            && value.AsSpan(1, 64).IndexOfAnyExcept("0123456789ABCDEF") < 0;
}
