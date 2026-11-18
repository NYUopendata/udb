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
        var plan = CopyValidated(raw, parent);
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

    private static InitialSchoolAssignmentPlan? CopyValidated(InitialSchoolAssignmentPlan? plan, VerificationTarget parent)
    {
        if (plan is null || plan.Parent != parent.Name || string.IsNullOrWhiteSpace(plan.SourceRevision)
            || string.IsNullOrWhiteSpace(plan.FirstStageETag) || plan.ExpectedSchoolCount < 0
            || plan.Schools is null || plan.Schools.Count != plan.ExpectedSchoolCount) return null;
        var names = new HashSet<string>(StringComparer.Ordinal);
        var configs = new Dictionary<string, (string Report, string ETag)>(StringComparer.Ordinal);
        var reports = new Dictionary<string, string>(StringComparer.Ordinal);
        var schools = new List<InitialSchoolAssignment>();
        foreach (var school in plan.Schools)
        {
            if (school is null || !VerificationResourceName.TryParse(school.Name, out var name)
                || name!.Period != parent.Period || name.School is null || name.Check is not null || !names.Add(name.Name)
                || string.IsNullOrWhiteSpace(school.StatisticalCode) || school.ExpectedReportCount < 0
                || school.Reports is null || school.Reports.Count != school.ExpectedReportCount) return null;
            var schoolReports = new HashSet<string>(StringComparer.Ordinal);
            var assignments = new List<InitialReportAssignment>();
            foreach (var report in school.Reports)
            {
                if (report is null || !ReportConfigName.TryParse(report.ReportConfigName, out var config)
                    || config!.Period != parent.Period || string.IsNullOrWhiteSpace(report.ReportConfigETag)
                    || !ReportConfigName.TryParse(parent.Name + "/reportConfigs/" + report.ReportId, out _)
                    || report.DataRevision <= 0 || !schoolReports.Add(report.ReportId)) return null;
                var binding = (report.ReportId, report.ReportConfigETag);
                if (configs.TryGetValue(config.Name, out var previous) && previous != binding) return null;
                if (reports.TryGetValue(report.ReportId, out var previousConfig) && previousConfig != config.Name) return null;
                configs[config.Name] = binding; reports[report.ReportId] = config.Name;
                assignments.Add(report);
            }
            if (assignments.Count != school.ExpectedReportCount) return null;
            schools.Add(school with { Reports = assignments.AsReadOnly() });
        }
        if (schools.Count != plan.ExpectedSchoolCount) return null;
        // Copies prevent an adapter retaining mutable collections from changing the validated write during await.
        return plan with { Schools = schools.AsReadOnly(), ObservedAt = plan.ObservedAt.ToUniversalTime() };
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
                || r.SchoolCount != plan.ExpectedSchoolCount || r.ReportCheckCount != plan.Schools.Sum(s => (long)s.Reports.Count)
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
