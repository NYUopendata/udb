using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum InitialSchoolAssignmentOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, SourceUnavailable, PersistenceUnavailable,
    AlreadyInitialized, StageMissing, PeriodEnded, ConfigurationChanged, SourceExpired
}
public sealed record InitialSchoolAssignmentResponse(InitialSchoolAssignmentOutcome Outcome,
    InitializedSchoolAssignments? Resource = null);
public sealed class InitialSchoolAssignmentService(ResourceAuthorizer authorizer,
    IInitialSchoolAssignmentSource source, IInitialSchoolAssignmentRepository repository,
    InitialSchoolAssignmentPolicy policy, TimeProvider clock)
{
    public async Task<InitialSchoolAssignmentResponse> InitializeAsync(VerificationActor actor,
        InitializeSchoolAssignments request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent)
            || !parent!.Supports(VerificationOperation.InitializeSchoolAssignments))
            return new(InitialSchoolAssignmentOutcome.InvalidRequest);
        var access = await Authorize(actor, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Denied(access.Status);
        if (!ReportConfigCreationWrite.ValidRequestId(request.RequestId)) return new(InitialSchoolAssignmentOutcome.InvalidRequest);

        InitialSchoolAssignmentResult? replay;
        try { replay = await repository.FindReplayAsync(access.Actor!, request, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(InitialSchoolAssignmentOutcome.PersistenceUnavailable); }
        cancellationToken.ThrowIfCancellationRequested();
        if (replay is not null)
        {
            if (request.RequestId is null || replay.Status != InitialSchoolAssignmentStatus.Replayed)
                throw new InvalidOperationException("Invalid initialization receipt status.");
            access = await Authorize(actor, parent, cancellationToken);
            if (access.Status != AccessStatus.Allowed) return Denied(access.Status);
            return Map(replay, request, null);
        }

        InitialSchoolAssignmentPlan? raw;
        // External source failures are not repository failures, even if they use a SQL implementation.
        try { raw = await source.ReadAsync(parent.Name, cancellationToken); }
        catch (InitialSchoolAssignmentSourceUnavailableException) { return new(InitialSchoolAssignmentOutcome.SourceUnavailable); }
        cancellationToken.ThrowIfCancellationRequested();
        var plan = InitialSchoolAssignmentValidation.CopyValidated(raw, parent.Name);
        if (plan is null || !Fresh(plan)) return new(InitialSchoolAssignmentOutcome.SourceUnavailable);
        access = await Authorize(actor, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Denied(access.Status);
        cancellationToken.ThrowIfCancellationRequested();
        if (!Fresh(plan)) return new(InitialSchoolAssignmentOutcome.SourceUnavailable);
        InitialSchoolAssignmentResult result;
        try
        {
            result = await repository.CreateAsync(access.Actor!, new(request, plan, policy.MaximumSourceAge), cancellationToken);
        }
        catch (VerificationPersistenceUnavailableException) { return new(InitialSchoolAssignmentOutcome.PersistenceUnavailable); }
        return Map(result, request, plan);
    }

    private Task<AccessDecision> Authorize(VerificationActor actor, VerificationTarget parent, CancellationToken ct)
        => authorizer.AuthorizeAsync(actor, VerificationOperation.InitializeSchoolAssignments, parent, ct);
    private static InitialSchoolAssignmentResponse Denied(AccessStatus status) => new(status == AccessStatus.Unavailable
        ? InitialSchoolAssignmentOutcome.AccessUnavailable : InitialSchoolAssignmentOutcome.Denied);
    private bool Fresh(InitialSchoolAssignmentPlan plan)
    {
        var age = clock.GetUtcNow() - plan.ObservedAt;
        return age >= TimeSpan.Zero && age <= policy.MaximumSourceAge;
    }

    private static long ExpectedReportCount(InitialSchoolAssignmentPlan plan)
    {
        long count = 0;
        foreach (var school in plan.Schools) count = checked(count + school.Reports.Count);
        return count;
    }

    private static InitialSchoolAssignmentResponse Map(InitialSchoolAssignmentResult result,
        InitializeSchoolAssignments request, InitialSchoolAssignmentPlan? plan)
    {
        if (result.Status is InitialSchoolAssignmentStatus.Committed or InitialSchoolAssignmentStatus.Replayed)
        {
            var r = result.Resource;
            if (r is null || r.Parent != request.Parent || r.RosterRevision != 1 || r.SchoolCount < 0 || r.ReportCheckCount < 0
                || (r.SchoolCount == 0 && r.ReportCheckCount != 0) || string.IsNullOrWhiteSpace(r.SourceRevision)
                || string.IsNullOrWhiteSpace(r.ETag) || r.EstablishedAt == default
                || (result.Status == InitialSchoolAssignmentStatus.Replayed && request.RequestId is null))
                throw new InvalidOperationException("Invalid initialization result.");
            // A concurrent replay is historical: never compare it with a newer source plan.
            if (result.Status == InitialSchoolAssignmentStatus.Committed && (plan is null
                || r.SchoolCount != plan.ExpectedSchoolCount || r.ReportCheckCount != ExpectedReportCount(plan)
                || r.SourceRevision != plan.SourceRevision || r.EstablishedAt < plan.ObservedAt))
                throw new InvalidOperationException("Initialization result does not match the trusted plan.");
            return new(InitialSchoolAssignmentOutcome.Success, r);
        }
        if (result.Resource is not null) throw new InvalidOperationException("Unexpected initialization failure resource.");
        return new(result.Status switch
        {
            InitialSchoolAssignmentStatus.AlreadyInitialized => InitialSchoolAssignmentOutcome.AlreadyInitialized,
            InitialSchoolAssignmentStatus.StageMissing => InitialSchoolAssignmentOutcome.StageMissing,
            InitialSchoolAssignmentStatus.PeriodEnded => InitialSchoolAssignmentOutcome.PeriodEnded,
            InitialSchoolAssignmentStatus.ConfigurationChanged => InitialSchoolAssignmentOutcome.ConfigurationChanged,
            InitialSchoolAssignmentStatus.SourceExpired => InitialSchoolAssignmentOutcome.SourceExpired,
            _ => throw new InvalidOperationException("Unknown initialization result status.")
        });
    }
}
