using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Delete_attachment_http_authorizes_before_mutation_and_reports_yellow_with_no_blob()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        Assert.Equal(SignatureUploadOutcome.Success, uploaded.Outcome);
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        var request = Guid.NewGuid();
        await using var host = DeletionHttpHost(u);
        using var client = host.Client();
        var url = DeletionUrl(u, submission, file.Id, request);
        using (var anonymous = host.CreateClient())
        using (var response = await anonymous.DeleteAsync(url))
            await UploadHttpResult(response, 401, "IDENTITY_REQUIRED");
        using (var response = await client.DeleteAsync(url.Replace("/s1/", "/s2/")))
            await UploadHttpResult(response, 403, "ACCESS_DENIED");
        using (var response = await client.DeleteAsync(url.Replace(request.ToString("D"), "bad")))
            await UploadHttpResult(response, 400, "REQUEST_INVALID");
        Assert.Equal(0, await u.F.Count("SignatureAttachmentDeletion"));

        using (var response = await client.DeleteAsync(url))
        {
            var resource = await UploadHttpResult(response, 200, null);
            Assert.Equal("DELETED", resource.GetProperty("state").GetString());
            Assert.Equal("DELETED", resource.GetProperty("contentState").GetString());
            Assert.True(resource.TryGetProperty("contentDeleteTime", out _));
            Assert.Equal(file.File.SizeBytes, resource.GetProperty("fileSizeBytes").GetInt32());
            Assert.Equal(file.File.Sha256, resource.GetProperty("fileSha256").GetString());
            Assert.False(resource.TryGetProperty("fileContent", out _));
            Assert.EndsWith("/attachments/" + file.Id.ToString("N"), resource.GetProperty("name").GetString());
        }
        Assert.Null(await u.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
        Assert.Equal(1, await u.F.Count("SignatureAttachmentDeletion"));
        using (var response = await client.DeleteAsync(url))
            Assert.Equal("DELETED", (await UploadHttpResult(response, 200, null)).GetProperty("contentState").GetString());
        using (var response = await client.DeleteAsync(DeletionUrl(u, submission, file.Id, Guid.NewGuid())))
            Assert.Equal("DELETED", (await UploadHttpResult(response, 200, null)).GetProperty("contentState").GetString());
    }

    [Fact]
    public async Task Pending_http_delete_is_reconciled_without_original_request()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        Assert.Equal(SignatureUploadOutcome.Success, uploaded.Outcome);
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        await using (var host = DeletionHttpHost(u, new FailingContentDeleter()))
        using (var client = host.Client())
        using (var response = await client.DeleteAsync(DeletionUrl(u, submission, file.Id, Guid.NewGuid())))
        {
            var resource = await UploadHttpResult(response, 202, null);
            Assert.Equal("PENDING", resource.GetProperty("contentState").GetString());
            Assert.False(resource.TryGetProperty("contentDeleteTime", out _));
            Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
        }
        Assert.NotNull(await u.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        var repository = new SqlSignatureAttachmentDeletionRepository(u.F.Db,
            new ResourceAuthorizer(new DeletionHttpAccess(u.F)), u.Disk, TimeSpan.FromSeconds(5));
        Assert.Equal(1, await repository.ReconcilePendingAsync(10));
        Assert.Equal(0, await repository.ReconcilePendingAsync(10));
        Assert.Null(await u.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
        Assert.NotNull(await u.F.Scalar("SELECT ContentDeletedAtUtc FROM verification.SignatureAttachmentDeletion WHERE PeriodId=@p"));
    }

    private static string DeletionUrl(UploadAppFixture u, Guid submission, Guid attachment, Guid request)
        => "/v1/" + SummaryParent(u.F) + "/signatureSubmissions/" + submission.ToString("N")
            + "/attachments/" + attachment.ToString("N") + "?requestId=" + request.ToString("D");

    private static HistoryHttpHost DeletionHttpHost(UploadAppFixture u, ISignatureFileContentDeleter? deleter = null)
        => new(u.F, new CommandAccess(u.F.Name), configure: builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = "IsolatedLocal", ["VerificationSignatures:RootPath"] = u.Root,
                ["VerificationSignatures:DependencyTimeoutSeconds"] = 5.ToString(CultureInfo.InvariantCulture)
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>();
                services.AddSingleton<IAccessGrantSource>(new DeletionHttpAccess(u.F));
                if (deleter is not null)
                {
                    services.RemoveAll<ISignatureFileContentDeleter>();
                    services.AddSingleton(deleter);
                }
            });
        });

    private sealed class DeletionHttpAccess(Fixture fixture) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"],
            [new(BusinessRole.School, VerificationOperation.DeleteSignatureAttachment, SummaryParent(fixture), true),
             new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, SummaryParent(fixture), true)]));
    }
}
