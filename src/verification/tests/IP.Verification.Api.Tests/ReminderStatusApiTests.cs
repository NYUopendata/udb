using System.Text.Json;
using System.Security.Cryptography;
using IP.Verification.Api;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ReminderStatusApiTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly Guid ReminderId = Guid.Parse("028936e0-3a4a-4d97-9d99-cc10318ff43a");
    private static readonly string Path = "/v1/" + School + "/reminders/028936e03a4a4d979d99cc10318ff43a";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-19T00:00:00Z");

    [Fact]
    public async Task Authorized_read_returns_unknown_attempt_without_claiming_delivery()
    {
        await using var fixture = new Fixture();
        using var response = await fixture.Client.GetAsync(Path);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(200, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var resource = json.RootElement;
        Assert.Equal(School + "/reminders/" + ReminderId.ToString("N"), resource.GetProperty("name").GetString());
        Assert.Equal("UNKNOWN", resource.GetProperty("state").GetString());
        Assert.Equal("TIMEOUT", resource.GetProperty("attempts")[0].GetProperty("errorCode").GetString());
        Assert.Equal("trace-unknown", resource.GetProperty("attempts")[0].GetProperty("providerTraceId").GetString());
        Assert.Equal("team@example.invalid", resource.GetProperty("recipientSnapshot").GetProperty("to").GetString());
        Assert.Equal(1, fixture.Repository.Reads);
    }

    [Theory]
    [InlineData(BusinessRole.School, false)]
    [InlineData(BusinessRole.Workgroup, true)]
    public async Task School_role_or_cross_school_grant_cannot_read_reminder(BusinessRole role, bool crossSchool)
    {
        await using var fixture = new Fixture();
        var resource = crossSchool ? School.Replace("s01", "s02", StringComparison.Ordinal) : School;
        fixture.Source.Grants = [new ResourceGrant(role, VerificationOperation.ReadReminder, resource, true)];
        using var response = await fixture.Client.GetAsync(Path);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(403, (int)response.StatusCode);
        Assert.Contains(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(),
            x => x.TryGetProperty("reason", out var reason) && reason.GetString() == "ACCESS_DENIED");
        Assert.Equal(0, fixture.Repository.Reads);
    }

    [Fact]
    public async Task Unconfigured_reminder_runtime_is_unavailable_without_storage_read()
    {
        await using var unconfigured = new Fixture(useRuntime: false);
        using var unavailable = await unconfigured.Client.GetAsync(Path);
        Assert.Equal(503, (int)unavailable.StatusCode);
        Assert.Equal(0, unconfigured.Repository.Reads);
    }

    [Fact]
    public async Task Unsupported_query_is_rejected_without_storage_read()
    {
        await using var configured = new Fixture();
        using var invalid = await configured.Client.GetAsync(Path + "?recipientSnapshot=ignored");
        Assert.Equal(400, (int)invalid.StatusCode);
        Assert.Equal(0, configured.Repository.Reads);
    }

    [Fact]
    public async Task List_route_returns_bounded_page_and_next_page()
    {
        await using var fixture = new Fixture(includeList: true);
        using var first = await fixture.Client.GetAsync("/v1/" + School + "/reminders?pageSize=1");
        using var page = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        var token = page.RootElement.GetProperty("nextPageToken").GetString();
        using var second = await fixture.Client.GetAsync("/v1/" + School + "/reminders?pageSize=1&pageToken=" + Uri.EscapeDataString(token ?? throw new InvalidOperationException("The first page did not issue a cursor.")));
        using var last = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
        Assert.Equal(200, (int)first.StatusCode);
        Assert.Single(page.RootElement.GetProperty("reminders").EnumerateArray());
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Equal(200, (int)second.StatusCode);
        Assert.Single(last.RootElement.GetProperty("reminders").EnumerateArray());
        Assert.Equal("", last.RootElement.GetProperty("nextPageToken").GetString());
        Assert.Equal(2, fixture.ListRepository.Reads);
    }

    [Fact]
    public async Task List_route_rejects_unsupported_filter_before_storage()
    {
        await using var fixture = new Fixture(includeList: true);
        using var invalid = await fixture.Client.GetAsync("/v1/" + School + "/reminders?filter=state%3DFAILED");
        Assert.Equal(400, (int)invalid.StatusCode);
        Assert.Equal(0, fixture.ListRepository.Reads);
    }

    private sealed class Repository : IReminderStatusRepository
    {
        public int Reads { get; private set; }
        public Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid id, CancellationToken token)
        {
            Reads++;
            return Task.FromResult<ReminderStatusFact?>(new(ReminderId, School, Guid.NewGuid(), "etag", 1,
                "OUTSTANDING_CHECKS", 1, "QUEUED", Now, "{\"to\":\"team@example.invalid\"}", "{}",
                [new(Guid.NewGuid(), 1, "UNKNOWN", Now.AddMinutes(1), Now.AddMinutes(2), null, "TIMEOUT", "<mail@example.invalid>",
                    Guid.Parse("11111111-1111-4111-8111-111111111111"), "trace-unknown")]));
        }
    }

    private sealed class ListRepository : IReminderListRepository
    {
        private readonly ReminderStatusFact[] rows = [Skipped(1, Now.AddMinutes(-1)), Skipped(2, Now.AddMinutes(-2))];
        public int Reads { get; private set; }
        public Task<ReminderListRead> ReadAsync(string parent, ReminderListWindow window, CancellationToken token)
        {
            Reads++;
            var selected = rows.Where(x => window.Upper is null || Position(x).CompareTo(window.Upper) <= 0)
                .Where(x => window.After is null || Position(x).CompareTo(window.After) < 0)
                .OrderByDescending(Position).ToArray();
            var upper = window.Upper ?? (selected.Length == 0 ? null : Position(selected[0]));
            return Task.FromResult(new ReminderListRead(ReminderListReadStatus.Found,
                new(parent, upper, selected.Take(window.Limit).ToArray(), selected.Length > window.Limit)));
        }
        private static ReminderPosition Position(ReminderStatusFact row) => new(row.CreatedAt, row.ReminderId);
        private static ReminderStatusFact Skipped(int index, DateTimeOffset time) => new(
            Guid.Parse($"00000000-0000-0000-0000-{index:000000000000}"), School, Guid.NewGuid(), "etag", 1,
            "SKIPPED", 0, "SKIPPED", time, null, null, []);
    }

    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now.AddHours(1); }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IdentityTestFactory identity = new();
        private readonly AesPageTokenCodec codec = new(RandomNumberGenerator.GetBytes(32));
        private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source { get; } = new()
        {
            Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadReminder, School, true)]
        };
        public Repository Repository { get; } = new();
        public ListRepository ListRepository { get; } = new();
        public HttpClient Client { get; }

        public Fixture(bool useRuntime = true, bool includeList = false)
        {
            factory = identity.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>();
                services.AddSingleton<IAccessGrantSource>(Source);
                if (useRuntime)
                {
                    services.RemoveAll<ReminderRuntime>();
                    services.AddScoped(provider => new ReminderRuntime(new(
                        provider.GetRequiredService<ResourceAuthorizer>(), Repository),
                        includeList ? new ReminderListService(provider.GetRequiredService<ResourceAuthorizer>(),
                            ListRepository, codec,
                            new(1, 2, TimeSpan.FromMinutes(5)), new Clock()) : null));
                }
            }));
            Client = factory.CreateClient();
            Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await factory.DisposeAsync();
            await identity.DisposeAsync();
        }
    }
}
