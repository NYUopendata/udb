using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Domain;

namespace IP.Verification.Application;

// Called after the complete summary snapshot has passed scope/history validation.
// Restores actual check versions; no fabricated completion or ETag is introduced.
public sealed class SignatureWorkRestoration
{
    public VerificationWork Restore(VerificationTarget school, VerificationSummaryReadSnapshot snapshot, bool hasSignatureHistory)
    {
        if (snapshot.SchoolName != school.Name || snapshot.FirstStage is null || snapshot.Checks is null)
            throw new ArgumentException("Validated school summary required.");
        var checks = new List<CheckState>();
        foreach (var row in snapshot.Checks)
        {
            var read = row.Read;
            VerificationTarget.TryParse(read.Check.Name, out var target);
            var projected = new ReportCheckSnapshotProjection().Project(target!, read, TimeSpan.Zero, snapshot.SnapshotTime);
            if (projected.Outcome != ReportCheckReadOutcome.Success) throw new ArgumentException("Invalid summary check.");
            var check = read.Check;
            checks.Add(new(check.Name, check.ETag, check.DataRevision, check.ResponseRevision, check.CurrentResponseRevision,
                projected.Resource!.State == CheckProgressState.Completed, read.Config!.State == "CLOSED", read.Config.ReportId));
        }
        return new(school.Period, snapshot.FirstStage.OpenTime, snapshot.FirstStage.CloseTime,
            [new(school.Name, snapshot.RequirementRevision, hasSignatureHistory, checks, snapshot.ExpectedCount)]);
    }
}
