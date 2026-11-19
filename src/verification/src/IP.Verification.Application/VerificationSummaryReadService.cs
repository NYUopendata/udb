using IP.Verification.Domain;
using System.Buffers;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application;

public sealed class VerificationSummaryReadService(ResourceAuthorizer authorizer, IVerificationSummaryReadRepository repository,
    SchoolProgressReadPolicy freshness, TimeProvider clock)
{
    public Task<VerificationSummaryResult> GetAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
        => Read(actor, name, false, null, cancellationToken);

    // Returns validated current content, not a file or a transferable authorization grant.
    // A future renderer must recheck current authorization/version after rendering before releasing bytes.
    public Task<VerificationSummaryResult> ReadForDownloadAsync(VerificationActor actor, string name, string etag, CancellationToken cancellationToken = default)
        => Read(actor, name, true, etag, cancellationToken);

    private async Task<VerificationSummaryResult> Read(VerificationActor actor, string name, bool conditional, string? etag, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        const string suffix = "/summary";
        if (string.IsNullOrEmpty(name) || !name.EndsWith(suffix, StringComparison.Ordinal)
            || !VerificationTarget.TryParse(name[..^suffix.Length], out var parent) || parent!.Kind != VerificationTargetKind.SchoolVerification)
            return new(VerificationSummaryOutcome.InvalidRequest);
        var denied = await CheckAccess(actor, parent, ct);
        if (denied is not null) return new(denied.Value);
        if (conditional && string.IsNullOrWhiteSpace(etag)) return new(VerificationSummaryOutcome.InvalidRequest);
        VerificationSummaryReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(parent.Name, ct); }
        catch (VerificationPersistenceUnavailableException)
        { ct.ThrowIfCancellationRequested(); return new(VerificationSummaryOutcome.PersistenceUnavailable); }
        ct.ThrowIfCancellationRequested();
        denied = await CheckAccess(actor, parent, ct);
        if (denied is not null) return new(denied.Value);
        if (snapshot is null) return new(VerificationSummaryOutcome.NotFound);
        var result = Project(parent, snapshot, clock.GetUtcNow(), freshness.MaximumSnapshotAge);
        ct.ThrowIfCancellationRequested();
        return conditional && result.Outcome == VerificationSummaryOutcome.Success && !string.Equals(result.Resource!.ETag, etag, StringComparison.Ordinal)
            ? new(VerificationSummaryOutcome.SummaryOutdated) : result;
    }
    private async Task<VerificationSummaryOutcome?> CheckAccess(VerificationActor actor, VerificationTarget parent, CancellationToken ct)
    {
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.DownloadSignatureSummary, parent, ct);
        ct.ThrowIfCancellationRequested();
        return access.Status == AccessStatus.Allowed ? null : access.Status == AccessStatus.Unavailable
            ? VerificationSummaryOutcome.AccessUnavailable : VerificationSummaryOutcome.Denied;
    }
    // Shared consistency projection; authorization and mutation eligibility remain caller responsibilities.
    public static VerificationSummaryResult Project(VerificationTarget parent, VerificationSummaryReadSnapshot snapshot, DateTimeOffset now, TimeSpan maximumSnapshotAge)
    {
        var stage = snapshot.FirstStage;
        var age = now - snapshot.SnapshotTime;
        if (snapshot.SchoolName != parent.Name || snapshot.RequirementRevision <= 0 || snapshot.ApplicabilityRevision <= 0
            || string.IsNullOrWhiteSpace(snapshot.SourceRevision) || !ValidText(snapshot.SourceRevision)
            || snapshot.EstablishedAt == default || snapshot.EstablishedAt > snapshot.SnapshotTime || snapshot.ExpectedCount < 0
            || snapshot.Checks is null || snapshot.Checks.Count != snapshot.ExpectedCount || age < TimeSpan.Zero || age > maximumSnapshotAge
            || stage is null || stage.Name != $"verificationPeriods/{parent.Period}/stages/first"
            || string.IsNullOrWhiteSpace(stage.ETag) || !ValidText(stage.ETag) || stage.OpenTime >= stage.CloseTime)
            return Unavailable();
        var rows = snapshot.Checks.ToArray();
        var names = new HashSet<string>(StringComparer.Ordinal);
        var reports = new HashSet<string>(StringComparer.Ordinal);
        var entries = new List<VerificationSummaryEntry>();
        foreach (var row in rows)
        {
            var read = row?.Read; var check = read?.Check; var app = read?.Applicability;
            if (read is null || check is null || app is null || !VerificationTarget.TryParse(check.Name, out var target)
                || target!.Kind != VerificationTargetKind.ReportCheck || target.Period != parent.Period || target.School != parent.School
                || !names.Add(check.Name) || !reports.Add(check.ReportId) || check.RequirementRevision != snapshot.RequirementRevision
                || !ValidText(check.ReportId) || !ValidText(check.DataRevision)
                || read.SnapshotTime != snapshot.SnapshotTime || read.FirstStage != stage
                || app.SchoolName != parent.Name || app.Revision != snapshot.ApplicabilityRevision || app.SourceRevision != snapshot.SourceRevision
                || app.EstablishedAt != snapshot.EstablishedAt || !app.ContainsCheck || app.ExpectedCount != snapshot.ExpectedCount || app.ActualCount != rows.Length)
                return Unavailable();
            var projected = new ReportCheckSnapshotProjection().Project(target, read, maximumSnapshotAge, now);
            if (projected.Outcome != ReportCheckReadOutcome.Success) return Unavailable();
            var response = row!.Response; var current = read.CurrentResponse;
            if (current is null)
            {
                if (response is not null) return Unavailable();
            }
            else if (response is null || response.Name != check.Name + "/responses/" + current.ResponseRevision.ToString(CultureInfo.InvariantCulture)
                || response.ResponseRevision != current.ResponseRevision || response.DataRevision != current.DataRevision
                || response.CreateTime != current.CreateTime || response.CreateTime == default || !ValidText(response.DataRevision)
                || !ValidText(response.Comment) || response.Actor is null || response.Actor.Subject == Guid.Empty
                || string.IsNullOrWhiteSpace(response.Actor.Issuer) || string.IsNullOrWhiteSpace(response.Actor.LegacyUserKey))
                return Unavailable();
            if (projected.Resource!.State == CheckProgressState.Completed) entries.Add(new(check.Name, projected.Resource.ReportConfig, check.ReportId, check.DataRevision, check.ResponseRevision, response!.Comment));
        }
        // Validate every row before classifying the school; corruption is not merely incomplete work.
        var work = new SignatureWorkRestoration().Restore(parent, snapshot, false);
        var eligibility = work.PrepareSignature(parent.Name);
        if (eligibility == SignatureDecision.NotApplicable) return new(VerificationSummaryOutcome.SignatureNotApplicable);
        if (eligibility == SignatureDecision.ChecksIncomplete) return new(VerificationSummaryOutcome.ChecksIncomplete);
        if (eligibility != SignatureDecision.Ready) return Unavailable();
        var ordered = entries.OrderBy(x => x.ReportCheck, StringComparer.Ordinal).ToArray();
        // Canonical content version, independent of observation time, reader and physical row etags.
        // Bind applicability and stage policy so a later changed requirement cannot reuse this snapshot.
        var content = JsonSerializer.SerializeToUtf8Bytes(new
        {
            version = 1, snapshot.SchoolName, snapshot.RequirementRevision, snapshot.ApplicabilityRevision, snapshot.SourceRevision,
            stage = new { stage.Name, stage.ETag, OpenTime = stage.OpenTime.ToUniversalTime(), CloseTime = stage.CloseTime.ToUniversalTime() },
            entries = ordered
        });
        var version = "\"summary-v1." + Convert.ToHexString(SHA256.HashData(content)) + "\"";
        return new(VerificationSummaryOutcome.Success, new(parent.Name + "/summary", parent.School!, parent.Period,
            snapshot.RequirementRevision, version, snapshot.SnapshotTime.ToUniversalTime(), Array.AsReadOnly(ordered)));
    }
    private static VerificationSummaryResult Unavailable() => new(VerificationSummaryOutcome.DataUnavailable);
    private static bool ValidText(string? value)
    {
        if (value is null) return false;
        var remaining = value.AsSpan();
        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done) return false;
            remaining = remaining[consumed..];
        }
        return true;
    }
}
