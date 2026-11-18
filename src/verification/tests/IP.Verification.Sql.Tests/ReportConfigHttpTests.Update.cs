using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Sql.Tests;

public sealed partial class ReportConfigHttpTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Patch_uses_real_di_sql_and_get_returns_same_time_version_and_school_facts(bool second)
    {
        await using var f = await Fixture.Create(); var name = second ? f.Second : f.Name; f.Source.Resource = name; f.Source.AllowRead = true; f.Source.AllowUpdate = true;
        var before = await f.BusinessRows(); var old = (await f.Configs.ReadAsync(name))!;
        using var response = await f.Client.PatchAsJsonAsync("/v1/" + name + "?updateMask=displayOrder", new { etag = old.ETag, displayOrder = -9, name = "other", actor = "spoof", state = "CLOSED", section = "bad" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        var updated = await Json(response); Assert.Equal(-9, updated.GetProperty("displayOrder").GetInt32()); Assert.Equal("OPEN", updated.GetProperty("state").GetString());
        Assert.Equal(second ? "second" : "first", updated.GetProperty("section").GetString()); Assert.False(updated.TryGetProperty("createTime", out _)); Assert.True(updated.TryGetProperty("updateTime", out _));
        using var get = await f.Client.GetAsync("/v1/" + name); Assert.Equal(HttpStatusCode.OK, get.StatusCode); Assert.Equal(await response.Content.ReadAsStringAsync(), await get.Content.ReadAsStringAsync());
        Assert.Equal(before, await f.BusinessRows()); Assert.Equal(1, await UpdateAudits(f));
        Assert.Equal(1, await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='UpdateReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%' AND ActorSubject='11111111-1111-1111-1111-111111111111' AND LegacyUserKey=N'http-user' AND JSON_VALUE(Reason,'$.newDisplayOrder')='-9'"));
        using var scope = f.Factory.Services.CreateScope(); Assert.IsType<SqlReportConfigUpdateRepository>(scope.ServiceProvider.GetRequiredService<IReportConfigUpdateRepository>());
        using var close = await f.Client.PostAsJsonAsync("/v1/" + name + ":close", await f.Body(name)); Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        var closed = (await f.Configs.ReadAsync(name))!;
        using var afterClose = await f.Client.PatchAsJsonAsync("/v1/" + name, new { etag = closed.ETag, displayOrder = 11 }); Assert.Equal(HttpStatusCode.OK, afterClose.StatusCode);
        var current = (await f.Configs.ReadAsync(name))!; Assert.Equal("CLOSED", current.State); Assert.Equal(closed.ClosedAt, current.ClosedAt); Assert.Equal(before, await f.BusinessRows());
    }

    [Theory]
    [InlineData("", 33, false, null)]
    [InlineData("*", null, true, 0)]
    [InlineData("displayOrder", null, true, 0)]
    public async Task Patch_empty_and_reset_masks_preserve_their_meaning_in_real_sql(string mask, int? supplied, bool changed, int? expected)
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = true; var old = (await f.Configs.ReadAsync(f.Name))!; var rows = await f.BusinessRows();
        using var response = await f.Client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=" + Uri.EscapeDataString(mask), new { etag = old.ETag, displayOrder = supplied });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); var current = (await f.Configs.ReadAsync(f.Name))!;
        Assert.Equal(expected, current.DisplayOrder); Assert.Equal(changed, current.ETag != old.ETag); Assert.Equal(changed ? 1 : 0, await UpdateAudits(f));
        if (!changed) Assert.Equal(old, current);
        using var noop = await f.Client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=", new { etag = current.ETag, displayOrder = -999 });
        Assert.Equal(HttpStatusCode.OK, noop.StatusCode); Assert.Equal(current, await f.Configs.ReadAsync(f.Name)); Assert.Equal(changed ? 1 : 0, await UpdateAudits(f)); Assert.Equal(rows, await f.BusinessRows());
    }

    [Fact]
    public async Task Patch_immutable_conflict_and_stale_noop_leave_committed_state_unchanged()
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = true; var old = (await f.Configs.ReadAsync(f.Name))!;
        using var wrong = await f.Client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=section", new { etag = old.ETag, section = "second" });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode); await AssertReason(wrong, "REQUEST_INVALID"); Assert.Equal(old, await f.Configs.ReadAsync(f.Name));
        using var ok = await f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 7 }); Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        var current = await f.Configs.ReadAsync(f.Name);
        using var stale = await f.Client.PatchAsJsonAsync("/v1/" + f.Name + "?updateMask=", new { etag = old.ETag }); Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode); await AssertReason(stale, "ETAG_MISMATCH");
        Assert.Equal(current, await f.Configs.ReadAsync(f.Name)); Assert.Equal(1, await UpdateAudits(f));
    }

    [Fact]
    public async Task Concurrent_patch_requests_with_one_etag_have_one_success_and_one_conflict()
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = true; var old = (await f.Configs.ReadAsync(f.Name))!;
        var responses = await Task.WhenAll(f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 8 }), f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 9 }));
        try { Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK); Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict); Assert.Equal(1, await UpdateAudits(f)); }
        finally { foreach (var response in responses) response.Dispose(); }
    }

    [Fact]
    public async Task Patch_audit_failure_returns_safe_error_and_rolls_back_before_manual_retry()
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = true; var old = (await f.Configs.ReadAsync(f.Name))!;
        await f.Execute("CREATE TRIGGER verification.wi07_patch_fault ON verification.AuditEvent AFTER INSERT AS BEGIN THROW 51033,'secret-sentinel patch fault',1; END");
        try
        {
            using var failed = await f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 3 }); Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
            var text = await failed.Content.ReadAsStringAsync(); Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text);
        }
        finally { await f.Execute("DROP TRIGGER verification.wi07_patch_fault"); }
        Assert.Equal(old, await f.Configs.ReadAsync(f.Name)); Assert.Equal(0, await UpdateAudits(f));
        using var retry = await f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 3 }); Assert.Equal(HttpStatusCode.OK, retry.StatusCode); Assert.Equal(1, await UpdateAudits(f));
    }

    [Theory]
    [InlineData("school", 403)]
    [InlineData("close-only", 403)]
    [InlineData("other-period", 403)]
    [InlineData("revoked", 403)]
    [InlineData("session", 401)]
    [InlineData("no-token", 401)]
    public async Task Patch_identity_and_reauthorization_failures_cannot_write(string fault, int expected)
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = fault != "close-only"; var old = await f.Configs.ReadAsync(f.Name); var before = await f.BusinessRows();
        if (fault == "school") f.Source.Role = Application.Authorization.BusinessRole.School;
        if (fault == "other-period") f.Source.Resource = "verificationPeriods/other/reportConfigs/c1";
        if (fault == "revoked") f.Source.RevokeAfterFirstLookup = true;
        if (fault == "session") f.Factory.SessionActive = false;
        if (fault == "no-token") f.Client.DefaultRequestHeaders.Authorization = null;
        using var response = await f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old!.ETag, displayOrder = 3 }); Assert.Equal(expected, (int)response.StatusCode);
        Assert.Equal(old, await f.Configs.ReadAsync(f.Name)); Assert.Equal(0, await UpdateAudits(f)); Assert.Equal(before, await f.BusinessRows());
    }

    [Fact]
    public async Task Patch_known_missing_target_returns_404_without_creating_it()
    {
        await using var f = await Fixture.Create(); f.Source.AllowUpdate = true; f.Source.Resource = f.Name.Replace("/c1", "/missing");
        using var response = await f.Client.PatchAsJsonAsync("/v1/" + f.Source.Resource, new { etag = "\"AAAAAAAAAAE=\"", displayOrder = 3 });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode); await AssertReason(response, "RESOURCE_NOT_FOUND"); Assert.Null(await f.Configs.ReadAsync(f.Source.Resource)); Assert.Equal(0, await UpdateAudits(f));
    }

    [Fact]
    public async Task Cancelled_patch_after_pending_update_does_not_commit_without_audit()
    {
        await using var f = await Fixture.Create(); f.Source.AllowRead = true; f.Source.AllowUpdate = true;
        using var warmup = await f.Client.GetAsync("/v1/" + f.Name); Assert.Equal(HttpStatusCode.OK, warmup.StatusCode);
        var old = (await f.Configs.ReadAsync(f.Name))!;
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!);
        await using var c = await db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var hold = c.CreateCommand()) { hold.Transaction = t; hold.CommandText = "SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)"; await hold.ExecuteScalarAsync(); }
        using var cancel = new CancellationTokenSource(); var pending = f.Client.PatchAsJsonAsync("/v1/" + f.Name, new { etag = old.ETag, displayOrder = 19 }, cancel.Token);
        try
        {
            var observed = false; var end = DateTime.UtcNow.AddSeconds(10);
            while (!pending.IsCompleted && DateTime.UtcNow < end)
            {
                if (Equals(19, await f.Scalar("SELECT DisplayOrder FROM verification.ReportConfig WITH(READUNCOMMITTED) WHERE PeriodId=@period AND ConfigId='c1'"))) { observed = true; break; }
                await Task.Delay(10);
            }
            Assert.True(observed, "PATCH did not reach the pending SQL update."); cancel.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        }
        finally { cancel.Cancel(); await t.RollbackAsync(); try { using var response = await pending; } catch (OperationCanceledException) { } }
        Assert.Equal(old, await f.Configs.ReadAsync(f.Name)); Assert.Equal(0, await UpdateAudits(f));
    }

    private static async Task<int> UpdateAudits(Fixture f) => (int)(await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='UpdateReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%'"))!;
}
