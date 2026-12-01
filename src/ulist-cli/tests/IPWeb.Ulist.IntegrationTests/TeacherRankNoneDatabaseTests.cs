using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class TeacherRankNoneDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingRankPersistsAsNoneInNormalAndWrongTables_U25(bool wrong)
    {
        var original = ImportCommitDatabaseTests.Prepared(rejectSchool: wrong);
        var package = original.Package with { Tables = original.Package.Tables.Select(t =>
            !t.Schema.Headers.Contains("聘書職級") ? t : new StandardSourceTable(t.Schema,
                t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                    r.Schema.Headers.Select((h, i) => h == "聘書職級" ? "NULL" : r.Values[i]))).ToArray())).ToArray() };
        var prepared = original with { Package = package, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(package, original.References, original.Campuses, DateTimeOffset.UnixEpoch) };
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await new SqlImportBatchStore(connection).CommitAsync(prepared, ImportCommitIdentity.Create(package, new(), [], null),
            (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        var table = wrong ? "SYS_B_TEACHER_WRONG" : "SYS_B_TEACHER";
        await using var q = new SqlCommand($"SELECT RANK, JOB_TITLE, TEACHER_TYPE FROM dbo.[{table}]", c);
        await using var reader = await q.ExecuteReaderAsync();
        var count = 0;
        while (await reader.ReadAsync())
        {
            count++;
            // U25: a blank rank is stored as 無, as every published period before 115.
            Assert.Equal("無", reader.GetString(0));
            if (reader.GetString(2) == "Teacher") Assert.Equal("教師", reader.GetString(1));
        }
        Assert.Equal(prepared.Plan.Candidates.Count(x => x.Table == table), count);
        Assert.True(count > 0);
    }
}
