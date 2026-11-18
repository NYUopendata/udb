using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Application.Reminders;

namespace IP.Verification.Api.Tests;

public sealed class ReminderCreateServiceTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly VerificationActor Actor = new("issuer", Guid.Parse("2a0b6e86-46c8-4e21-bca2-4ac8f9c6d922"), "worker");
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Explicit_management_grant_records_skip_and_replays_same_request_without_dispatch()
    {
        var journal = new Journal(); var service = Service(BusinessRole.Workgroup, Empty(), journal);
        var request = new CreateReminderRequest(School, Guid.NewGuid());
        var first = await service.CreateAsync(Actor, request);
        var replay = await service.CreateAsync(Actor, request);
        Assert.Equal(ReminderCreateOutcome.Skipped, first.Outcome);
        Assert.Equal(ReminderCreateOutcome.Skipped, replay.Outcome);
        Assert.True(replay.Replayed);
        Assert.Equal(first.Resource!.ReminderId, replay.Resource!.ReminderId);
        Assert.Equal(1, journal.Created);
    }

    [Fact]
    public async Task School_grant_is_denied_and_outstanding_work_waits_for_recipient_policy()
    {
        var request = new CreateReminderRequest(School, Guid.NewGuid());
        var journal = new Journal();
        Assert.Equal(ReminderCreateOutcome.Denied,
            (await Service(BusinessRole.School, Empty(), journal).CreateAsync(Actor, request)).Outcome);
        Assert.Equal(ReminderCreateOutcome.PendingPolicy,
            (await Service(BusinessRole.Workgroup, Pending(), journal).CreateAsync(Actor, request)).Outcome);
        Assert.Equal(0, journal.Created);
    }

    private static ReminderCreateService Service(BusinessRole role, SchoolProgressReadSnapshot snapshot, Journal journal)
        => new(new(new Grants(role)), new Progress(snapshot), journal,
            new(TimeSpan.FromMinutes(5)), new FixedTime());

    private static SchoolProgressReadSnapshot Empty() => new(new(School, 1, 0, [], null), "etag-1", Now,
        new("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-1", null));

    private static SchoolProgressReadSnapshot Pending() => Empty() with
    {
        Facts = new(School, 1, 1, [new(School + "/reportChecks/c1", "r1", 1, CheckProgressState.Pending)],
            new(School, 1, null))
    };

    private sealed class FixedTime : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Grants(BusinessRole role) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, role == BusinessRole.School ? ["s01"] : [],
                [new(role, VerificationOperation.CreateReminder, School, true)]));
    }
    private sealed class Progress(SchoolProgressReadSnapshot snapshot) : ISchoolProgressReadRepository
    {
        public Task<SchoolProgressReadSnapshot?> ReadAsync(string schoolName, CancellationToken token)
            => Task.FromResult<SchoolProgressReadSnapshot?>(snapshot);
    }
    private sealed class Journal : IReminderRequestJournal
    {
        private ReminderRequestReceipt? receipt;
        public int Created { get; private set; }
        public Task<ReminderRequestReceipt?> FindReplayAsync(VerificationActor actor, CreateReminderRequest request, CancellationToken token)
            => Task.FromResult(receipt);
        public Task<ReminderJournalResult> RecordSkippedAsync(VerificationActor actor, CreateReminderRequest request,
            SchoolProgressReadSnapshot snapshot, CancellationToken token)
        {
            Created++;
            receipt = new(Guid.NewGuid(), request.SchoolName, request.RequestId, snapshot.ETag,
                snapshot.Facts.RequirementRevision, "SKIPPED", Now);
            return Task.FromResult(new ReminderJournalResult(ReminderJournalStatus.Committed, receipt));
        }
    }
}
