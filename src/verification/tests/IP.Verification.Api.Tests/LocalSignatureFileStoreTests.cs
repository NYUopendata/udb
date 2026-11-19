using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Api.Tests;

// Real filesystem IO in disposable directories; not a production storage/backup acceptance test.
public sealed class LocalSignatureFileStoreTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "verification-files-" + Guid.NewGuid().ToString("N"));
    private LocalSignatureFileStore Store() => new(root);
    private string Blob(Guid id) => Path.Combine(root, id.ToString("N") + ".blob");

    [Fact]
    public async Task New_instance_reads_saved_bytes_after_caller_mutates_source()
    {
        var id = Guid.NewGuid(); byte[] source = [0, 255, 1, 2, 3];
        var receipt = await Store().SaveAsync(id, source, default);
        source[0] = 99;
        var persisted = await Store().ReadAsync(receipt, default);
        Assert.Equal(new byte[] { 0, 255, 1, 2, 3 }, persisted);
    }

    [Fact]
    public async Task Identical_retry_from_new_instance_preserves_receipt_without_temporary_file()
    {
        var id = Guid.NewGuid(); byte[] source = [0, 255, 1, 2, 3];
        var receipt = await Store().SaveAsync(id, source, default);
        var retried = await Store().SaveAsync(id, source, default);
        Assert.Equal(receipt, retried);
        Assert.Equal(id, receipt.Id); Assert.Equal(5, receipt.SizeBytes);
        Assert.Equal("4BE72CF29A33B5F223067AB9D5DD9567E0C14978E6ED54E2D556DDC9E2CC6038", receipt.Sha256);
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp"));
    }

    [Fact]
    public async Task Conflicting_retry_cannot_replace_saved_evidence()
    {
        var store = Store(); var id = Guid.NewGuid();
        var receipt = await store.SaveAsync(id, new byte[] { 1, 2 }, default);
        var failure = await Record.ExceptionAsync(() => store.SaveAsync(id, new byte[] { 3, 4 }, default));
        var persisted = await store.ReadAsync(receipt, default);
        Assert.IsType<SignatureFileConflictException>(failure);
        Assert.Equal(new byte[] { 1, 2 }, persisted);
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp"));
    }

    [Fact]
    public async Task Concurrent_different_content_has_one_winner_and_never_overwrites_it()
    {
        var id = Guid.NewGuid(); var first = Store(); var second = Store();
        async Task<(StoredSignatureFile? Receipt, byte[] Content)> Attempt(LocalSignatureFileStore store, byte[] bytes)
        {
            try { return (await store.SaveAsync(id, bytes, default), bytes); }
            catch (SignatureFileConflictException) { return (null, bytes); }
        }
        var results = await Task.WhenAll(Attempt(first, [1, 2]), Attempt(second, [3, 4]));
        var winner = results.Single(x => x.Receipt is not null);
        var persisted = await Store().ReadAsync(winner.Receipt!, default);
        Assert.Equal(winner.Content, persisted);
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Changed_length_or_same_length_corruption_is_rejected_and_not_repaired_by_retry(bool sameLength)
    {
        var store = Store(); var id = Guid.NewGuid();
        var receipt = await store.SaveAsync(id, new byte[] { 1, 2 }, default);
        byte[] damaged = sameLength ? [3, 4] : [3];
        await File.WriteAllBytesAsync(Blob(id), damaged);
        var readFailure = await Record.ExceptionAsync(() => store.ReadAsync(receipt, default));
        var retryFailure = await Record.ExceptionAsync(() => store.SaveAsync(id, new byte[] { 1, 2 }, default));
        var persisted = await File.ReadAllBytesAsync(Blob(id));
        Assert.IsType<SignatureFileIntegrityException>(readFailure);
        Assert.IsType<SignatureFileConflictException>(retryFailure);
        Assert.Equal(damaged, persisted);
    }

    [Fact]
    public async Task Missing_file_is_not_a_valid_receipt()
    {
        var store = Store(); var receipt = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1 }, default);
        File.Delete(Blob(receipt.Id));
        Assert.Null(await store.ReadAsync(receipt, default));
    }

    [Fact]
    public async Task Failed_publication_cleans_only_its_temporary_file()
    {
        var store = Store(); var id = Guid.NewGuid();
        Directory.CreateDirectory(Blob(id)); // An actual filesystem collision makes the atomic move fail.
        var existing = await store.SaveAsync(Guid.NewGuid(), new byte[] { 7 }, default);
        var failure = await Record.ExceptionAsync(() => store.SaveAsync(id, new byte[] { 1, 2 }, default));
        var preserved = await store.ReadAsync(existing, default);
        Assert.IsAssignableFrom<IOException>(failure);
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp"));
        Assert.Equal(new byte[] { 7 }, preserved);
        Assert.True(Directory.Exists(Blob(id)));
    }

    [Fact]
    public async Task Already_cancelled_save_does_not_publish_content()
    {
        var store = Store(); using var stop = new CancellationTokenSource(); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => store.SaveAsync(Guid.NewGuid(), new byte[] { 1 }, stop.Token));
        Assert.Empty(Directory.EnumerateFileSystemEntries(root));
    }

    [Fact]
    public async Task Symbolic_link_cannot_redirect_a_receipt_to_another_file()
    {
        var store = Store(); var receipt = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1, 2 }, default);
        var other = Path.Combine(root, "other"); await File.WriteAllBytesAsync(other, [1, 2]);
        File.Delete(Blob(receipt.Id)); File.CreateSymbolicLink(Blob(receipt.Id), other);
        var readFailure = await Record.ExceptionAsync(() => store.ReadAsync(receipt, default));
        var retryFailure = await Record.ExceptionAsync(() => store.SaveAsync(receipt.Id, new byte[] { 1, 2 }, default));
        var target = await File.ReadAllBytesAsync(other);
        Assert.IsType<SignatureFileIntegrityException>(readFailure);
        Assert.IsType<SignatureFileConflictException>(retryFailure);
        Assert.Equal(new byte[] { 1, 2 }, target);
    }

    [Fact]
    public async Task Delete_removes_only_the_selected_blob()
    {
        var store = Store();
        var selected = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1, 2 }, default);
        var other = await store.SaveAsync(Guid.NewGuid(), new byte[] { 3, 4 }, default);
        await store.DeleteAsync(selected, default);
        var deleted = await store.ReadAsync(selected, default);
        var preserved = await store.ReadAsync(other, default);
        Assert.Null(deleted);
        Assert.False(File.Exists(Blob(selected.Id)));
        Assert.Equal(new byte[] { 3, 4 }, preserved);
    }

    [Fact]
    public async Task Deleting_missing_blob_again_is_idempotent_and_preserves_other_file()
    {
        var store = Store();
        var selected = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1, 2 }, default);
        var other = await store.SaveAsync(Guid.NewGuid(), new byte[] { 3, 4 }, default);
        await store.DeleteAsync(selected, default);
        await store.DeleteAsync(selected, default);
        var preserved = await store.ReadAsync(other, default);
        Assert.Equal(new byte[] { 3, 4 }, preserved);
    }

    [Fact]
    public async Task Cancelled_delete_keeps_content_for_reconciliation()
    {
        var store = Store(); var receipt = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1 }, default);
        using var stop = new CancellationTokenSource(); stop.Cancel();
        var failure = await Record.ExceptionAsync(() => store.DeleteAsync(receipt, stop.Token));
        var preserved = await store.ReadAsync(receipt, default);
        Assert.IsAssignableFrom<OperationCanceledException>(failure);
        Assert.Equal(new byte[] { 1 }, preserved);
    }

    [Fact]
    public async Task Delete_rejects_symbolic_link_without_touching_its_target()
    {
        var store = Store(); var receipt = await store.SaveAsync(Guid.NewGuid(), new byte[] { 1, 2 }, default);
        var other = Path.Combine(root, "other"); await File.WriteAllBytesAsync(other, [7, 8]);
        File.Delete(Blob(receipt.Id)); File.CreateSymbolicLink(Blob(receipt.Id), other);
        var failure = await Record.ExceptionAsync(() => store.DeleteAsync(receipt, default));
        var target = await File.ReadAllBytesAsync(other);
        Assert.IsType<SignatureFileIntegrityException>(failure);
        Assert.Equal(new byte[] { 7, 8 }, target);
        Assert.True(File.Exists(Blob(receipt.Id)));
    }

    public void Dispose() { if (Directory.Exists(root)) Directory.Delete(root, true); }
}
