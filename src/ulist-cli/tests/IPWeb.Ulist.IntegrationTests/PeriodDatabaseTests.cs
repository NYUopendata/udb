using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class PeriodDatabaseTests : IAsyncLifetime
{
    private string connection = "";
    private SqlPeriodStore Store => new(connection);
    public async Task InitializeAsync()
    {
        connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await Execute("DELETE dbo.SYS_B_PERIOD; DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'; INSERT dbo.SYS_SEQ(ID,NOW_VALUE) VALUES('SEQ_RPT',1000)");
    }
    public Task DisposeAsync() => Execute("DELETE dbo.SYS_B_PERIOD");
    private static async Task Execute(string sql)
    {
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var q = new SqlCommand(sql, c);
        await q.ExecuteNonQueryAsync();
    }
    private static async Task<long> Number(string sql)
    {
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var q = new SqlCommand(sql, c);
        return Convert.ToInt64(await q.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }
    private const string Sequence = "SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'";

    [Fact]
    public async Task PreviewDoesNotAllocate_CreateAllIsAudited_RepeatPreservesRowsAndSequence()
    {
        var preview = await Store.CreateAsync(new(115));
        Assert.False(preview.Committed);
        Assert.All(preview.Periods, p => { Assert.Equal("WouldCreate", p.Status); Assert.Null(p.PeriodKey); });
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD"));
        Assert.Equal(1000, await Number(Sequence));
        var created = await Store.CreateAsync(new(115, Commit: true, Operator: "period-test"));
        Assert.True(created.Committed); Assert.Equal(3, created.Created);
        Assert.Equal(new[] { 0, 1, 2 }, created.Periods.Select(p => p.Semester));
        Assert.Equal(new[] { "0000000003E9", "0000000003EA", "0000000003EB" }, created.Periods.Select(p => p.PeriodKey));
        Assert.Equal(3, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE ACTIVE='Y' AND PERIOD_SERIAL_KEY=1 AND TRX_USER_KEY='period-test' AND TRX_USER_SERIAL_KEY=1 AND LEN(TRX_DATE)=19"));
        var retry = await Store.CreateAsync(new(115, Commit: true));
        Assert.Equal("AlreadyExists", retry.Status); Assert.False(retry.Committed); Assert.Equal(0, retry.Created);
        Assert.Equal(created.Periods.Select(p => p.PeriodKey), retry.Periods.Select(p => p.PeriodKey));
        Assert.Equal(1003, await Number(Sequence));
        Assert.Equal(3, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE TRX_USER_KEY='period-test'"));
    }

    [Fact]
    public async Task SingleSemesterThenAllOnlyCreatesMissingPeriods()
    {
        var one = await Store.CreateAsync(new(115, 1, true));
        Assert.Single(one.Periods); Assert.Equal(1, one.Created);
        var all = await Store.CreateAsync(new(115, Commit: true));
        Assert.Equal(2, all.Created);
        Assert.Equal(one.Periods[0].PeriodKey, all.Periods.Single(p => p.Semester == 1).PeriodKey);
        Assert.Equal("Existing", all.Periods.Single(p => p.Semester == 1).Status);
        Assert.Equal(1003, await Number(Sequence));
    }

    [Fact]
    public async Task ConcurrentCreationProducesOnlyOneSetOfKeys()
    {
        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Store.CreateAsync(new(115, Commit: true))));
        Assert.Equal(3, results.Sum(r => r.Created));
        Assert.Equal(1, results.Count(r => r.Committed));
        Assert.Equal(3, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE [YEAR]=115"));
        Assert.Equal(1003, await Number(Sequence));
    }

    [Theory]
    [InlineData("UPDATE dbo.SYS_B_PERIOD SET ACTIVE='N'", "PeriodInactive")]
    [InlineData("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,[YEAR],SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) SELECT 'duplicate',1,[YEAR],SEMESTER,'Y',TRX_DATE,'test',1 FROM dbo.SYS_B_PERIOD", "PeriodAmbiguous")]
    [InlineData("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,[YEAR],SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) SELECT PERIOD_KEY,1,114,SEMESTER,'Y',TRX_DATE,'test',1 FROM dbo.SYS_B_PERIOD", "PeriodKeyAmbiguous")]
    public async Task ExistingConflictsDoNotPartiallyCreateOtherSemesters(string change, string code)
    {
        await Store.CreateAsync(new(115, 1, true)); await Execute(change);
        var count = await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD");
        Assert.Equal(code, (await Assert.ThrowsAsync<PeriodConflictException>(() => Store.CreateAsync(new(115, Commit: true)))).Message);
        Assert.Equal(count, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD"));
        Assert.Equal(1001, await Number(Sequence));
    }

    [Fact]
    public async Task InsertFailureRollsBackEarlierSemestersAndSequence()
    {
        await Execute("CREATE TRIGGER dbo.PeriodTestFailure ON dbo.SYS_B_PERIOD AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE SEMESTER=2) THROW 51052,'SyntheticFailure',1; END");
        try
        {
            await Assert.ThrowsAsync<SqlException>(() => Store.CreateAsync(new(115, Commit: true)));
            Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD"));
            Assert.Equal(1000, await Number(Sequence));
        }
        finally { await Execute("DROP TRIGGER dbo.PeriodTestFailure"); }
    }

    [Fact]
    public async Task StaleSequenceCannotReuseKeyFromAnotherYear()
    {
        await Store.CreateAsync(new(114, 1, true)); await Execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=1000 WHERE ID='SEQ_RPT'");
        Assert.Equal(51051, (await Assert.ThrowsAsync<SqlException>(() => Store.CreateAsync(new(115, Commit: true)))).Number);
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE [YEAR]=115"));
        Assert.Equal(1000, await Number(Sequence));
    }

    [Fact]
    public async Task MissingSequenceFailsWithoutCreatingPeriodOrSequence()
    {
        await Execute("DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        Assert.Equal(51001, (await Assert.ThrowsAsync<SqlException>(() => Store.CreateAsync(new(115, Commit: true)))).Number);
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD"));
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }

    [Fact]
    public async Task RealCliDefaultsToPreview_ThenCommitsAndReplays()
    {
        async Task<JsonDocument> Run(bool commit)
        {
            var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
            start.ArgumentList.Add(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL")!);
            foreach (var arg in new[] { "period", "create", "--year", "115", "--connection-env", "ULIST_PERIOD_TEST_CONNECTION" }) start.ArgumentList.Add(arg);
            if (commit) { start.ArgumentList.Add("--mode"); start.ArgumentList.Add("commit"); }
            start.Environment["ULIST_PERIOD_TEST_CONNECTION"] = connection;
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync(); Assert.Equal(0, process.ExitCode); Assert.Empty(await stderr);
            return JsonDocument.Parse(await stdout);
        }
        using var preview = await Run(false); Assert.Equal("Preview", preview.RootElement.GetProperty("Status").GetString());
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD"));
        using var commit = await Run(true); Assert.True(commit.RootElement.GetProperty("Committed").GetBoolean());
        using var replay = await Run(true); Assert.Equal("AlreadyExists", replay.RootElement.GetProperty("Status").GetString());
        Assert.Equal(1003, await Number(Sequence));
    }
}
