using System.Globalization;
using System.Net;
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
    public async Task Original_school_can_read_saved_attachment_as_download()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        var access = new SignatureReadHttpAccess(u.F, BusinessRole.School);
        await using var host = SignatureReadHttpHost(u, access);
        using var client = host.Client();
        var url = SignatureReadUrl(u, submission, file.Id);

        using var response = await client.GetAsync(url);
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/octet-stream", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("no-store", response.Headers.CacheControl!.ToString());
        Assert.Equal(new byte[] { 1, 2 }, bytes);
    }

    [Fact]
    public async Task Deleted_attachment_content_cannot_be_downloaded_by_original_school()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        var access = new SignatureReadHttpAccess(u.F, BusinessRole.School);
        await using var host = SignatureReadHttpHost(u, access);
        using var client = host.Client();
        var deleting = new SqlSignatureAttachmentDeletionRepository(u.F.Db,
            new ResourceAuthorizer(new SignatureReadHttpAccess(u.F, BusinessRole.School)), u.Disk,
            TimeSpan.FromSeconds(5));
        var deletion = await deleting.DeleteAsync(u.F.Actor,
            new(SummaryParent(u.F), submission, file.Id, Guid.NewGuid()));
        using var deleted = await client.GetAsync(SignatureReadUrl(u, submission, file.Id));

        Assert.Equal(SignatureAttachmentDeletionStatus.Deleted, deletion.Status);
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    [Fact]
    public async Task Workgroup_can_read_only_granted_school_attachment()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        await using var host = SignatureReadHttpHost(u, new SignatureReadHttpAccess(u.F, BusinessRole.Workgroup));
        using var client = host.Client();
        using var allowed = await client.GetAsync(SignatureReadUrl(u, submission, file.Id));
        using var other = await client.GetAsync(SignatureReadUrl(u, submission, file.Id).Replace("/s1/", "/s2/", StringComparison.Ordinal));

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, other.StatusCode);
    }

    [Fact]
    public async Task System_administrator_can_read_attachment_but_data_provider_cannot()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        var access = new SignatureReadHttpAccess(u.F, BusinessRole.SystemAdministrator);
        await using var host = SignatureReadHttpHost(u, access);
        using var client = host.Client();
        var url = SignatureReadUrl(u, submission, file.Id);
        using var allowed = await client.GetAsync(url);
        access.Role = BusinessRole.DataProvider;
        using var denied = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Revoked_access_during_file_read_does_not_return_attachment_bytes()
    {
        await using var u = await UploadAppFixture.Create();
        var uploaded = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var submission = Guid.ParseExact(uploaded.Receipt!.Name.Split('/')[^1], "N");
        var file = uploaded.Files![0];
        var access = new SignatureReadHttpAccess(u.F, BusinessRole.School);
        await using var host = SignatureReadHttpHost(u, access, new ReadRevokingStore(u.Disk, access));
        using var client = host.Client();
        using var response = await client.GetAsync(SignatureReadUrl(u, submission, file.Id));
        var body = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.NotEqual(new byte[] { 1, 2 }, body);
    }

    private static string SignatureReadUrl(UploadAppFixture u, Guid submission, Guid attachment)
        => "/v1/" + SummaryParent(u.F) + "/signatureSubmissions/" + submission.ToString("N")
            + "/attachments/" + attachment.ToString("N");

    private static HistoryHttpHost SignatureReadHttpHost(UploadAppFixture u, SignatureReadHttpAccess access,
        ISignatureFileStore? store = null, bool enableLists = false)
        => new(u.F, new CommandAccess(u.F.Name), configure: builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = "IsolatedLocal", ["VerificationSignatures:RootPath"] = u.Root,
                ["VerificationSignatures:DependencyTimeoutSeconds"] = 5.ToString(CultureInfo.InvariantCulture),
                ["VerificationLists:Mode"] = enableLists ? "Enabled" : "Unconfigured",
                ["VerificationLists:DefaultPageSize"] = enableLists ? "1" : null,
                ["VerificationLists:MaximumPageSize"] = enableLists ? "10" : null,
                ["VerificationLists:TokenLifetimeSeconds"] = enableLists ? "300" : null,
                ["VerificationLists:TokenKeyBase64"] = enableLists
                    ? Convert.ToBase64String(Enumerable.Repeat((byte)17, 32).ToArray()) : null
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>();
                services.AddSingleton<IAccessGrantSource>(access);
                if (store is not null)
                {
                    services.RemoveAll<ISignatureFileStore>();
                    services.AddSingleton(store);
                }
            });
        });

    private sealed class SignatureReadHttpAccess(Fixture fixture, BusinessRole role) : IAccessGrantSource
    {
        public BusinessRole Role { get; set; } = role;
        public bool Active { get; set; } = true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"],
            [new(Role, VerificationOperation.ReadSignatureAttachment, SummaryParent(fixture), Active),
             new(BusinessRole.School, VerificationOperation.DeleteSignatureAttachment, SummaryParent(fixture), true)]));
    }

    private sealed class ReadRevokingStore(ISignatureFileStore inner, SignatureReadHttpAccess access) : ISignatureFileStore
    {
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken)
            => inner.SaveAsync(id, bytes, cancellationToken);
        public async Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
        {
            var content = await inner.ReadAsync(expected, cancellationToken);
            access.Active = false;
            return content;
        }
    }
}
