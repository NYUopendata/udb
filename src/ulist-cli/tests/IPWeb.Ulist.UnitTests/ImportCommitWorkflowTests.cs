using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using NSubstitute;
using Xunit;
namespace IPWeb.Ulist.UnitTests;

public sealed class ImportCommitWorkflowTests
{
    internal static PreparedImport Prepared()
    {
        var p = ImportProjectionTests.ValidFixture();
        return new(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), ImportProjectionTests.Plan(p));
    }
    internal static ImportCommitReceipt Receipt(PreparedImport p, ImportCommitRequest r) => new(p.Package.Scope, r.InputFingerprint, r.RequestFingerprint,
        DateTimeOffset.UnixEpoch.ToString("O"), p.Package.Origins.Count, p.Plan.Issues.Count,
        p.Plan.Candidates.GroupBy(c => c.Table).ToDictionary(g => g.Key, g => g.Count()),
        p.Plan.Dispositions.GroupBy(d => d.Status).ToDictionary(g => g.Key, g => g.Count()),
        ImportCommitIdentity.Hash(p.References), ImportCommitIdentity.Hash(p.Campuses), "rules");
    [Fact]
    public async Task ReplayDoesNotPrepareOrCommitAgain()
    {
        var p = Prepared(); var request = ImportCommitIdentity.Create(p.Package, new(), [], null);
        var stored = new StoredImport(Receipt(p, request), [1], "hash", true);
        var store = Substitute.For<IImportBatchStore>(); var reports = Substitute.For<ICommittedImportReport>();
        store.FindAsync(request, Arg.Any<CancellationToken>()).Returns(stored);
        var result = await new CommitImportService(store, reports).ExecuteAsync(request, _ => throw new Exception("MustNotPrepare"), "output");
        Assert.True(result.ReportPublished); Assert.True(result.Stored.AlreadyImported);
        await reports.Received(1).PublishAsync(stored, "output", Arg.Any<CancellationToken>());
        Assert.DoesNotContain(store.ReceivedCalls(), c => c.GetMethodInfo().Name == nameof(IImportBatchStore.CommitAsync));
    }
    [Fact]
    public async Task PublicationFailureRetainsCommittedReceiptForRecovery()
    {
        var p = Prepared(); var request = ImportCommitIdentity.Create(p.Package, new(), [], null);
        var stored = new StoredImport(Receipt(p, request), [1], "hash", false);
        var store = Substitute.For<IImportBatchStore>(); var reports = Substitute.For<ICommittedImportReport>();
        store.CommitAsync(p, request, Arg.Any<Func<ImportCommitReceipt, IReadOnlyList<ImportRowMap>, CancellationToken, Task<byte[]>>>(), Arg.Any<CancellationToken>()).Returns(stored);
        reports.PublishAsync(stored, "output", Arg.Any<CancellationToken>()).Returns(Task.FromException(new IOException("disk full")));
        var preparations = 0;
        var result = await new CommitImportService(store, reports).ExecuteAsync(request, _ => { preparations++; return Task.FromResult(p); }, "output");
        Assert.Equal(1, preparations); Assert.False(result.ReportPublished); Assert.Same(stored, result.Stored);
    }
    [Fact]
    public async Task UnknownCommitIsNotConvertedIntoRollbackOrPublished()
    {
        var p = Prepared(); var request = ImportCommitIdentity.Create(p.Package, new(), [], null);
        var store = Substitute.For<IImportBatchStore>(); var reports = Substitute.For<ICommittedImportReport>();
        store.CommitAsync(p, request, Arg.Any<Func<ImportCommitReceipt, IReadOnlyList<ImportRowMap>, CancellationToken, Task<byte[]>>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<StoredImport>(new ImportCommitUnknownException()));
        await Assert.ThrowsAsync<ImportCommitUnknownException>(() => new CommitImportService(store, reports).ExecuteAsync(request, _ => Task.FromResult(p), "output"));
        Assert.Empty(reports.ReceivedCalls());
    }
}
