using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Fact]
    public async Task Current_source_change_snapshot_reads_all_150_schools_but_selects_only_named_two_pairs()
    {
        await using var f = await Fixture.Create(150, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        var before = await f.Facts();
        var repository = new SqlSourceChangeCurrentRepository(f.Db);
        var snapshot = await repository.ReadAsync(f.Parent, default);
        Assert.NotNull(snapshot);
        Assert.Equal(f.Parent, snapshot.Parent);
        Assert.Equal(150, snapshot.ExpectedSchoolCount);
        Assert.Equal(298, snapshot.Checks.Count);
        Assert.All(snapshot.Checks, x => { Assert.True(x.IsFirstStage); Assert.True(x.IsApplicable); });

        var affected = new[] { 2, 149 }.Select(school =>
        {
            var name = f.SchoolName(school) + "/reportChecks/r1";
            var old = Assert.Single(snapshot.Checks, x => x.Name == name).DataRevision;
            return new SourceChangeCandidate(name, old, old + "/next");
        }).ToArray();
        var selected = SourceChangePairValidation.CopyValidated(f.Parent, snapshot.Checks, affected, 2);
        Assert.NotNull(selected);
        Assert.Equal(affected.Select(x => x.Name), selected.Select(x => x.Name));
        Assert.Equal(before, await f.Facts());
        Assert.Equal(0, await f.Count("CheckResponseHistory"));
    }

    [Fact]
    public async Task Incomplete_current_applicability_rejects_entire_source_change_snapshot()
    {
        await using var f = await Fixture.Create(3, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        await f.Execute("UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=3 WHERE PeriodId=@p AND SchoolId='s001'");
        var before = await f.Facts();
        Assert.Null(await new SqlSourceChangeCurrentRepository(f.Db).ReadAsync(f.Parent, default));
        Assert.Equal(before, await f.Facts());

        var guarded = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", "wrong-machine");
        await Assert.ThrowsAsync<ArgumentException>(() => new SqlSourceChangeCurrentRepository(guarded)
            .ReadAsync(f.SchoolName(1), default));
    }
}
