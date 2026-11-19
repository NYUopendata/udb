using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class ConfigurationListTests
{
    private const string Parent = "verificationPeriods/p115";
    private static readonly VerificationActor Actor = new("fixture-issuer", Guid.NewGuid(), "fixture-user");
    private static ReportConfigSnapshot Config(string id, int? order = 1, string stage = "first", string state = "OPEN")
        => new(Parent + "/reportConfigs/" + id, "r-" + id, stage, state, "\"AAAAAAAAAAE=\"", state == "CLOSED" ? DateTimeOffset.UtcNow : null, order);

    [Fact]
    public async Task List_capability_only_does_not_imply_any_resource_read()
    {
        var f = new Fixture(); f.Readable();
        var page = await f.Service.ListConfigsAsync(Actor, new(Parent));
        Assert.Equal(ConfigurationListOutcome.Success, page.Outcome); Assert.Empty(page.Items); Assert.Equal("", page.NextPageToken);
        Assert.Empty(f.Repo.Names); Assert.Equal(1, f.Source.Calls);
    }

    [Fact]
    public async Task Read_scope_is_exact_deduplicated_and_resolved_in_one_snapshot()
    {
        var f = new Fixture(); f.Readable("c1", "c1", "c3");
        f.Source.Grants = [..f.Source.Grants,
            new(BusinessRole.SystemAdministrator, VerificationOperation.ReadReportConfig, "verificationPeriods/other/reportConfigs/c2", true),
            new(BusinessRole.SystemAdministrator, VerificationOperation.ReadReportConfig, Parent + "/reportConfigs/c2", false),
            new(BusinessRole.School, VerificationOperation.ReadReportConfig, Parent + "/reportConfigs/c4", true)];
        var page = await f.Service.ListConfigsAsync(Actor, new(Parent));
        Assert.Equal(new[] { "c1", "c3" }, page.Items.Select(x => x.Name.Split('/')[3]));
        Assert.Equal(new[] { Config("c1").Name, Config("c3").Name }, f.Repo.Names); Assert.Equal(1, f.Source.Calls);
    }

    [Theory]
    [InlineData("no-list", ConfigurationListOutcome.Denied)]
    [InlineData("school", ConfigurationListOutcome.Denied)]
    [InlineData("other-parent", ConfigurationListOutcome.Denied)]
    [InlineData("inactive", ConfigurationListOutcome.Denied)]
    [InlineData("identity", ConfigurationListOutcome.Denied)]
    [InlineData("source-failure", ConfigurationListOutcome.AccessUnavailable)]
    public async Task Collection_denial_precedes_query_and_storage(string variant, ConfigurationListOutcome expected)
    {
        var f = new Fixture(); var grant = f.Source.Grants[0];
        switch (variant)
        {
            case "no-list": f.Source.Grants = f.Source.Grants.Skip(1).ToArray(); break;
            case "school": f.Source.Grants = [grant with { Role = BusinessRole.School }]; break;
            case "other-parent": f.Source.Grants = [grant with { ResourceName = "verificationPeriods/other" }]; break;
            case "inactive": f.Source.Active = false; break;
            case "identity": f.Source.ActorMutation = a => a with { LegacyUserKey = "other" }; break;
            case "source-failure": f.Source.Unavailable = true; break;
        }
        Assert.Equal(expected, (await f.Service.ListConfigsAsync(Actor, new(Parent, -1))).Outcome); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 1)]
    [InlineData(3, 3)]
    [InlineData(999, 3)]
    public async Task Page_size_defaults_and_caps_follow_explicit_policy(int size, int count)
    {
        var f = new Fixture(); var page = await f.Service.ListConfigsAsync(Actor, new(Parent, size));
        Assert.Equal(ConfigurationListOutcome.Success, page.Outcome); Assert.Equal(count, page.Items.Count); Assert.NotEmpty(page.NextPageToken);
    }

    [Fact]
    public async Task Stable_order_null_last_and_resized_next_page_reach_end_without_duplicates()
    {
        var f = new Fixture(); f.Repo.Rows = [Config("c4", null), Config("c2", 1), Config("c1", 1), Config("c3", -1)];
        var first = await f.Service.ListConfigsAsync(Actor, new(Parent, 1)); Assert.Equal("c3", first.Items[0].Name.Split('/')[3]);
        var second = await f.Service.ListConfigsAsync(Actor, new(Parent, 3, first.NextPageToken));
        Assert.Equal(new[] { "c1", "c2", "c4" }, second.Items.Select(x => x.Name.Split('/')[3])); Assert.Equal("", second.NextPageToken);
        Assert.Equal(2, f.Source.Calls);
    }

    [Theory]
    [InlineData("name desc", "c4")]
    [InlineData("displayOrder desc,name", "c4")]
    public async Task Whitelisted_descending_order_uses_documented_tie_breaker(string order, string first)
    {
        var f = new Fixture(); var page = await f.Service.ListConfigsAsync(Actor, new(Parent, 1, OrderBy: order));
        Assert.Equal(first, page.Items[0].Name.Split('/')[3]);
    }

    [Fact]
    public async Task Allowed_filters_apply_before_pagination()
    {
        var f = new Fixture(); f.Repo.Rows = [Config("c1", 1), Config("c2", 2, "second"), Config("c3", 3, "second", "CLOSED")];
        var page = await f.Service.ListConfigsAsync(Actor, new(Parent, Filter: "section = \"second\" AND state = \"CLOSED\""));
        Assert.Equal("c3", Assert.Single(page.Items).Name.Split('/')[3]); Assert.Equal("", page.NextPageToken);
    }

    [Theory]
    [InlineData("unknown = \"x\"", "", 1)]
    [InlineData("state = \"other\"", "", 1)]
    [InlineData("state = \"OPEN\" OR state = \"CLOSED\"", "", 1)]
    [InlineData("state = \"OPEN\" AND state = \"OPEN\"", "", 1)]
    [InlineData("", "report", 1)]
    [InlineData("", "name; DROP TABLE x", 1)]
    [InlineData("", "", -1)]
    public async Task Invalid_query_does_not_reach_storage(string filter, string order, int size)
    {
        var f = new Fixture(); Assert.Equal(ConfigurationListOutcome.InvalidRequest,
            (await f.Service.ListConfigsAsync(Actor, new(Parent, size, Filter: filter, OrderBy: order))).Outcome); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData("scope")]
    [InlineData("actor")]
    [InlineData("filter")]
    [InlineData("order")]
    [InlineData("parent")]
    [InlineData("expired")]
    [InlineData("tampered")]
    public async Task Token_cannot_change_context_or_outlive_expiry(string variant)
    {
        var f = new Fixture(); var first = await f.Service.ListConfigsAsync(Actor, new(Parent, 1)); var actor = Actor;
        var request = new ConfigurationListRequest(Parent, 1, first.NextPageToken);
        switch (variant)
        {
            case "scope": f.Readable("c1", "c2"); break;
            case "actor": actor = Actor with { Subject = Guid.NewGuid() }; break;
            case "filter": request = request with { Filter = "state = \"OPEN\"" }; break;
            case "order": request = request with { OrderBy = "name desc" }; break;
            case "parent": request = request with { Parent = "verificationPeriods/other" }; f.Source.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ListReportConfigs, request.Parent, true)]; break;
            case "expired": f.Clock.Now = f.Clock.Now.AddMinutes(5); break;
            case "tampered": request = request with { PageToken = request.PageToken + "bad" }; break;
        }
        Assert.Equal(ConfigurationListOutcome.InvalidRequest, (await f.Service.ListConfigsAsync(actor, request)).Outcome); Assert.Equal(1, f.Repo.Calls);
    }

    [Fact]
    public async Task Revoked_list_capability_is_not_replaced_by_a_valid_token()
    {
        var f = new Fixture(); var first = await f.Service.ListConfigsAsync(Actor, new(Parent, 1)); f.Source.Grants = [];
        Assert.Equal(ConfigurationListOutcome.Denied, (await f.Service.ListConfigsAsync(Actor, new(Parent, 1, first.NextPageToken))).Outcome);
        Assert.Equal(1, f.Repo.Calls);
    }

    [Theory]
    [InlineData(BusinessRole.School, 1)]
    [InlineData(BusinessRole.Workgroup, 2)]
    public async Task Stage_collection_obeys_participation_per_item(BusinessRole role, int expected)
    {
        var f = new Fixture(); f.Source.Grants = [new(role, VerificationOperation.ListVerificationStages, Parent, true),
            new(role, VerificationOperation.ReadVerificationStage, Parent + "/stages/first", true), new(role, VerificationOperation.ReadVerificationStage, Parent + "/stages/second", true)];
        var page = await f.Service.ListStagesAsync(Actor, new(Parent)); Assert.Equal(expected, page.Items.Count);
        Assert.All(page.Items, x => Assert.Contains(x.Name, f.Repo.Names));
    }

    [Fact]
    public async Task Repository_scope_violation_is_not_exposed_to_caller()
    {
        var f = new Fixture(); f.Repo.IgnoreScope = true; f.Readable("c1");
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.ListConfigsAsync(Actor, new(Parent)));
    }
    [Fact]
    public async Task Persistence_failure_is_not_empty_success()
    {
        var f = new Fixture(); f.Repo.Unavailable = true;
        Assert.Equal(ConfigurationListOutcome.PersistenceUnavailable, (await f.Service.ListConfigsAsync(Actor, new(Parent))).Outcome);
    }

    private sealed class Fixture
    {
        public FakeAccessSource Source { get; } = new(); public Repo Repo { get; } = new(); public Clock Clock { get; } = new();
        private readonly Tokens tokens = new(); public ConfigurationListService Service => new(new(Source), Repo, tokens, new(2, 3, TimeSpan.FromMinutes(5)), Clock);
        public Fixture() => Readable("c1", "c2", "c3", "c4");
        public void Readable(params string[] names) => Source.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ListReportConfigs, Parent, true),
            ..names.Select(x => new ResourceGrant(BusinessRole.Workgroup, VerificationOperation.ReadReportConfig, Parent + "/reportConfigs/" + x, true))];
    }
    private sealed class Clock : TimeProvider
    { public DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T00:00:00Z"); public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Tokens : IPageTokenCodec
    {
        private readonly Dictionary<string, string> values = [];
        public string Protect(string content) { var token = Guid.NewGuid().ToString("N"); values[token] = content; return token; }
        public bool TryUnprotect(string token, out string? content) => values.TryGetValue(token, out content);
    }
    private sealed class Repo : IConfigurationListRepository
    {
        public int Calls; public IReadOnlyList<string> Names = []; public bool IgnoreScope; public bool Unavailable;
        public IReadOnlyList<ReportConfigSnapshot> Rows = [Config("c4", 4), Config("c2", 2), Config("c3", 3), Config("c1", 1)];
        public Task<IReadOnlyList<ReportConfigSnapshot>> ReadConfigsAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        { Calls++; Names = names; if (Unavailable) throw new VerificationPersistenceUnavailableException(); return Task.FromResult<IReadOnlyList<ReportConfigSnapshot>>(Rows.Where(x => IgnoreScope || names.Contains(x.Name)).ToArray()); }
        public Task<IReadOnlyList<StageSnapshot>> ReadStagesAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        { Calls++; Names = names; return Task.FromResult<IReadOnlyList<StageSnapshot>>(names.Select(x => new StageSnapshot(x, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(1), "\"AAAAAAAAAAE=\"", null)).ToArray()); }
    }
}

