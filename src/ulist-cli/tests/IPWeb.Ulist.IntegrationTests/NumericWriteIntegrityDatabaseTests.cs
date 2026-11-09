using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class NumericWriteIntegrityDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public async Task InitializeAsync()
    {
        await database.InitializeAsync();
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var command = new SqlCommand("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000001',1,114,1,'Y','2026/11/03 00:00:00','test',1);
            INSERT dbo.SYS_SYSTEM_DET(SYSTEM_DET_KEY,SYSTEM_DET_SERIAL_KEY,UNIVERSITY_TYPE,SCHOOL_SYSTEM,SYSTEM_NAME,SYSTEM_TYPE,DATA_ID,SORTING,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000002',1,'Tech','B',N'學士','B','B',1,'Y','2026/11/03 00:00:00','test',1);
            """, c);
        await command.ExecuteNonQueryAsync();
    }
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData("NULL", true)]
    [InlineData("-", true)]
    [InlineData("0", true)]
    [InlineData("2.5", false)]
    public async Task ActualBulkWritePreservesMissingAndZeroAndRejectsLossyDecimals(string raw, bool accepted)
    {
        var original = ImportCommitDatabaseTests.Prepared();
        var package = original.Package with { Tables = original.Package.Tables.Select(t => t.Schema.Name != "學制" ? t :
            new StandardSourceTable(t.Schema, t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h is "畢業學分" or "一般修業年限" or "最高修業年限" ? raw : h == "學制狀態" ? "Y" : h is "備註" or "系統補充" ? "" : r.Values[i]))).ToArray())).ToArray() };
        var prepared = original with { Package = package, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(package, original.References, original.Campuses, DateTimeOffset.UnixEpoch) };
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await new SqlImportBatchStore(connection).CommitAsync(prepared, ImportCommitIdentity.Create(package, new(), [], null),
            (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var command = new SqlCommand("SELECT REQUIRED_CREDIT,REQUIRED_YEAR,MAX_REQUIRED_YEAR,ACTIVE FROM dbo.SYS_B_DEP_DET", c);
        await using var reader = await command.ExecuteReaderAsync();
        Assert.Equal(accepted, await reader.ReadAsync());
        if (accepted)
        {
            for (var i = 0; i < 3; i++)
                if (raw == "0") Assert.Equal(0m, reader.GetDecimal(i)); else Assert.True(reader.IsDBNull(i));
            Assert.Equal("N", reader.GetString(3));
        }
        else Assert.Equal(3, prepared.Plan.Issues.Count(i => i.Code == "Storage.DecimalScale"));
        await reader.DisposeAsync();
        if (accepted)
        {
            var report = await new SqlErrorReportQueryService(connection).ReadAsync(new(package.Scope, "all"));
            var row = Assert.Single(report.Rows, r => r.ReportId == "EduSystemInfoError");
            Assert.Contains(row.Values, v => v is not null && v.Contains(raw == "0" ? "為0" : "未提供", StringComparison.Ordinal));
            if (raw != "0") Assert.DoesNotContain(row.Values, v => v?.Contains("為0", StringComparison.Ordinal) == true);
        }
    }
}
