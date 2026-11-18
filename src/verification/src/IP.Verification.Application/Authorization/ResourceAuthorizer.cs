namespace IP.Verification.Application.Authorization;

public sealed class ResourceAuthorizer(IAccessGrantSource source)
{
    public async Task<AccessDecision> AuthorizeAsync(VerificationActor actor, VerificationOperation operation,
        VerificationTarget target, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || !target.Supports(operation))
            return new(AccessStatus.Denied, null);

        AccessSnapshot? snapshot;
        try { snapshot = await source.ReadAsync(actor, cancellationToken); }
        catch (AccessSourceUnavailableException) { return new(AccessStatus.Unavailable, null); }
        if (snapshot is null || !snapshot.AccountActive || snapshot.Actor != actor)
            return new(AccessStatus.Denied, null);

        foreach (var grant in snapshot.Grants)
        {
            // An operation and its scope must come from the SAME effective assignment.
            if (!grant.Active || !Enum.IsDefined(grant.Role) || grant.Operation != operation ||
                !string.Equals(grant.ResourceName, target.Name, StringComparison.Ordinal)) continue;
            if (operation is VerificationOperation.CloseReportConfig or VerificationOperation.ReadReportConfig or VerificationOperation.CreateReportConfig or VerificationOperation.CreateVerificationStage)
            {
                // Management is an explicit capability, not implied by a non-school role.
                if (grant.Role == BusinessRole.School) continue;
            }
            else if (operation == VerificationOperation.ReadVerificationStage)
            {
                // A stage grant proves participation; it never grants access to school records.
                if (grant.Role == BusinessRole.School)
                {
                    var schools = snapshot.SchoolIds.Distinct(StringComparer.Ordinal).ToArray();
                    if (target.Stage != "first" || schools.Length != 1 ||
                        !IP.Verification.Contracts.VerificationResourceName.TryParse(
                            $"verificationPeriods/{target.Period}/schoolVerifications/{schools[0]}", out var school) || school!.Check is not null) continue;
                }
            }
            else if (operation == VerificationOperation.RespondInternalCheck)
            {
                if (grant.Role != BusinessRole.Workgroup) continue;
            }
            else
            {
                var schoolOnly = operation is VerificationOperation.RespondReportCheck or VerificationOperation.WithdrawReportCheck
                    or VerificationOperation.DownloadSignatureSummary or VerificationOperation.UploadSignature;
                if (schoolOnly && grant.Role != BusinessRole.School) continue;
                if (grant.Role == BusinessRole.School)
                {
                    var schools = snapshot.SchoolIds.Distinct(StringComparer.Ordinal).ToArray();
                    if (schools.Length != 1 || schools[0] != target.School) continue;
                }
            }
            return new(AccessStatus.Allowed, actor);
        }
        return new(AccessStatus.Denied, null);
    }
}
