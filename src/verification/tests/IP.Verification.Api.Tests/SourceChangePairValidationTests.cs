using IP.Verification.Application.Catalog;

namespace IP.Verification.Api.Tests;

public sealed class SourceChangePairValidationTests
{
    private const string Parent = "verificationPeriods/p115";
    private static string Check(int school, string report = "r1")
        => $"{Parent}/schoolVerifications/s{school:000}/reportChecks/{report}";

    [Fact]
    public void Explicit_two_of_150_school_report_pairs_remain_exact_and_are_copied()
    {
        var assignments = Enumerable.Range(1, 150).SelectMany(school => new[]
        {
            new CurrentSourceCheck(Check(school), "data:1", true, true),
            new CurrentSourceCheck(Check(school, "r2"), "other:1", true, true)
        }).ToArray();
        var changes = new List<SourceChangeCandidate>
        {
            new(Check(2), "data:1", "data:2"),
            new(Check(149), "data:1", "data:2")
        };

        var selected = SourceChangePairValidation.CopyValidated(Parent, assignments, changes, 2);
        Assert.NotNull(selected);
        Assert.Equal(new[] { Check(2), Check(149) }, selected.Select(x => x.Name));
        Assert.Equal(new[] { "s002", "s149" }, selected.Select(x => x.School));
        Assert.All(selected, x => Assert.Equal("data:2", x.NewDataRevision));
        changes[0] = new(Check(3), "data:1", "data:3");
        Assert.Equal(Check(2), selected[0].Name);
        Assert.Equal(2, selected.Count);
    }

    [Fact]
    public void Missing_duplicate_cross_period_stale_or_non_first_pairs_fail_as_a_whole()
    {
        var check = Check(1);
        CurrentSourceCheck[] current = [new(check, "data:1", true, true)];
        SourceChangeCandidate valid = new(check, "data:1", "data:2");
        var bad = new (string Reason, CurrentSourceCheck[] Current, SourceChangeCandidate[] Changes, int Count)[]
        {
            ("missing assignment", current, [new(Check(2), "data:1", "data:2")], 1),
            ("duplicate pair", current, [valid, valid], 2),
            ("cross period", current, [new(check.Replace("p115", "p114"), "data:1", "data:2")], 1),
            ("stale previous version", current, [new(check, "data:0", "data:2")], 1),
            ("unchanged version", current, [new(check, "data:1", "data:1")], 1),
            ("second stage", [new(check, "data:1", false, true)], [valid], 1),
            ("not applicable", [new(check, "data:1", true, false)], [valid], 1),
            ("incomplete declaration", current, [valid], 2)
        };
        foreach (var item in bad)
            Assert.True(SourceChangePairValidation.CopyValidated(Parent, item.Current, item.Changes, item.Count) is null,
                item.Reason);
    }
}
