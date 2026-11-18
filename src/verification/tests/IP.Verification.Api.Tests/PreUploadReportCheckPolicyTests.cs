using IP.Verification.Application;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class PreUploadReportCheckPolicyTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = School + "/reportChecks/c01";
    private const string ETag = "\"AAAAAAAAAAE=\"";
    private const string Data = "版:007 ' \"";
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 4, 0, 0, TimeSpan.Zero);
    private static ReportCheckReadSnapshot Snapshot(bool completed = false) => new(
        new(Name, "r1", Data, completed ? 7 : 0, completed ? 7 : null, completed ? "COMPLETED" : "PENDING", ETag, 11),
        new("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-version", null),
        new("verificationPeriods/p115/reportConfigs/r1-first", "r1", "first", "OPEN", "config-version", null),
        new(School, 2, 10, 10, true, "assignment-source", Now.AddDays(-1)),
        completed ? new(Name, 7, Data, Now.AddMinutes(-1)) : null, Now);
    private static SchoolSubmissionHistory History => new(School, 11, false);
    private static PreUploadCheckCommand Respond(string comment = "") => new(PreUploadCheckOperation.Respond, Name, ETag, Data, comment);
    private static PreUploadCheckCommand Withdraw => new(PreUploadCheckOperation.Withdraw, Name, ETag);
    private static PreUploadCheckDecision Evaluate(PreUploadCheckCommand command, ReportCheckReadSnapshot? snapshot,
        SchoolSubmissionHistory? history = null) => PreUploadReportCheckPolicy.Evaluate(command, snapshot, history ?? History);
    private static void Rejected(PreUploadCheckOutcome expected, PreUploadCheckDecision result)
    { Assert.Equal(expected, result.Outcome); Assert.Null(result.Transition); }

    [Theory]
    [InlineData("")]
    [InlineData("資料有誤，已請資料單位修正")]
    [InlineData("  保留空白\r\n與換行🧪  ")]
    public void Respond_completes_only_target_and_preserves_exact_comment_and_data(string comment)
    {
        var before = Snapshot(); var copy = before with { };
        var result = Evaluate(Respond(comment), before);
        Assert.Equal(PreUploadCheckOutcome.Ready, result.Outcome);
        Assert.Equal(new(Name, Data, "COMPLETED", 1, 1, 12, comment), result.Transition);
        Assert.Equal(copy, before); Assert.Null(before.CurrentResponse);
    }
    [Fact]
    public void New_response_after_completed_check_appends_history_instead_of_overwriting_it()
    {
        var before = Snapshot(true); var old = before.CurrentResponse;
        var result = Evaluate(Respond("新的備註"), before);
        Assert.Equal(new(Name, Data, "COMPLETED", 8, 8, 12, "新的備註"), result.Transition);
        Assert.Same(old, before.CurrentResponse); Assert.Equal(7, before.CurrentResponse!.ResponseRevision);
    }
    [Fact]
    public void New_response_to_changed_data_uses_current_version_without_reusing_old_completion()
    {
        var before = Snapshot(true); before = before with { CurrentResponse = before.CurrentResponse! with { DataRevision = "old" } };
        Assert.Equal(new(Name, Data, "COMPLETED", 8, 8, 12, ""), Evaluate(Respond(), before).Transition);
    }
    [Fact]
    public void Withdraw_preserves_sequence_and_history_but_invalidates_current_response_and_summary()
    {
        var before = Snapshot(true); var old = before.CurrentResponse;
        var result = Evaluate(Withdraw, before);
        Assert.Equal(PreUploadCheckOutcome.Ready, result.Outcome);
        Assert.Equal(new(Name, Data, "PENDING", 7, null, 12, null), result.Transition);
        Assert.Same(old, before.CurrentResponse); Assert.Equal("COMPLETED", before.Check.State);
    }
    [Fact]
    public void Respond_after_withdraw_never_reuses_a_historical_response_number()
    {
        var before = Snapshot() with { Check = Snapshot().Check with { ResponseRevision = 7 } };
        Assert.Equal(8, Evaluate(Respond(), before).Transition!.ResponseRevision);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Noncompleted_or_stale_completion_cannot_be_withdrawn(bool stale)
    {
        var before = Snapshot(stale);
        if (stale) before = before with { CurrentResponse = before.CurrentResponse! with { DataRevision = "old" } };
        Rejected(PreUploadCheckOutcome.CheckNotCompleted, Evaluate(Withdraw, before));
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond, -1, PreUploadCheckOutcome.PeriodNotOpen)]
    [InlineData(PreUploadCheckOperation.Respond, 0, PreUploadCheckOutcome.Ready)]
    [InlineData(PreUploadCheckOperation.Respond, 9, PreUploadCheckOutcome.Ready)]
    [InlineData(PreUploadCheckOperation.Respond, 10, PreUploadCheckOutcome.PeriodClosed)]
    [InlineData(PreUploadCheckOperation.Respond, 11, PreUploadCheckOutcome.PeriodClosed)]
    [InlineData(PreUploadCheckOperation.Withdraw, -1, PreUploadCheckOutcome.PeriodNotOpen)]
    [InlineData(PreUploadCheckOperation.Withdraw, 0, PreUploadCheckOutcome.Ready)]
    [InlineData(PreUploadCheckOperation.Withdraw, 9, PreUploadCheckOutcome.Ready)]
    [InlineData(PreUploadCheckOperation.Withdraw, 10, PreUploadCheckOutcome.PeriodClosed)]
    [InlineData(PreUploadCheckOperation.Withdraw, 11, PreUploadCheckOutcome.PeriodClosed)]
    public void Window_is_open_inclusive_and_close_exclusive_at_database_time(PreUploadCheckOperation operation, int ticks,
        PreUploadCheckOutcome expected)
    {
        var before = Snapshot(true); before = before with { FirstStage = before.FirstStage! with
        { OpenTime = Now.AddTicks(-ticks).ToOffset(TimeSpan.FromHours(8)), CloseTime = Now.AddTicks(10 - ticks) } };
        var result = Evaluate(operation == PreUploadCheckOperation.Respond ? Respond() : Withdraw, before);
        Assert.Equal(expected, result.Outcome); Assert.Equal(expected == PreUploadCheckOutcome.Ready, result.Transition is not null);
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public void Early_close_stops_both_mutations_without_reversing_completion(PreUploadCheckOperation operation)
    {
        var before = Snapshot(true); before = before with { Config = before.Config! with { State = "CLOSED", ClosedAt = Now } };
        Rejected(PreUploadCheckOutcome.ReportClosed, Evaluate(operation == PreUploadCheckOperation.Respond ? Respond() : Withdraw, before));
        Assert.Equal("COMPLETED", before.Check.State);
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public void Etag_is_exact_and_required_for_both_commands(PreUploadCheckOperation operation)
    {
        var command = operation == PreUploadCheckOperation.Respond ? Respond() : Withdraw;
        Rejected(PreUploadCheckOutcome.VersionConflict, Evaluate(command with { ETag = "old" }, Snapshot(true)));
        Rejected(PreUploadCheckOutcome.InvalidRequest, Evaluate(command with { ETag = " " }, Snapshot(true)));
    }
    [Theory]
    [InlineData("old")]
    [InlineData("版:007 ' \" ")]
    [InlineData("版:007 ' x")]
    public void Respond_requires_exact_data_revision(string revision)
        => Rejected(PreUploadCheckOutcome.DataRevisionConflict, Evaluate(Respond() with { DataRevision = revision }, Snapshot()));
    [Theory]
    [InlineData("null-command")]
    [InlineData("operation")]
    [InlineData("school-name")]
    [InlineData("other-route")]
    [InlineData("empty-data")]
    [InlineData("null-comment")]
    [InlineData("withdraw-data")]
    [InlineData("withdraw-comment")]
    public void Malformed_internal_command_cannot_create_transition(string variant)
    {
        var c = variant switch
        {
            "null-command" => null!, "operation" => Respond() with { Operation = (PreUploadCheckOperation)99 },
            "school-name" => Respond() with { Name = School }, "other-route" => Respond() with { Name = "internalChecks/c01" },
            "empty-data" => Respond() with { DataRevision = " " }, "null-comment" => Respond() with { Comment = null },
            "withdraw-data" => Withdraw with { DataRevision = Data }, _ => Withdraw with { Comment = "" }
        };
        Rejected(PreUploadCheckOutcome.InvalidRequest, Evaluate(c, Snapshot(true)));
    }
    [Theory]
    [InlineData("missing")]
    [InlineData("other-school")]
    [InlineData("other-period")]
    [InlineData("old-revision")]
    [InlineData("future-revision")]
    public void Missing_or_mismatched_submission_history_never_means_unlocked(string variant)
    {
        var h = variant switch { "missing" => null, "other-school" => History with { SchoolName = School.Replace("s01", "s02") },
            "other-period" => History with { SchoolName = School.Replace("p115", "p114") },
            "old-revision" => History with { RequirementRevision = 10 }, _ => History with { RequirementRevision = 12 } };
        Rejected(PreUploadCheckOutcome.DataUnavailable, PreUploadReportCheckPolicy.Evaluate(Respond(), Snapshot(), h));
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public void Historical_submission_allows_school_check_change_during_open_period(PreUploadCheckOperation op)
    {
        var decision = Evaluate(op == PreUploadCheckOperation.Respond ? Respond() : Withdraw,
            Snapshot(true), History with { HasEverSubmitted = true });
        Assert.Equal(PreUploadCheckOutcome.Ready, decision.Outcome);
        Assert.Equal(12, decision.Transition!.RequirementRevision);
    }
    [Fact]
    public void Known_absence_or_removed_assignment_is_not_current_work()
    {
        Rejected(PreUploadCheckOutcome.NotFound, Evaluate(Respond(), null));
        var before = Snapshot(); before = before with { Applicability = before.Applicability! with { ContainsCheck = false } };
        Rejected(PreUploadCheckOutcome.NotFound, Evaluate(Respond(), before));
    }
    [Theory]
    [InlineData("cross-school")]
    [InlineData("cross-period")]
    [InlineData("missing-stage")]
    [InlineData("second-stage")]
    [InlineData("missing-config")]
    [InlineData("second-config")]
    [InlineData("wrong-report")]
    [InlineData("missing-applicability")]
    [InlineData("partial-denominator")]
    [InlineData("missing-history")]
    [InlineData("wrong-history")]
    [InlineData("future-history")]
    [InlineData("invalid-state")]
    [InlineData("invalid-response-pointer")]
    public void Inconsistent_read_dependencies_cannot_be_used_to_write(string variant)
    {
        var s = Snapshot(true);
        s = variant switch {
            "cross-school" => s with { Check = s.Check with { Name = Name.Replace("s01", "s02") } },
            "cross-period" => s with { Check = s.Check with { Name = Name.Replace("p115", "p114") } },
            "missing-stage" => s with { FirstStage = null },
            "second-stage" => s with { FirstStage = s.FirstStage! with { Name = "verificationPeriods/p115/stages/second" } },
            "missing-config" => s with { Config = null }, "second-config" => s with { Config = s.Config! with { Stage = "second" } },
            "wrong-report" => s with { Config = s.Config! with { ReportId = "other" } },
            "missing-applicability" => s with { Applicability = null },
            "partial-denominator" => s with { Applicability = s.Applicability! with { ActualCount = 9 } },
            "missing-history" => s with { CurrentResponse = null },
            "wrong-history" => s with { CurrentResponse = s.CurrentResponse! with { CheckName = Name.Replace("s01", "s02") } },
            "future-history" => s with { CurrentResponse = s.CurrentResponse! with { CreateTime = Now.AddTicks(1) } },
            "invalid-state" => s with { Check = s.Check with { State = "UNKNOWN" } },
            _ => s with { Check = s.Check with { CurrentResponseRevision = 6 } }
        };
        Rejected(PreUploadCheckOutcome.DataUnavailable, Evaluate(Respond(), s));
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public void Requirement_counter_exhaustion_never_wraps(PreUploadCheckOperation op)
    {
        var s = Snapshot(true); s = s with { Check = s.Check with { RequirementRevision = long.MaxValue } };
        Rejected(PreUploadCheckOutcome.DataUnavailable, Evaluate(op == PreUploadCheckOperation.Respond ? Respond() : Withdraw,
            s, History with { RequirementRevision = long.MaxValue }));
    }
    [Fact]
    public void Response_counter_exhaustion_blocks_new_response_but_does_not_block_withdraw()
    {
        var s = Snapshot(true); s = s with { Check = s.Check with { ResponseRevision = long.MaxValue, CurrentResponseRevision = long.MaxValue },
            CurrentResponse = s.CurrentResponse! with { ResponseRevision = long.MaxValue } };
        Rejected(PreUploadCheckOutcome.DataUnavailable, Evaluate(Respond(), s));
        Assert.Equal(long.MaxValue, Evaluate(Withdraw, s).Transition!.ResponseRevision);
    }
}
