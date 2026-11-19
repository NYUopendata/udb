using System.Data;
using System.Net;
using System.Net.Http.Json;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Configured_patch_updates_legacy_form_serial_and_matching_audit()
    {
        var f = await SeedConfigured("DI_DISABLED");
        var before = (await f.Repository.ReadAsync(f.Name))!;
        await using var host = new Host(new Grants(f.Name, allowUpdate: true), f.Repository, f.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=displayOrder", new { etag = before.ETag, displayOrder = 99 });
        var after = (await f.Repository.ReadAsync(f.Name))!;
        var facts = await UpdateFacts(f.Name);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(99, after.DisplayOrder);
        Assert.NotEqual(before.ETag, after.ETag);
        Assert.NotNull(after.UpdateTime);
        Assert.Equal(before.CreateTime, after.CreateTime);
        Assert.Equal(before.State, after.State);
        Assert.Equal(new UpdateEvidence(2, 1, 1), facts);
    }

    [Fact]
    public async Task Unselected_display_order_is_a_noop_without_version_or_audit_change()
    {
        var f = await SeedConfigured("UPDATE_NOOP");
        var before = (await f.Repository.ReadAsync(f.Name))!;
        await using var host = new Host(new Grants(f.Name, allowUpdate: true), f.Repository, f.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=", new { etag = before.ETag, displayOrder = 99 });
        var after = await f.Repository.ReadAsync(f.Name);
        var facts = await UpdateFacts(f.Name);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(before, after);
        Assert.Equal(new UpdateEvidence(1, 0, 0), facts);
    }

    [Fact]
    public async Task Concurrent_edits_with_one_version_commit_one_update_and_reject_the_other()
    {
        var f = await SeedConfigured("UPDATE_RACE");
        var before = (await f.Repository.ReadAsync(f.Name))!;
        await using var host = new Host(new Grants(f.Name, allowUpdate: true), f.Repository, f.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        var replies = await Task.WhenAll(
            client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = before.ETag, displayOrder = 11 }),
            client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = before.ETag, displayOrder = 22 }));
        using var first = replies[0];
        using var second = replies[1];
        var after = (await f.Repository.ReadAsync(f.Name))!;
        var facts = await UpdateFacts(f.Name);
        Assert.Equal(new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }, replies.Select(x => x.StatusCode).OrderBy(x => x).ToArray());
        Assert.Equal(first.IsSuccessStatusCode ? 11 : 22, after.DisplayOrder);
        Assert.Equal(new UpdateEvidence(2, 1, 1), facts);
    }

    [Fact]
    public async Task Audit_failure_rolls_back_display_order_serial_and_version_and_hides_sql_details()
    {
        var f = await SeedConfigured("UPDATE_FAULT");
        var before = (await f.Repository.ReadAsync(f.Name))!;
        await using var host = new Host(new Grants(f.Name, allowUpdate: true), f.Repository, f.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = before.ETag, displayOrder = 99 });
        var body = await response.Content.ReadAsStringAsync();
        var after = await f.Repository.ReadAsync(f.Name);
        var facts = await UpdateFacts(f.Name);
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("wi06-sensitive-fault", body);
        Assert.Equal(before, after);
        Assert.Equal(new UpdateEvidence(1, 0, 0), facts);
    }

    [Fact]
    public async Task Changing_immutable_section_is_rejected_without_writing()
    {
        var f = await SeedConfigured("UPDATE_BINDING");
        var before = (await f.Repository.ReadAsync(f.Name))!;
        await using var host = new Host(new Grants(f.Name, allowUpdate: true), f.Repository, f.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = before.ETag, section = "second", displayOrder = 99 });
        var after = await f.Repository.ReadAsync(f.Name);
        var facts = await UpdateFacts(f.Name);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, after);
        Assert.Equal(new UpdateEvidence(1, 0, 0), facts);
    }

    private async Task<UpdateEvidence> UpdateFacts(string name)
    {
        var resource = name.Split('/')[3];
        var database = new LegacyConsolidatedSqlDatabase(CreationVariable("VERIFICATION_CONSOLIDATED_CONNECTION"), CreationVariable("VERIFICATION_SQL_MACHINE"));
        await using var connection = await database.OpenAsync();
        using var query = new SqlCommand("""
            SELECT f.QA_OPENDATA_STAT_SERIAL_KEY,
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l WHERE l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l WHERE l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
                 AND l.AFTER_VERSION=f.ROW_VERSION AND l.DISPLAY_ORDER=f.DISPLAY_ORDER
                 AND l.QA_OPENDATA_STAT_SERIAL_KEY=f.QA_OPENDATA_STAT_SERIAL_KEY
                 AND l.ACTOR_SUBJECT IS NOT NULL AND l.BEFORE_VERSION<>l.AFTER_VERSION AND l.CLOSE_REASON IS NULL)
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f WHERE RESOURCE_ID=@resource
            """, connection);
        query.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resource;
        await using var reader = await query.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) throw new InvalidOperationException("Fixture missing.");
        return new(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));
    }
    private sealed record UpdateEvidence(int Serial, int Audits, int MatchingAudits);
}
