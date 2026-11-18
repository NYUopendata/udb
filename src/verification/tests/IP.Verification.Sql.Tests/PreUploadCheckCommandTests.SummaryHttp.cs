using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task ProductSummary_http_uses_full_school_sql_assignment_and_returns_complete_current_content()
    {
        await using var f = await Fixture.Create(); await SummaryTen(f);
        for (var i = 1; i <= 9; i++) await SummaryRespond(f, "c" + i);
        var parent = SummaryParent(f); var access = new CommandAccess(parent) { Operation = VerificationOperation.DownloadSignatureSummary };
        await using var host = new HistoryHttpHost(f, access); using var client = host.Client();
        await HistoryHttp(client, parent + "/summary", 400, "CHECKS_INCOMPLETE");
        await SummaryRespond(f, "c10", " 原問題\r\n😀 "); var before = await f.Facts();
        var body = await HistoryHttp(client, parent + "/summary");
        Assert.Equal(parent + "/summary", body.GetProperty("name").GetString());
        Assert.Equal(10, body.GetProperty("entries").GetArrayLength());
        var last = Assert.Single(body.GetProperty("entries").EnumerateArray(), x => x.GetProperty("reportCheck").GetString() == parent + "/reportChecks/c10");
        Assert.Equal(" 原問題\r\n😀 ", last.GetProperty("comment").GetString()); Assert.Equal("資料:1", last.GetProperty("dataRevision").GetString());
        Assert.False(last.TryGetProperty("actor", out _));
        using var scope = host.Services.CreateScope(); Assert.IsType<SqlVerificationSummaryReadRepository>(scope.ServiceProvider.GetRequiredService<IVerificationSummaryReadRepository>());
        Assert.Equal(body.GetProperty("etag").GetString(), (await HistoryHttp(client, parent + "/summary")).GetProperty("etag").GetString());
        Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task ProductSummary_http_reads_current_state_after_withdrawal_and_new_response()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f); var parent = SummaryParent(f);
        var access = new CommandAccess(parent) { Operation = VerificationOperation.DownloadSignatureSummary };
        await using var host = new HistoryHttpHost(f, access); using var client = host.Client();
        var first = await HistoryHttp(client, parent + "/summary");
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
        await HistoryHttp(client, parent + "/summary", 400, "CHECKS_INCOMPLETE");
        await SummaryRespond(f, "c1", "重新確認"); var second = await HistoryHttp(client, parent + "/summary");
        Assert.NotEqual(first.GetProperty("etag").GetString(), second.GetProperty("etag").GetString());
        Assert.Equal(3, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }

    [Fact]
    public async Task ProductSummary_http_revocation_during_sql_read_prevents_summary_disclosure()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f); var parent = SummaryParent(f);
        var access = new CommandAccess(parent) { Operation = VerificationOperation.DownloadSignatureSummary };
        await using var host = new HistoryHttpHost(f, access); using var client = host.Client();
        await HistoryHttp(client, parent + "/summary");
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HistorySchoolLock(f, c, t);
        var pending = HistoryHttp(client, parent + "/summary", 403, "ACCESS_DENIED");
        try { await Task.Delay(200); Assert.False(pending.IsCompleted); access.Active = false; }
        finally { await t.RollbackAsync(); }
        var result = await pending; Assert.False(result.TryGetProperty("entries", out _));
    }
}
