using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class HttpDestinationDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();
    [Fact]
    public async Task BlockedDestinationPersistsAsExplicitObservationWithoutContactingLocalService()
    {
        await using var server = new LoopbackHttpServer();
        var original = ImportCommitDatabaseTests.Prepared();
        var fields = InspectImportUrls.Fields.ToDictionary(f => f.Sheet, f => f.Column);
        var package = original.Package with { Tables = original.Package.Tables.Select(t => !fields.TryGetValue(t.Schema.Name, out var column) ? t :
            new StandardSourceTable(t.Schema, t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h == column ? server.BaseUrl : r.Values[i]))).ToArray())).ToArray() };
        using var http = HttpUrlAccessibilityProbe.CreateClient();
        var inspection = await new InspectImportUrls(new HttpUrlAccessibilityProbe(http)).ExecuteAsync(package);
        Assert.Empty(server.Requests);
        Assert.All(inspection.Rows, r => Assert.Equal("DestinationBlocked", r.Result.Status.ToString()));
        var prepared = original with { Package = package, UrlInspection = inspection, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(package, original.References, original.Campuses, DateTimeOffset.UnixEpoch, inspection) };
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await new SqlImportBatchStore(connection).CommitAsync(prepared, ImportCommitIdentity.Create(package, new(), [], null),
            (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var issues = new SqlCommand("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R23' AND MESSAGE LIKE N'%公開網路%'", c);
        Assert.Equal(3, (int)(await issues.ExecuteScalarAsync())!);
        Assert.Empty(server.Requests);
    }
}
