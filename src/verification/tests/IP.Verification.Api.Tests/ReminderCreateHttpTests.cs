using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Api;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Application.Reminders;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ReminderCreateHttpTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-19T00:00:00Z");

    [Fact]
    public async Task Completed_school_records_skipped_reminder_once_and_replay_returns_the_same_resource()
    {
        await using var f = new Fixture(); var requestId = Guid.NewGuid();
        using var first = await f.Client.PostAsJsonAsync(f.Path(requestId), new { });
        Assert.Equal(200, (int)first.StatusCode);
        Assert.True(first.Headers.CacheControl?.NoStore);
        using var body = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        Assert.Equal("SKIPPED", body.RootElement.GetProperty("state").GetString());
        Assert.Equal("SKIPPED", body.RootElement.GetProperty("reason").GetString());
        Assert.Equal(0, body.RootElement.GetProperty("outstandingCheckCount").GetInt32());
        Assert.Empty(body.RootElement.GetProperty("attempts").EnumerateArray());
        Assert.Equal(requestId.ToString("D"), body.RootElement.GetProperty("requestId").GetString());
        using var replay = await f.Client.PostAsJsonAsync(f.Path(requestId), new { });
        Assert.Equal(200, (int)replay.StatusCode);
        using var second = JsonDocument.Parse(await replay.Content.ReadAsStringAsync());
        Assert.Equal(body.RootElement.GetProperty("name").GetString(), second.RootElement.GetProperty("name").GetString());
        Assert.Equal(1, f.Journal.Writes);
    }

    [Fact]
    public async Task School_cannot_create_a_reminder()
    {
        await using var f = new Fixture(); var id = Guid.NewGuid();
        f.Access.Grants = [new(BusinessRole.School, VerificationOperation.CreateReminder, School, true)];
        using var denied = await f.Client.PostAsJsonAsync(f.Path(id), new { });
        Assert.Equal(403, (int)denied.StatusCode);
        Assert.Equal(0, f.Journal.Writes);
    }

    [Fact]
    public async Task Outstanding_work_remains_pending_policy_without_queueing_mail()
    {
        await using var f = new Fixture();
        f.Progress.Snapshot = Pending();
        using var pending = await f.Client.PostAsJsonAsync(f.Path(Guid.NewGuid()), new { });
        Assert.Equal(503, (int)pending.StatusCode);
        using var body = JsonDocument.Parse(await pending.Content.ReadAsStringAsync());
        Assert.Contains(body.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(),
            x => x.TryGetProperty("reason", out var reason) && reason.GetString() == "REMINDER_POLICY_PENDING");
        Assert.Equal(0, f.Journal.Writes);
    }

    private static SchoolProgressReadSnapshot Empty() => new(new(School, 1, 0, [], null), "etag-1", Now,
        new("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-1", null));
    private static SchoolProgressReadSnapshot Pending() => Empty() with
    {
        Facts = new(School, 1, 1, [new(School + "/reportChecks/c1", "r1", 1, CheckProgressState.Pending)],
            new(School, 1, null))
    };

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IdentityTestFactory identity = new();
        private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Access { get; } = new()
        {
            Grants = [new(BusinessRole.Workgroup, VerificationOperation.CreateReminder, School, true)]
        };
        public ProgressRead Progress { get; } = new() { Snapshot = Empty() };
        public Journal Journal { get; } = new();
        public HttpClient Client { get; }
        public Fixture()
        {
            factory = identity.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>(); services.AddSingleton<IAccessGrantSource>(Access);
                services.RemoveAll<ReminderRuntime>();
                services.AddScoped(provider => new ReminderRuntime(null, null,
                    new(new(provider.GetRequiredService<IAccessGrantSource>()), Progress, Journal,
                        new(TimeSpan.FromMinutes(5)), new FixedTime())));
            }));
            Client = factory.CreateClient();
            Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }
        public string Path(Guid id) => "/v1/" + School + "/reminders?requestId=" + id.ToString("D");
        public async ValueTask DisposeAsync() { Client.Dispose(); await factory.DisposeAsync(); await identity.DisposeAsync(); }
    }
    private sealed class FixedTime : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class ProgressRead : ISchoolProgressReadRepository
    {
        public SchoolProgressReadSnapshot Snapshot = null!;
        public Task<SchoolProgressReadSnapshot?> ReadAsync(string schoolName, CancellationToken token)
            => Task.FromResult<SchoolProgressReadSnapshot?>(Snapshot);
    }
    private sealed class Journal : IReminderRequestJournal
    {
        private ReminderRequestReceipt? receipt;
        public int Writes;
        public Task<ReminderRequestReceipt?> FindReplayAsync(VerificationActor actor, CreateReminderRequest request,
            CancellationToken token) => Task.FromResult(receipt is { } existing && existing.RequestId == request.RequestId
                ? existing : null);
        public Task<ReminderJournalResult> RecordSkippedAsync(VerificationActor actor, CreateReminderRequest request,
            SchoolProgressReadSnapshot snapshot, CancellationToken token)
        {
            Writes++;
            receipt = new(Guid.NewGuid(), request.SchoolName, request.RequestId, snapshot.ETag,
                snapshot.Facts.RequirementRevision, "SKIPPED", Now);
            return Task.FromResult(new ReminderJournalResult(ReminderJournalStatus.Committed, receipt));
        }
    }
}
