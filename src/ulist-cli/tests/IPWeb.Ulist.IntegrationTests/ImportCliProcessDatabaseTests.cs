using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

/// <summary>由已核對marker的容器啟動真正CLI；不使用命令handler或store替身。</summary>
public sealed class ImportCliProcessDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database=new();
    private string connection="",root="";
    private string Output=>Path.Combine(root,"result");
    public async Task InitializeAsync()
    {
        await database.InitializeAsync();
        connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        root=Path.Combine(Path.GetTempPath(),"ulist-cli-process-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        await using var c=await ContainerDatabaseTests.OpenAsync();
        await using var q=new SqlCommand("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000001',1,114,1,'Y','2026/11/03 00:00:00','fixture',1);
            INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,RPT_MST_KEY,IMPORT_TYPE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('published',1,'baseline','9999',N'唯讀基準校','Tech','Public','University','000000000001','SECOND','Y','2026/11/03 00:00:00','fixture',1);
            """,c);
        await q.ExecuteNonQueryAsync();
    }
    public async Task DisposeAsync()
    {
        await database.DisposeAsync();
        if(Directory.Exists(root))Directory.Delete(root,true);
    }

    private sealed record CliResult(int ExitCode,JsonElement Output);
    private async Task<CliResult> RunAsync(string target,string? temporary=null,string mode="commit")
    {
        // Published afresh by the container runner, never a stale working-tree artifact.
        var dll=Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL") ?? throw new InvalidOperationException("FreshCliRequired");
        Assert.True(File.Exists(dll));
        var fixture=Path.Combine(AppContext.BaseDirectory,"Fixtures","special-text-package");
        var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(var argument in new[]{dll,"import","--input",Path.Combine(fixture,"standard.xlsx"),"--manifest",Path.Combine(fixture,"manifest.json"),
            "--year","114","--semester","1","--section","third","--source","TVEDB","--mode",mode,
            "--connection-env","ULIST_PROCESS_TEST_CONNECTION","--result-dir",Output})start.ArgumentList.Add(argument);
        start.Environment["ULIST_PROCESS_TEST_CONNECTION"]=target;
        start.Environment["DOTNET_EnableDiagnostics"]="0";
        if(temporary is not null)start.Environment["TMPDIR"]=temporary;
        using var child=Process.Start(start)!;
        var stdout=child.StandardOutput.ReadToEndAsync();var stderr=child.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try{await child.WaitForExitAsync(timeout.Token);}
        catch{child.Kill(entireProcessTree:true);await child.WaitForExitAsync();throw;}
        var text=await stdout;var errors=await stderr;
        Assert.False((text+errors).Contains(new SqlConnectionStringBuilder(target).Password,StringComparison.Ordinal),"CredentialInProcessOutput");
        Assert.Equal("",errors);
        return new(child.ExitCode,JsonSerializer.Deserialize<JsonElement>(text));
    }
    private static void AssertOutcome(CliResult result,int exit,string status,bool? committed)
    {
        Assert.Equal(exit,result.ExitCode);Assert.Equal(status,result.Output.GetProperty("Status").GetString());
        var actual=result.Output.GetProperty("Committed");
        if(committed is null)Assert.Equal(JsonValueKind.Null,actual.ValueKind);else Assert.Equal(committed.Value,actual.GetBoolean());
    }
    private static async Task<long> Number(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);return Convert.ToInt64(await q.ExecuteScalarAsync(),CultureInfo.InvariantCulture);}

    private static async Task<IReadOnlyDictionary<string,string>> Snapshot()
    {
        await using var c=await ContainerDatabaseTests.OpenAsync();
        var tables=new List<string>();
        await using(var names=new SqlCommand("SELECT name FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') ORDER BY name",c))
        await using(var reader=await names.ExecuteReaderAsync())while(await reader.ReadAsync())tables.Add(reader.GetString(0));
        var result=new SortedDictionary<string,string>(StringComparer.Ordinal);
        foreach(var table in tables)
        {
            await using var q=new SqlCommand("SELECT * FROM dbo.["+table.Replace("]","]]",StringComparison.Ordinal)+"]",c);
            await using var r=await q.ExecuteReaderAsync();var rows=new List<string>();
            while(await r.ReadAsync())
            {
                var values=new object?[r.FieldCount];for(var i=0;i<values.Length;i++)values[i]=r.IsDBNull(i)?null:r.GetValue(i);
                rows.Add(JsonSerializer.Serialize(values));
            }
            rows.Sort(StringComparer.Ordinal);
            result.Add(table,Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(rows)))));
        }
        return result;
    }
    private static void AssertSame(IReadOnlyDictionary<string,string> before,IReadOnlyDictionary<string,string> after)
    {Assert.Equal(before.Keys,after.Keys);foreach(var table in before.Keys)Assert.Equal(before[table],after[table]);}
    private static string[] ReportFiles(string path)=>Directory.GetFiles(path).Order(StringComparer.Ordinal).Select(p=>Path.GetFileName(p)+":"+Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(p)))).ToArray();
    private static async Task AssertOneImport()
    {
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION"));
        Assert.Equal(5,await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER"));
        Assert.Equal(2,await Number("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        var mappings=await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP");Assert.True(mappings>5);
        Assert.Equal(1000+mappings,await Number("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }

    [Fact]
    [Trait("CaseId","D06")]
    public async Task MissingTargetTableFailsRealCliAndRollsBackBeforeAnyDurableImport()
    {
        var before=await Snapshot();
        await using var c=await ContainerDatabaseTests.OpenAsync();
        await using(var rename=new SqlCommand("EXEC sys.sp_rename N'dbo.SYS_B_TEACHER',N'I21_WRONG_SCHEMA_TEACHER'",c))
            await rename.ExecuteNonQueryAsync();
        try
        {
            // SqlBulkCopy wraps missing destination SQL 208 in InvalidOperationException;
            // the CLI's existing contract maps that exception to rejection (3), not technical failure (4).
            using var probe=new DataTable();probe.Columns.Add("TEACHER_KEY",typeof(string));probe.Rows.Add("schema-probe");
            using var bulk=new SqlBulkCopy(c){DestinationTableName="dbo.SYS_B_TEACHER"};
            bulk.ColumnMappings.Add("TEACHER_KEY","TEACHER_KEY");
            var missing=await Assert.ThrowsAsync<InvalidOperationException>(()=>bulk.WriteToServerAsync(probe));
            Assert.Equal(208,Assert.IsType<SqlException>(missing.InnerException).Number);
            AssertOutcome(await RunAsync(connection),3,"ImportRejected",false);
            Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
            Assert.Equal(1000,await Number("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
            Assert.False(Directory.Exists(Output));
        }
        finally
        {
            await using var restore=new SqlCommand("EXEC sys.sp_rename N'dbo.I21_WRONG_SCHEMA_TEACHER',N'SYS_B_TEACHER'",c);
            await restore.ExecuteNonQueryAsync();
        }
        AssertSame(before,await Snapshot());
        AssertOutcome(await RunAsync(connection),2,"CommittedWithIssues",true);await AssertOneImport();
    }

    [Fact]
    [Trait("CaseId","D09")]
    public async Task PublicationFailureExitsFiveAndReceiptRecoveryOnlyPublishesIdenticalArchive()
    {
        await File.WriteAllTextAsync(Output,"destination occupied");
        var failed=await RunAsync(connection);
        AssertOutcome(failed,5,"CommittedReportPending",true);Assert.False(failed.Output.GetProperty("ReportPublished").GetBoolean());
        Assert.Equal("destination occupied",await File.ReadAllTextAsync(Output));await AssertOneImport();
        // Recovery must use the durable archive even when preparing against current references is impossible.
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var removeBaseline=new SqlCommand("DELETE dbo.SYS_B_PERIOD",c))await removeBaseline.ExecuteNonQueryAsync();
        var committed=await Snapshot();
        File.Delete(Output);
        var recovered=await RunAsync(connection);AssertOutcome(recovered,2,"AlreadyImported",true);
        Assert.True(recovered.Output.GetProperty("ReportPublished").GetBoolean());
        Assert.Equal(failed.Output.GetProperty("ArchiveSha256").GetString(),recovered.Output.GetProperty("ArchiveSha256").GetString());
        AssertSame(committed,await Snapshot());var files=ReportFiles(Output);Assert.Equal(7,files.Length);
        AssertOutcome(await RunAsync(connection),2,"AlreadyImported",true);
        Assert.Equal(files,ReportFiles(Output));AssertSame(committed,await Snapshot());
    }

    [Fact]
    [Trait("CaseId","D10")]
    public async Task ReportArchiveFilesystemFailureExitsFourAndRollsBackAllTablesAndSequence()
    {
        var before=await Snapshot();var blocked=Path.Combine(root,"not-a-directory");await File.WriteAllTextAsync(blocked,"keep");
        AssertOutcome(await RunAsync(connection,blocked),4,"ImportFailed",false);
        AssertSame(before,await Snapshot());Assert.False(Directory.Exists(Output));
        Assert.Equal("keep",await File.ReadAllTextAsync(blocked));
        AssertOutcome(await RunAsync(connection),2,"CommittedWithIssues",true);await AssertOneImport();
    }

    [Theory]
    [Trait("CaseId","D10")]
    [InlineData(CommitFault.BeforeRequest)]
    [InlineData(CommitFault.AfterResponse)]
    [InlineData(CommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RealCliCommitConnectionFaultReportsDurableStateAndRetriesWithoutDuplicates(CommitFault fault)
    {
        var before=await Snapshot();
        await using var proxy=await CommitFaultProxy.StartAsync(connection,fault);
        var interrupted=await RunAsync(proxy.ConnectionString);proxy.AssertInjected();
        if(fault==CommitFault.BeforeRequest)
        {AssertOutcome(interrupted,4,"ImportFailed",false);AssertSame(before,await Snapshot());Assert.False(Directory.Exists(Output));}
        else if(fault==CommitFault.AfterResponseAndReconnectUnavailable)
        {AssertOutcome(interrupted,4,"CommitOutcomeUnknown",null);await AssertOneImport();Assert.False(Directory.Exists(Output));}
        else
        {AssertOutcome(interrupted,2,"AlreadyImported",true);await AssertOneImport();Assert.True(Directory.Exists(Output));}
        var durable=await Snapshot();
        var recovered=await RunAsync(connection);
        AssertOutcome(recovered,2,fault==CommitFault.BeforeRequest?"CommittedWithIssues":"AlreadyImported",true);
        if(fault!=CommitFault.BeforeRequest)AssertSame(durable,await Snapshot());
        await AssertOneImport();var once=await Snapshot();var files=ReportFiles(Output);
        AssertOutcome(await RunAsync(connection),2,"AlreadyImported",true);
        AssertSame(once,await Snapshot());Assert.Equal(files,ReportFiles(Output));
    }
}
