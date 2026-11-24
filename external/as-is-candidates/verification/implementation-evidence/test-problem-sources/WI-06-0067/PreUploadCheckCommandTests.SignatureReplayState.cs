using System.Net;
using System.Net.Http.Json;
using IP.Verification.Application;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Replaying_signature_after_check_withdrawal_returns_superseded_without_restoring_completion()
    {
        await using var u = await UploadAppFixture.Create();
        await using var host = UploadHttpHost(u); using var client = host.Client();
        var request = await u.Request();
        var first = await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.Equal("CURRENT", first.GetProperty("state").GetString());

        var withdraw = await u.F.Write(PreUploadCheckOperation.Withdraw);
        using var response = await client.PostAsJsonAsync("/v1/" + u.F.Name + ":withdraw",
            new { etag = withdraw.Command.ETag, requestId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var beforeReplay = await u.F.Facts();

        var replay = await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.Equal(first.GetProperty("name").GetString(), replay.GetProperty("name").GetString());
        Assert.Equal("SUPERSEDED", replay.GetProperty("state").GetString());
        Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
        Assert.Equal(beforeReplay, await u.F.Facts());
    }

    [Fact]
    public async Task Replaying_replaced_signature_reports_its_current_status_without_changing_new_group()
    {
        await using var u = await UploadAppFixture.Create();
        await using var host = UploadHttpHost(u); using var client = host.Client();
        var oldRequest = await u.Request();
        var old = await UploadHttpPost(client, u, UploadHttpBody(oldRequest).ToJsonString(), oldRequest.RequestId);
        var newRequest = await u.Request();
        var current = await UploadHttpPost(client, u, UploadHttpBody(newRequest).ToJsonString(), newRequest.RequestId);
        Assert.NotEqual(old.GetProperty("name").GetString(), current.GetProperty("name").GetString());
        var beforeReplay = await u.F.Facts();

        var previousReplay = await UploadHttpPost(client, u, UploadHttpBody(oldRequest).ToJsonString(), oldRequest.RequestId);
        var currentReplay = await UploadHttpPost(client, u, UploadHttpBody(newRequest).ToJsonString(), newRequest.RequestId);
        Assert.Equal("SUPERSEDED", previousReplay.GetProperty("state").GetString());
        Assert.Equal("CURRENT", currentReplay.GetProperty("state").GetString());
        Assert.Equal("COMPLETED", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
        Assert.Equal(beforeReplay, await u.F.Facts());
    }
}