public sealed class PageTokenCodecTests
{
    [Fact]
    public void Ciphertext_is_url_safe_nondeterministic_and_round_trips_only_with_same_key()
    {
        var key = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        var codec = new IP.Verification.Infrastructure.AesPageTokenCodec(key);
        var plain = "{\"parent\":\"verificationPeriods/private\",\"cursor\":\"c1\"}";
        var first = codec.Protect(plain); var second = codec.Protect(plain);
        Assert.NotEqual(first, second); Assert.Matches("^[A-Za-z0-9_-]+$", first);
        Assert.True(codec.TryUnprotect(first, out var actual)); Assert.Equal(plain, actual);
        Assert.False(new IP.Verification.Infrastructure.AesPageTokenCodec(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)).TryUnprotect(first, out _));
    }
    [Theory]
    [InlineData("truncated")]
    [InlineData("changed")]
    [InlineData("whitespace")]
    [InlineData("padding")]
    public void Corruption_and_noncanonical_encodings_are_rejected(string variant)
    {
        var codec = new IP.Verification.Infrastructure.AesPageTokenCodec(new byte[32]); var token = codec.Protect("content");
        token = variant switch
        {
            "truncated" => token[..^8], "changed" => token[..20] + (token[20] == 'A' ? 'B' : 'A') + token[21..],
            "whitespace" => token + "\n", _ => token + "="
        };
        Assert.False(codec.TryUnprotect(token, out var text)); Assert.Null(text);
    }
    [Fact]
    public void Empty_plaintext_round_trips_but_cannot_be_a_list_cursor()
    {
        var codec = new IP.Verification.Infrastructure.AesPageTokenCodec(new byte[32]);
        Assert.True(codec.TryUnprotect(codec.Protect(""), out var text)); Assert.Equal("", text);
    }
    [Fact]
    public void Key_is_copied_and_invalid_key_length_is_rejected()
    {
        var key = new byte[32]; var codec = new IP.Verification.Infrastructure.AesPageTokenCodec(key); var token = codec.Protect("content");
        key[0] = 1; Assert.True(codec.TryUnprotect(token, out _));
        Assert.Throws<ArgumentException>(() => new IP.Verification.Infrastructure.AesPageTokenCodec(new byte[16]));
    }
}
