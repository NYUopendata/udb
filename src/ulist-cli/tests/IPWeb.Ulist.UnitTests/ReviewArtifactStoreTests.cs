using System.Security.Cryptography;
using System.Text;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;

namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewArtifactStoreTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "ulist-artifact-" + Guid.NewGuid().ToString("N"));
    public ReviewArtifactStoreTests() => Directory.CreateDirectory(root);
    public void Dispose() => Directory.Delete(root, true);
    private ReviewArtifactStore Store => new(root);
    [Fact]
    public async Task DiscoveryReturnsObservedHashWithoutReplacingKnownEvidence()
    {
        var original=await Store.WriteAsync("run/response",new byte[]{1});
        Assert.Equal(original,await Store.FindAsync(original.Path));
        await File.WriteAllBytesAsync(Path.Combine(root,original.Path),[2]);
        Assert.NotEqual(original,await Store.FindAsync(original.Path));
        await Assert.ThrowsAsync<InvalidDataException>(()=>Store.ReadAsync(original));
    }
    [Fact]
    public async Task DiscoveryReturnsNullOnlyForMissingFileOrDirectory()
    {
        Assert.Null(await Store.FindAsync("absent"));Assert.Null(await Store.FindAsync("absent/response"));
        Directory.CreateDirectory(Path.Combine(root,"directory"));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>Store.FindAsync("directory"));
    }
    [Fact]
    public async Task DiscoveryHonorsCancellationAndPathBoundary()
    {
        await Assert.ThrowsAsync<ArgumentException>(()=>Store.FindAsync("../outside"));
        using var ct=new CancellationTokenSource();ct.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Store.FindAsync("absent",ct.Token));
    }

    [Fact]
    public async Task RawInvalidJsonAndEncodingSurviveExactly()
    {
        byte[] raw = [0xff, 0, 123, 34, 0xe4];
        var reference = await Store.WriteAsync("run/response.bin", raw);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(raw)), reference.Sha256);
        Assert.Equal(raw, await Store.ReadAsync(reference));
    }

    [Fact]
    public async Task ReceiptPreservesIdentityAndExplicitRetryEvidence()
    {
        var receipt = new ReviewRequestReceipt(1, Guid.NewGuid(), Guid.NewGuid(),
            new(new(7, ReviewStage.Remarks, "Ｉ"), 2), new string('a', 64), "test", [0xff, 0], "已核對仍未知", true);
        var reference = await Store.WriteJsonAsync("run/request.json", receipt);
        var actual = await Store.ReadJsonAsync<ReviewRequestReceipt>(reference);
        Assert.Equal(receipt with { Body = actual.Body }, actual);
        Assert.Equal(receipt.Body, actual.Body);
        Assert.Equal(reference, await Store.WriteJsonAsync("run/request.json", actual));
    }

    [Fact]
    public async Task ConcurrentIdenticalPublishConvergesWithoutPendingFiles()
    {
        var writes = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Store.WriteAsync("same/body", new byte[65536])));
        Assert.All(writes, x => Assert.Equal(writes[0], x));
        Assert.Single(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task ConflictCannotOverwriteEvidence()
    {
        var first = await Store.WriteAsync("body", new byte[] { 1 });
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => Store.WriteAsync("body", new byte[] { 2 }));
        Assert.Equal("ExpertiseReview.ArtifactConflict", error.Message);
        Assert.Equal(new byte[] { 1 }, await Store.ReadAsync(first));
        Assert.Single(Directory.GetFiles(root));
    }

    [Fact]
    public async Task ConcurrentConflictingPublishHasExactlyOneWinner()
    {
        async Task<ReviewArtifactRef?> Publish(byte value)
        {
            try { return await Store.WriteAsync("race/body", new byte[] { value }); }
            catch (InvalidDataException error)
            {
                Assert.Equal("ExpertiseReview.ArtifactConflict", error.Message);
                return null;
            }
        }
        var results = await Task.WhenAll(Enumerable.Range(0, 12).Select(x => Publish((byte)x)));
        var winner = Assert.Single(results, x => x is not null)!;
        var bytes = await Store.ReadAsync(winner);
        Assert.Equal((byte)Array.IndexOf(results, winner), Assert.Single(bytes));
        Assert.Single(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task PublicationFailureCleansOnlyItsOwnTemporaryFile()
    {
        Directory.CreateDirectory(Path.Combine(root, "destination"));
        var interrupted = Path.Combine(root, ".pending-interrupted-other-owner");
        await File.WriteAllTextAsync(interrupted, "retained evidence");
        await Assert.ThrowsAnyAsync<IOException>(() => Store.WriteAsync("destination", new byte[] { 1 }));
        Assert.Equal(new[] { interrupted }, Directory.GetFiles(root));
        Assert.Equal("retained evidence", await File.ReadAllTextAsync(interrupted));
    }

    [Fact]
    public async Task ResponseReceiptKeepsRawBytesAndRequestBinding()
    {
        var receipt = new ReviewResponseReceipt(1, Guid.NewGuid(), new(new(9, ReviewStage.Decision, ""), 3),
            new string('b', 64), [0xff, 123, 34]);
        var reference = await Store.WriteJsonAsync("response", receipt);
        var actual = await Store.ReadJsonAsync<ReviewResponseReceipt>(reference);
        Assert.Equal(receipt with { Body = actual.Body }, actual);
        Assert.Equal(receipt.Body, actual.Body);
    }

    [Fact]
    public async Task TamperedArtifactFailsHashVerification()
    {
        var reference = await Store.WriteAsync("body", new byte[] { 1 });
        await File.WriteAllBytesAsync(Path.Combine(root, "body"), [2]);
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => Store.ReadAsync(reference));
        Assert.Equal("ExpertiseReview.ArtifactHashMismatch", error.Message);
    }

    [Theory]
    [InlineData("../outside")]
    [InlineData("nested/../../outside")]
    [InlineData("/absolute")]
    [InlineData("a\\b")]
    [InlineData("a//b")]
    [InlineData("./body")]
    [InlineData("a/./body")]
    [InlineData("body\n")]
    [InlineData("body:stream")]
    [InlineData("C:body")]
    public async Task UnsafePathsAreRejected(string path)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Store.WriteAsync(path, new byte[] { 1 }));
        Assert.Empty(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
    }

    [Fact]
    public void RootMustBeExplicitExistingPrivateLocation()
    {
        Assert.Throws<ArgumentException>(() => new ReviewArtifactStore("relative"));
        Assert.Throws<ArgumentException>(() => new ReviewArtifactStore(Path.Combine(root, "missing")));
        Assert.Throws<ArgumentException>(() => new ReviewArtifactStore(Path.GetPathRoot(root)!));
    }

    [Fact]
    public async Task SymlinkAtAnyLevelIsRejected()
    {
        if (OperatingSystem.IsWindows()) return;
        var real = Directory.CreateDirectory(Path.Combine(root, "real"));
        Directory.CreateSymbolicLink(Path.Combine(root, "alias"), real.FullName);
        Assert.Throws<ArgumentException>(() => new ReviewArtifactStore(Path.Combine(root, "alias")));
        await Assert.ThrowsAsync<ArgumentException>(() => Store.WriteAsync("alias/body", new byte[] { 1 }));
        await File.WriteAllTextAsync(Path.Combine(real.FullName, "body"), "evidence");
        File.CreateSymbolicLink(Path.Combine(root, "link"), Path.Combine(real.FullName, "body"));
        await Assert.ThrowsAsync<ArgumentException>(() => Store.ReadAsync(new("link", new string('0', 64))));
    }

    [Fact]
    public async Task NewFilesAndDirectoriesArePrivateOnUnix()
    {
        if (OperatingSystem.IsWindows()) return;
        await Store.WriteAsync("private/nested/body", new byte[] { 1 });
        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(Path.Combine(root, "private/nested/body")));
        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute, File.GetUnixFileMode(Path.Combine(root, "private")));
        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute, File.GetUnixFileMode(Path.Combine(root, "private/nested")));
    }

    [Theory]
    [InlineData("{\"path\":\"a\",\"sha256\":\"b\",\"extra\":1}")]
    [InlineData("{\"path\":\"a\",\"path\":\"b\",\"sha256\":\"b\"}")]
    [InlineData("null")]
    [InlineData("{\"path\":")]
    public async Task AmbiguousOrMalformedReceiptsAreRejected(string json)
    {
        var reference = await Store.WriteAsync("receipt", Encoding.UTF8.GetBytes(json));
        var error = await Assert.ThrowsAsync<InvalidDataException>(() => Store.ReadJsonAsync<ReviewArtifactRef>(reference));
        Assert.Equal("ExpertiseReview.ArtifactReceiptInvalid", error.Message);
    }

    [Fact]
    public async Task CancellationDoesNotPublishOrLeavePendingFile()
    {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Store.WriteAsync("cancelled/body", new byte[65536], cancelled.Token));
        Assert.Empty(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task MissingFileAndInvalidHashNeverLookLikeValidEvidence()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Store.ReadAsync(new("body", "bad")));
        await Assert.ThrowsAsync<FileNotFoundException>(() => Store.ReadAsync(new("body", new string('0', 64))));
    }
    [Theory]
    [InlineData(ReviewHttpOutcome.Received)]
    [InlineData(ReviewHttpOutcome.Unknown)]
    public async Task HttpMetadataAndPartialBodySurviveResponseReceipt(ReviewHttpOutcome outcome)
    {
        var metadata=new ReviewHttpMetadata(outcome,123,200,"request-test","60",outcome==ReviewHttpOutcome.Unknown?"TransportFailure":null);
        var receipt=new ReviewResponseReceipt(1,Guid.NewGuid(),new(new(9,ReviewStage.Decision,""),1),new string('a',64),[123,34,0xff],metadata);
        var reference=await Store.WriteJsonAsync("http-response",receipt);
        var actual=await Store.ReadJsonAsync<ReviewResponseReceipt>(reference);
        Assert.Equal(metadata,actual.Http);Assert.Equal(receipt.Body,actual.Body);
        Assert.Equal(receipt.RequestHash,actual.RequestHash);
        Assert.Equal(reference,await Store.WriteJsonAsync("http-response",actual));
    }
}
