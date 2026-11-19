using System.Net;
using System.Net.Http.Json;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Configured_create_and_replay_use_the_owned_legacy_sequence_once()
    {
        await using var fixture = CreationFixture("DI_CREATE", configured: true);
        var before = await CreationFacts(fixture);
        using var first = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        using var replay = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        var firstBody = await first.Content.ReadAsStringAsync();
        var replayBody = await replay.Content.ReadAsStringAsync();
        var after = await CreationFacts(fixture);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(firstBody, replayBody);
        Assert.Equal(before.Sequence + 1, after.Sequence);
        Assert.Equal(1, after.Forms);
        Assert.Equal(1, after.Audits);
    }

    [Fact]
    public async Task Configured_duplicate_business_form_returns_conflict_without_another_allocation()
    {
        await using var fixture = CreationFixture("DI_DUPLICATE", configured: true);
        using var first = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        var beforeDuplicate = await CreationFacts(fixture);
        var duplicatePath = fixture.Path.Split('?')[0] + "?reportConfigId=another&requestId=" + Guid.NewGuid().ToString("D");
        using var duplicate = await fixture.Client.PostAsJsonAsync(duplicatePath, fixture.Body);
        var body = await duplicate.Content.ReadAsStringAsync();
        var after = await CreationFacts(fixture);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Contains("REPORT_CONFIG_EXISTS", body);
        Assert.Equal(beforeDuplicate.Sequence, after.Sequence);
        Assert.Equal(1, after.Forms);
        Assert.Equal(1, after.Audits);
    }

    [Fact]
    public async Task Configured_expired_period_returns_policy_error_without_writes()
    {
        await using var fixture = CreationFixture("HTTP_EXPIRED", configured: true);
        var before = await CreationFacts(fixture);
        using var response = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        var body = await response.Content.ReadAsStringAsync();
        var after = await CreationFacts(fixture);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("PERIOD_CLOSED", body);
        Assert.Equal(before.Sequence, after.Sequence);
        Assert.Equal(0, after.Forms);
        Assert.Equal(0, after.Audits);
    }
}
