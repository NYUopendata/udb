using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Fact]
    public async Task Transaction_preflight_selects_only_two_named_pairs_from_150_schools_without_writing()
    {
        await using var f = await Fixture.Create(150, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        var repository = new SqlSourceChangeApplyPreflightRepository(f.Db);
        var snapshot = (await new SqlSourceChangeCurrentRepository(f.Db).ReadAsync(f.Parent, default))!;
        var changes = new[] { 2, 149 }.Select(school =>
        {
            var name = f.SchoolName(school) + "/reportChecks/r1";
            var old = Assert.Single(snapshot.Checks, check => check.Name == name).DataRevision;
            return new SourceChangeCandidate(name, old, old + "/next");
        }).ToArray();
        var before = await f.Facts();
        var selected = await repository.SelectAsync(f.Parent, changes, 2, default);
        Assert.NotNull(selected);
        Assert.Equal(changes.Select(x => x.Name), selected.Select(x => x.Name));
        Assert.Equal(before, await f.Facts());
        Assert.Equal(0, await f.Count("CheckResponseHistory"));
        Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }

    [Fact]
    public async Task Transaction_preflight_rejects_stale_or_incomplete_pairs_as_one_batch()
    {
        await using var f = await Fixture.Create(3, 2);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success,
            (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        var repository = new SqlSourceChangeApplyPreflightRepository(f.Db);
        var snapshot = (await new SqlSourceChangeCurrentRepository(f.Db).ReadAsync(f.Parent, default))!;
        var changes = new[] { 1, 2 }.Select(school =>
        {
            var name = f.SchoolName(school) + "/reportChecks/r1";
            var old = Assert.Single(snapshot.Checks, check => check.Name == name).DataRevision;
            return new SourceChangeCandidate(name, old, old + "/next");
        }).ToArray();
        await f.Execute("UPDATE verification.ReportCheck SET DataRevision='already-new' WHERE PeriodId=@p AND SchoolId='s002' AND CheckId='r1'");
        var before = await f.Facts();
        Assert.Null(await repository.SelectAsync(f.Parent, changes, 2, default));
        Assert.Null(await repository.SelectAsync(f.Parent, changes.Take(1).ToArray(), 2, default));
        Assert.Equal(before, await f.Facts());
        Assert.Equal(1, await f.Audits());
    }
}
