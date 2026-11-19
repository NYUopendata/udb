using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;

namespace IP.Verification.Api.Tests;

public sealed class ReminderListServiceTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly VerificationActor Actor = new("issuer", Guid.Parse("2a0b6e86-46c8-4e21-bca2-4ac8f9c6d922"), "worker");
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-19T00:00:00Z");

    [Fact]
    public async Task Cursor_bounds_new_records_and_keeps_each_existing_reminder_once()
    {
        var source = Grants(); var repository = new Repository();
        var service = Service(source, repository);
        var first = await service.ListAsync(Actor, new(School));
        Assert.Equal(ReminderListOutcome.Success, first.Outcome);
        Assert.Equal(2, first.Reminders.Count);
        Assert.NotEmpty(first.NextPageToken);
        Assert.Equal(ReminderListOutcome.InvalidRequest,
            (await service.ListAsync(Actor with { Subject = Guid.NewGuid() },
                new(School, PageToken: first.NextPageToken))).Outcome);
        Assert.Equal(1, repository.Reads);

        repository.Rows.Add(Row(0, Now.AddMinutes(1)));
        var second = await service.ListAsync(Actor, new(School, PageToken: first.NextPageToken));
        Assert.Equal(ReminderListOutcome.Success, second.Outcome);
        Assert.Single(second.Reminders);
        Assert.Empty(second.NextPageToken);
        Assert.Equal(Row(3, Now.AddMinutes(-3)).ReminderId.ToString("N"), second.Reminders[0].Name.Split('/')[^1]);
        Assert.Equal(2, repository.Reads);
    }

    [Fact]
    public async Task Denial_or_invalid_cursor_never_reads_the_repository()
    {
        var source = Grants(); var repository = new Repository();
        var service = Service(source, repository);
        source.Grants = [];
        Assert.Equal(ReminderListOutcome.Denied, (await service.ListAsync(Actor, new(School))).Outcome);
        Assert.Equal(0, repository.Reads);
        source.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadReminder, School, true)];
        Assert.Equal(ReminderListOutcome.InvalidRequest,
            (await service.ListAsync(Actor, new(School, PageToken: "invalid"))).Outcome);
        Assert.Equal(0, repository.Reads);
        repository.After = () => source.Grants = [];
        Assert.Equal(ReminderListOutcome.Denied, (await service.ListAsync(Actor, new(School))).Outcome);
        Assert.Equal(1, repository.Reads);
    }

    private static ReminderListService Service(FakeAccessSource source, Repository repository)
        => new(new(source), repository, new AesPageTokenCodec(RandomNumberGenerator.GetBytes(32)),
            new(2, 2, TimeSpan.FromMinutes(5)), new FixedTime());
    private static FakeAccessSource Grants() => new()
    {
        Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadReminder, School, true)]
    };
    private sealed class FixedTime : TimeProvider { public override DateTimeOffset GetUtcNow() => Now.AddDays(1); }

    private static ReminderStatusFact Row(int index, DateTimeOffset time)
        => new(Guid.Parse($"00000000-0000-0000-0000-{index + 1:000000000000}"), School, Guid.NewGuid(),
            "etag", 1, "SKIPPED", 0, "SKIPPED", time, null, null, []);

    private sealed class Repository : IReminderListRepository
    {
        public List<ReminderStatusFact> Rows { get; } = [Row(1, Now.AddMinutes(-1)),
            Row(2, Now.AddMinutes(-2)), Row(3, Now.AddMinutes(-3))];
        public int Reads { get; private set; }
        public Action? After { get; set; }
        public Task<ReminderListRead> ReadAsync(string parent, ReminderListWindow window, CancellationToken token)
        {
            Reads++;
            var selected = Rows.Where(x => window.Upper is null || Position(x).CompareTo(window.Upper) <= 0)
                .Where(x => window.After is null || Position(x).CompareTo(window.After) < 0)
                .OrderByDescending(Position).ToArray();
            var upper = window.Upper ?? (selected.Length == 0 ? null : Position(selected[0]));
            After?.Invoke();
            return Task.FromResult(new ReminderListRead(ReminderListReadStatus.Found,
                new(parent, upper, selected.Take(window.Limit).ToArray(), selected.Length > window.Limit)));
        }
        private static ReminderPosition Position(ReminderStatusFact fact) => new(fact.CreatedAt, fact.ReminderId);
    }
}
