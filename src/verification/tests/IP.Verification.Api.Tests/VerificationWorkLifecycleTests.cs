using IP.Verification.Domain;

namespace IP.Verification.Api.Tests;

public sealed class VerificationWorkLifecycleTests
{
    private readonly DateTimeOffset now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Closing_a_report_keeps_unfinished_school_facts_and_stops_further_checks()
    {
        var school = new SchoolState("s", 4, false, [new("c", "v", "d", 0, null, false, false, "r")], 1);
        var work = new VerificationWork("p", [new(VerificationStage.First, now.AddDays(-1), now.AddDays(1))],
            [school], [new("r", "rv", null)]);
        var closed = work.CloseReport("r", "rv", now);
        var response = work.Respond("s", "c", "v", "d", "完成", now);
        var state = work.ObserveSchool("s");
        Assert.Equal(ReportCloseDecision.Closed, closed.Decision);
        Assert.Equal(CheckDecision.ReportClosed, response.Decision);
        Assert.False(state.Checks[0].Completed);
        Assert.Equal(1, state.ExpectedCheckCount);
        Assert.Equal(4, state.RequirementRevision);
    }

    [Fact]
    public void Creating_second_stage_keeps_the_first_stage_window()
    {
        var first = new StageState(VerificationStage.First, now.AddDays(-1), now.AddDays(1));
        var work = new VerificationWork("p", [first], [], []);
        var result = work.CreateStage(VerificationStage.Second, now.AddDays(2), now.AddDays(3));
        var actualFirst = work.ObserveStage(VerificationStage.First);
        var second = work.ObserveStage(VerificationStage.Second);
        Assert.Equal(StageDecision.Created, result);
        Assert.Equal(first, actualFirst);
        Assert.Equal(now.AddDays(2), second.Open);
        Assert.Equal(now.AddDays(3), second.Close);
    }

    [Fact]
    public void A_stale_close_request_does_not_stop_the_school_check()
    {
        var school = new SchoolState("s", 4, false, [new("c", "v", "d", 0, null, false, false, "r")], 1);
        var work = new VerificationWork("p", [new(VerificationStage.First, now.AddDays(-1), now.AddDays(1))],
            [school], [new("r", "rv", null)]);
        var closed = work.CloseReport("r", "old", now);
        var response = work.Respond("s", "c", "v", "d", "完成", now);
        Assert.Equal(ReportCloseDecision.VersionConflict, closed.Decision);
        Assert.Equal(CheckDecision.Applied, response.Decision);
    }
}
