using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(150)]
    public async Task New_initialization_establishes_never_submitted_only_for_actual_new_school_roots(int count)
    {
        await using var f = await Fixture.Create(count);
        Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(count, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND HasSubmittedSignature=0"));
        Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND (HasSubmittedSignature IS NULL OR HasSubmittedSignature=1)"));
        Assert.Equal(0, await f.Count("SchoolSignatureEvidence")); Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Initialization_replay_and_new_request_preserve_current_submission_fact_and_root_version(bool? history)
    {
        await using var f = await Fixture.Create(); var first = await f.Repo.CreateAsync(f.Actor, f.Write(), default);
        await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=@history WHERE PeriodId=@p AND SchoolId='s001'",
            new SqlParameter("@history", System.Data.SqlDbType.Bit) { Value = history is null ? DBNull.Value : history.Value });
        var before = await f.Facts();
        Assert.Equal(first.Resource, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Resource);
        Assert.Equal(InitialSchoolAssignmentStatus.AlreadyInitialized,
            (await f.Repo.CreateAsync(f.Actor, f.Write() with { Request = f.Request with { RequestId = Guid.NewGuid() } }, default)).Status);
        Assert.Equal(before, await f.Facts());
        Assert.Equal(history is null ? DBNull.Value : history.Value, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s001'"));
    }

    [Theory]
    [InlineData("AuditEvent")]
    [InlineData("IdempotencyRecord")]
    public async Task Initialization_fact_rolls_back_with_audit_or_receipt_failure_then_can_retry(string table)
    {
        await using var f = await Fixture.Create();
        // Fixed test table names. Verify the new fact has actually been written before injecting failure.
        await f.Execute($"""
            CREATE TRIGGER verification.wi08_initial_history_fault ON verification.[{table}] AFTER INSERT AS
            BEGIN
                IF NOT EXISTS(SELECT 1 FROM verification.SchoolVerification WHERE HasSubmittedSignature=0)
                    THROW 51030,'New school submission fact missing',1;
                THROW 51029,'Synthetic post-history initialization fault',1;
            END
            """);
        try { Assert.Equal(51029, (await Assert.ThrowsAsync<SqlException>(() => f.Repo.CreateAsync(f.Actor, f.Write(), default))).Number); }
        finally { await f.Execute("DROP TRIGGER verification.wi08_initial_history_fault"); }
        await f.AssertNoWrites();
        Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(3, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND HasSubmittedSignature=0"));
    }

    [Fact]
    public async Task Existing_unknown_school_is_not_adopted_as_never_submitted()
    {
        await using var f = await Fixture.Create();
        await f.Execute("INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@p,'s001')"); var before = await f.Facts();
        Assert.Equal(InitialSchoolAssignmentStatus.AlreadyInitialized, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(DBNull.Value, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s001'"));
        Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits()); Assert.Equal(0, await f.Receipts());
    }
}
