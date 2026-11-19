using System.Net;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Authorized_history_list_discovers_attachments_with_stable_page_boundary()
    {
        await using var u = await UploadAppFixture.Create();
        var first = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var second = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        await using var host = SignatureReadHttpHost(u, new SignatureReadHttpAccess(u.F, BusinessRole.School),
            enableLists: true);
        using var client = host.Client();
        var parent = "/v1/" + SummaryParent(u.F) + "/signatureSubmissions";
        using var firstPageResponse = await client.GetAsync(parent + "?pageSize=1");
        using var firstPage = JsonDocument.Parse(await firstPageResponse.Content.ReadAsStringAsync());
        var firstItem = firstPage.RootElement.GetProperty("signatureSubmissions")[0];
        var firstName = firstItem.GetProperty("name").GetString()!;
        var firstAttachment = firstItem.GetProperty("files")[0].GetProperty("attachmentId").GetString()!;
        var token = firstPage.RootElement.GetProperty("nextPageToken").GetString()!;

        var later = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        using var secondPageResponse = await client.GetAsync(parent + "?pageSize=1&pageToken=" + Uri.EscapeDataString(token));
        using var secondPage = JsonDocument.Parse(await secondPageResponse.Content.ReadAsStringAsync());
        using var detailResponse = await client.GetAsync("/v1/" + firstName);
        using var detail = JsonDocument.Parse(await detailResponse.Content.ReadAsStringAsync());
        using var contentResponse = await client.GetAsync("/v1/" + firstName + "/attachments/" + firstAttachment);
        var content = await contentResponse.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, firstPageResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondPageResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contentResponse.StatusCode);
        Assert.Equal(first.Receipt!.Name, firstName);
        Assert.Equal(second.Receipt!.Name,
            secondPage.RootElement.GetProperty("signatureSubmissions")[0].GetProperty("name").GetString());
        Assert.Equal("", secondPage.RootElement.GetProperty("nextPageToken").GetString());
        Assert.NotEqual(later.Receipt!.Name, second.Receipt.Name);
        Assert.Equal(firstAttachment, detail.RootElement.GetProperty("files")[0].GetProperty("attachmentId").GetString());
        Assert.Equal(new byte[] { 1, 2 }, content);
    }

    [Fact]
    public async Task Deleted_history_attachment_keeps_digest_but_cannot_be_downloaded()
    {
        await using var u = await UploadAppFixture.Create();
        var upload = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(upload.Receipt!.Name.Split('/')[^1], "N");
        var file = upload.Files![0];
        var deleting = new SqlSignatureAttachmentDeletionRepository(u.F.Db,
            new ResourceAuthorizer(new SignatureReadHttpAccess(u.F, BusinessRole.School)),
            u.Disk, TimeSpan.FromSeconds(5));
        var deletion = await deleting.DeleteAsync(u.F.Actor,
            new(SummaryParent(u.F), submission, file.Id, Guid.NewGuid()));
        await using var host = SignatureReadHttpHost(u, new SignatureReadHttpAccess(u.F, BusinessRole.School),
            enableLists: true);
        using var client = host.Client();
        using var detailResponse = await client.GetAsync("/v1/" + upload.Receipt.Name);
        using var detail = JsonDocument.Parse(await detailResponse.Content.ReadAsStringAsync());
        var attachment = detail.RootElement.GetProperty("files")[0];
        using var contentResponse = await client.GetAsync("/v1/" + upload.Receipt.Name
            + "/attachments/" + file.Id.ToString("N"));

        Assert.Equal(SignatureAttachmentDeletionStatus.Deleted, deletion.Status);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        Assert.True(attachment.GetProperty("deleted").GetBoolean());
        Assert.Equal(file.File.Sha256, attachment.GetProperty("sha256").GetString());
        Assert.Equal(HttpStatusCode.NotFound, contentResponse.StatusCode);
    }

    [Fact]
    public async Task History_page_token_cannot_be_reused_by_another_actor()
    {
        await using var u = await UploadAppFixture.Create();
        _ = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        _ = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        await using var host = SignatureReadHttpHost(u,
            new SignatureReadHttpAccess(u.F, BusinessRole.Workgroup), enableLists: true);
        using var original = host.Client();
        using var another = host.Client(Guid.NewGuid());
        var path = "/v1/" + SummaryParent(u.F) + "/signatureSubmissions?pageSize=1";
        using var firstResponse = await original.GetAsync(path);
        using var firstPage = JsonDocument.Parse(await firstResponse.Content.ReadAsStringAsync());
        var token = firstPage.RootElement.GetProperty("nextPageToken").GetString()!;
        using var replay = await another.GetAsync(path + "&pageToken=" + Uri.EscapeDataString(token));

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
    }
}
