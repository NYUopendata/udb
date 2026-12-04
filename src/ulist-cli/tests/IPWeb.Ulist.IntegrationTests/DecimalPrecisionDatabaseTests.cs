using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class DecimalPrecisionDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData("畢業學分", "CreditValue.Precision")]
    [InlineData("一般修業年限", "StudyDuration.Precision")]
    [InlineData("最高修業年限", "StudyDuration.Precision")]
    public async Task OverprecisionSourceIsRecordedAsRejectedAndNeverStoredAsRoundedInteger(string column, string code)
    {
        var original = ImportCommitDatabaseTests.Prepared();
        var package = original.Package with { Tables = original.Package.Tables.Select(t => t.Schema.Name != "學制" ? t :
            new StandardSourceTable(t.Schema, t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h == column ? "12.4999999999999999999999999999" : r.Values[i]))).ToArray())).ToArray() };
        var source = package.Tables.Single(t => t.Schema.Name == "學制").Rows.Single();
        var prepared = original with { Package = package, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(package, original.References, original.Campuses, DateTimeOffset.UnixEpoch) };
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var stored = await new SqlImportBatchStore(connection).CommitAsync(prepared, ImportCommitIdentity.Create(package, new(), [], null),
            (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        Assert.True(stored.Receipt.Dispositions["Rejected"] >= 1);
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var count = new SqlCommand("SELECT COUNT(*) FROM dbo.SYS_B_DEP_DET", c);
        Assert.Equal(0, (int)(await count.ExecuteScalarAsync())!);
        await using var issue = new SqlCommand("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE SOURCE_ROW_ID=@source AND CODE=@code", c);
        issue.Parameters.AddWithValue("@source", source.SourceRowId); issue.Parameters.AddWithValue("@code", code);
        Assert.Equal(1, (int)(await issue.ExecuteScalarAsync())!);
        Assert.Equal("12.4999999999999999999999999999", source[column]);
    }
}
