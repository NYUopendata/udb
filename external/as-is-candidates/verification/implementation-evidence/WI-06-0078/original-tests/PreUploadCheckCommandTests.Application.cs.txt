using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Authorized_application_preserves_problem_comment_and_withdrawal_history_in_real_sql()
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); var service = new ReportCheckCommandService(new(access), f.Repo);
        var request = await f.Write(); var comment = string.Concat(Enumerable.Repeat("🧪", 200));
        request = request with { Command = request.Command with { Comment = comment } };
        var result = await service.ExecuteAsync(f.Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, result.Outcome); Assert.Equal(CheckProgressState.Completed, result.Resource!.State);
        Assert.Equal(comment, await f.Scalar("SELECT Comment FROM verification.CheckResponseHistory WHERE PeriodId=@p"));
        Assert.Equal(f.Actor.LegacyUserKey, await f.Scalar("SELECT LegacyUserKey FROM verification.CheckResponseHistory WHERE PeriodId=@p"));
        access.Operation = VerificationOperation.WithdrawReportCheck; var withdrawal = await f.Write(PreUploadCheckOperation.Withdraw);
        result = await service.ExecuteAsync(f.Actor, withdrawal); Assert.Equal(ReportCheckCommandOutcome.Success, result.Outcome);
        Assert.Equal(CheckProgressState.Pending, result.Resource!.State); Assert.Null(result.Resource.CurrentResponse);
        Assert.Equal(1, await f.Count("CheckResponseHistory")); Assert.Equal(2, await f.Audits()); Assert.Equal(2, await f.Receipts());
        Assert.Equal(3L, await f.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        var before = await f.Facts(); Assert.Equal(result, await service.ExecuteAsync(f.Actor, withdrawal)); Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)][InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Revocation_blocks_real_receipt_replay_and_restored_permission_returns_original_result(PreUploadCheckOperation operation)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); var service = new ReportCheckCommandService(new(access), f.Repo);
        if (operation == PreUploadCheckOperation.Withdraw)
        {
            await service.ExecuteAsync(f.Actor, await f.Write()); access.Operation = VerificationOperation.WithdrawReportCheck;
        }
        var request = await f.Write(operation); var first = await service.ExecuteAsync(f.Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, first.Outcome); access.Active = false;
        var before = await f.Facts(); Assert.Equal(ReportCheckCommandOutcome.Denied, (await service.ExecuteAsync(f.Actor, request)).Outcome);
        Assert.Equal(before, await f.Facts()); access.Active = true;
        Assert.Equal(first, await service.ExecuteAsync(f.Actor, request)); Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData("admin")][InlineData("other-school")][InlineData("oversized-comment")]
    public async Task Application_rejection_leaves_real_database_facts_unchanged(string variant)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); var service = new ReportCheckCommandService(new(access), f.Repo); var request = await f.Write();
        if (variant == "admin") access.Role = BusinessRole.SystemAdministrator;
        if (variant == "other-school") access.School = "s2";
        if (variant == "oversized-comment") request = request with { Command = request.Command with { Comment = new('字', 201) } };
        var before = await f.Facts(); var result = await service.ExecuteAsync(f.Actor, request);
        Assert.Equal(variant == "oversized-comment" ? ReportCheckCommandOutcome.InvalidRequest : ReportCheckCommandOutcome.Denied, result.Outcome);
        Assert.Null(result.Resource); Assert.Equal(before, await f.Facts());
    }

    private sealed class CommandAccess(string name) : IAccessGrantSource
    {
        public bool Active = true; public string School = "s1"; public BusinessRole Role = BusinessRole.School;
        public VerificationOperation Operation = VerificationOperation.RespondReportCheck;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [School], [new(Role, Operation, name, Active)]));
    }
}
