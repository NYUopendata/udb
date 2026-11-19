using IP.Verification.Contracts;

namespace IP.Verification.Application.Authorization;

public sealed record CollectionAccessDecision(AccessStatus Status, VerificationActor? Actor, IReadOnlyList<string> ReadableNames);

public sealed class ResourceAuthorizer(IAccessGrantSource source)
{
    public async Task<AccessDecision> AuthorizeAsync(VerificationActor actor, VerificationOperation operation,
        VerificationTarget target, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidActor(actor) || !target.Supports(operation)) return new(AccessStatus.Denied, null);
        AccessSnapshot? snapshot;
        try { snapshot = await source.ReadAsync(actor, cancellationToken); }
        catch (AccessSourceUnavailableException) { return new(AccessStatus.Unavailable, null); }
        return MatchesActor(snapshot, actor) && snapshot!.Grants.Any(g => Allows(snapshot, g, operation, target))
            ? new(AccessStatus.Allowed, actor) : new(AccessStatus.Denied, null);
    }

    public async Task<CollectionAccessDecision> AuthorizeCollectionAsync(VerificationActor actor, VerificationOperation operation,
        VerificationTarget parent, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidActor(actor) || operation is not (VerificationOperation.ListVerificationStages or VerificationOperation.ListReportConfigs or VerificationOperation.ListSchoolVerifications or VerificationOperation.ListReportChecks)
            || !parent.Supports(operation)) return new(AccessStatus.Denied, null, []);
        AccessSnapshot? snapshot;
        try { snapshot = await source.ReadAsync(actor, cancellationToken); }
        catch (AccessSourceUnavailableException) { return new(AccessStatus.Unavailable, null, []); }
        if (!MatchesActor(snapshot, actor) || !snapshot!.Grants.Any(g => Allows(snapshot, g, operation, parent)))
            return new(AccessStatus.Denied, null, []);
        var read = operation switch { VerificationOperation.ListReportChecks => VerificationOperation.ReadReportCheck, VerificationOperation.ListVerificationStages => VerificationOperation.ReadVerificationStage, VerificationOperation.ListSchoolVerifications => VerificationOperation.ReadSchoolProgress, _ => VerificationOperation.ReadReportConfig };
        var names = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var grant in snapshot.Grants)
            if (grant.Operation == read && VerificationTarget.TryParse(grant.ResourceName, out var target)
                && target!.Period == parent.Period && (operation != VerificationOperation.ListReportChecks || target.School == parent.School) && target.Supports(read) && Allows(snapshot, grant, read, target))
                names.Add(target.Name);
        return new(AccessStatus.Allowed, actor, names.ToArray());
    }

    private static bool ValidActor(VerificationActor actor) => actor.Subject != Guid.Empty
        && !string.IsNullOrWhiteSpace(actor.Issuer) && !string.IsNullOrWhiteSpace(actor.LegacyUserKey);
    private static bool MatchesActor(AccessSnapshot? snapshot, VerificationActor actor)
        => snapshot is not null && snapshot.AccountActive && snapshot.Actor == actor;

    private static bool Allows(AccessSnapshot snapshot, ResourceGrant grant, VerificationOperation operation, VerificationTarget target)
    {
        // Role, operation and exact scope must all come from this same effective assignment.
        if (!grant.Active || !Enum.IsDefined(grant.Role) || grant.Operation != operation
            || !string.Equals(grant.ResourceName, target.Name, StringComparison.Ordinal)) return false;
        if (operation is VerificationOperation.UpdateReportConfig or VerificationOperation.CloseReportConfig or VerificationOperation.ReadReportConfig or VerificationOperation.CreateReportConfig
            or VerificationOperation.CreateVerificationStage or VerificationOperation.ListReportConfigs or VerificationOperation.InitializeSchoolAssignments)
            return grant.Role != BusinessRole.School;
        if (operation is VerificationOperation.ReadVerificationStage or VerificationOperation.ListVerificationStages or VerificationOperation.ListSchoolVerifications)
        {
            if (grant.Role != BusinessRole.School) return true;
            var schools = snapshot.SchoolIds.Distinct(StringComparer.Ordinal).ToArray();
            return (operation is VerificationOperation.ListVerificationStages or VerificationOperation.ListSchoolVerifications || target.Stage == "first") && schools.Length == 1
                && VerificationResourceName.TryParse($"verificationPeriods/{target.Period}/schoolVerifications/{schools[0]}", out var school)
                && school!.Check is null;
        }
        if (operation == VerificationOperation.RespondInternalCheck) return grant.Role == BusinessRole.Workgroup;
        if (operation is VerificationOperation.CreateReminder or VerificationOperation.ReadReminder)
            return grant.Role is BusinessRole.Workgroup or BusinessRole.SystemAdministrator;
        if (operation == VerificationOperation.CreateUnlockGrant)
            return grant.Role is BusinessRole.Workgroup or BusinessRole.SystemAdministrator;
        if (operation == VerificationOperation.ChangeSchoolApplicability)
            return grant.Role is BusinessRole.Workgroup or BusinessRole.SystemAdministrator;
        if (operation == VerificationOperation.ReadSignatureAttachment
            && grant.Role == BusinessRole.DataProvider) return false;
        if (operation is VerificationOperation.ReadUnlockGrant or VerificationOperation.ListUnlockGrants
            && grant.Role == BusinessRole.DataProvider) return false;
        var schoolOnly = operation is VerificationOperation.BatchRespondReportChecks or VerificationOperation.RespondReportCheck or VerificationOperation.WithdrawReportCheck
            or VerificationOperation.DownloadSignatureSummary or VerificationOperation.UploadSignature or VerificationOperation.DeleteSignatureAttachment;
        if (schoolOnly && grant.Role != BusinessRole.School) return false;
        if (grant.Role == BusinessRole.School)
        {
            var schools = snapshot.SchoolIds.Distinct(StringComparer.Ordinal).ToArray();
            if (schools.Length != 1 || schools[0] != target.School) return false;
        }
        return true;
    }
}
