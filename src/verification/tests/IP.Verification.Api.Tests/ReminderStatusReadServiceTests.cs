using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;

namespace IP.Verification.Api.Tests;

public sealed class ReminderStatusReadServiceTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly VerificationActor Actor = new("issuer", Guid.Parse("2a0b6e86-46c8-4e21-bca2-4ac8f9c6d922"), "worker");
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Exact_management_read_grant_is_required_before_store_access()
    {
        var id = Guid.NewGuid(); var store = new Store(null);
        var denied = new ReminderStatusReadService(new(new Grants(BusinessRole.School)), store);
        Assert.Equal(ReminderStatusReadOutcome.Denied,
            (await denied.GetAsync(Actor, School + "/reminders/" + id.ToString("N"))).Outcome);
        Assert.Equal(0, store.Reads);
    }

    [Fact]
    public async Task Unknown_attempt_remains_distinct_from_failure_and_delivery()
    {
        var id = Guid.NewGuid();
        var fact = UnknownFact(id);
        var store = new Store(fact);
        var service = new ReminderStatusReadService(new(new Grants(BusinessRole.Workgroup)), store);
        var result = await service.GetAsync(Actor, School + "/reminders/" + id.ToString("N"));
        Assert.Equal(ReminderStatusReadOutcome.Success, result.Outcome);
        Assert.Equal("UNKNOWN", result.Resource!.Status);
        Assert.Equal("TIMEOUT", Assert.Single(result.Resource.Attempts).ErrorCode);
        Assert.Equal(1, store.Reads);
    }

    [Fact]
    public async Task Invalid_recipient_snapshot_is_not_returned_as_a_reminder()
    {
        var id = Guid.NewGuid();
        var fact = UnknownFact(id);
        var corrupt = new ReminderStatusReadService(new(new Grants(BusinessRole.Workgroup)),
            new Store(fact with { RecipientSnapshotJson = "[]" }));
        Assert.Equal(ReminderStatusReadOutcome.DataUnavailable,
            (await corrupt.GetAsync(Actor, School + "/reminders/" + id.ToString("N"))).Outcome);
    }

    private static ReminderStatusFact UnknownFact(Guid id) => new(id, School, Guid.NewGuid(), "etag", 1,
        "OUTSTANDING_CHECKS", 1, "QUEUED", Now, "{}", "{}",
        [new(Guid.NewGuid(), 1, "UNKNOWN", Now.AddMinutes(1), Now.AddMinutes(2), null, "TIMEOUT", null)]);

    private sealed class Grants(BusinessRole role) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, role == BusinessRole.School ? ["s01"] : [],
                [new(role, VerificationOperation.ReadReminder, School, true)]));
    }

    private sealed class Store(ReminderStatusFact? fact) : IReminderStatusRepository
    {
        public int Reads { get; private set; }
        public Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid id, CancellationToken token)
        { Reads++; return Task.FromResult(fact); }
    }
}
