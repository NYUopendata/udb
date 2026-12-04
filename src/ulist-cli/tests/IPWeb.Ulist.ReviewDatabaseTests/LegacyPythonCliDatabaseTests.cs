using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class LegacyPythonCliDatabaseTests : IAsyncLifetime
{
    private readonly LegacyPythonImportReportDatabaseTests setup=new();
    private readonly TcpListener trap=new(IPAddress.Loopback,0);
    private string? connectionOverride;
    private string Key=>LegacyPythonImportSnapshots.RunKey(setup.Manifest.Sha256);
    public async Task InitializeAsync(){await setup.InitializeAsync();trap.Start();}
    public async Task DisposeAsync()
    {
        try
        {
            await Scalar("DELETE r FROM dbo.QC_EXPERTISE_AI_RESULT r JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID WHERE n.RUN_KEY=@key; DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_KEY=@key; SELECT 0");
            await setup.DisposeAsync();
        }
        finally{trap.Stop();}
    }
    private async Task<object> Scalar(string sql)
    {
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@key",SqlDbType.Char,64).Value=Key;return (await q.ExecuteScalarAsync())!;
    }
    private Task<object> Human()=>Scalar("SELECT (SELECT * FROM dbo.QC_TEACHER_EXPERTISE ORDER BY RPT_SEQ FOR JSON PATH)+(SELECT * FROM dbo.QCT_EXPERTISE_ERROR ORDER BY RPT_SEQ FOR JSON PATH)");
    private Task<StoredLegacyPythonImport?> Stored()=>new SqlLegacyPythonImportStore(setup.Connection).FindByKeyAsync(Key);
    private async Task<(int Code,JsonElement Json)> Command(params string[] args)
    {
        var dir=new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null&&!Directory.Exists(Path.Combine(dir.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli")))dir=dir.Parent;
        Assert.NotNull(dir);
        var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        start.ArgumentList.Add(Path.Combine(dir!.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli/bin/Debug/net10.0/ulist.dll"));
        start.ArgumentList.Add("expertise-review");foreach(var a in args)start.ArgumentList.Add(a);
        start.ArgumentList.Add("--connection-env");start.ArgumentList.Add("ULIST_LEGACY_TEST_CONNECTION");
        start.Environment["ULIST_LEGACY_TEST_CONNECTION"]=connectionOverride??setup.Connection;
        start.Environment["ULIST_REVIEW_SETTINGS_FILE"]=Path.Combine(setup.Fixture.Root,"missing-settings.json");
        start.Environment["ULIST_REVIEW_RULES_FILE"]=Path.Combine(setup.Fixture.Root,"missing-rules.json");
        start.Environment["OPENAI_API_KEY"]="synthetic-legacy-no-http-key";
        var proxy="http://127.0.0.1:"+((IPEndPoint)trap.LocalEndpoint).Port;
        foreach(var name in new[]{"HTTP_PROXY","HTTPS_PROXY","ALL_PROXY","http_proxy","https_proxy","all_proxy"})start.Environment[name]=proxy;
        start.Environment["NO_PROXY"]="";start.Environment["no_proxy"]="";
        using var process=Process.Start(start)!;
        var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
        try{await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));}
        finally{if(!process.HasExited)process.Kill(true);}
        Assert.False(trap.Pending());var text=await stdout;var error=await stderr;
        foreach(var secret in new[]{setup.Connection,connectionOverride??setup.Connection,"synthetic-legacy-no-http-key","合成姓名","teacher1","量子"})
        {Assert.DoesNotContain(secret,text);Assert.DoesNotContain(secret,error);}
        Assert.Equal("",error);using var json=JsonDocument.Parse(text);return(process.ExitCode,json.RootElement.Clone());
    }
    private Task<(int Code,JsonElement Json)> Report()=>Command("import-python","report","--artifact-dir",setup.Fixture.Root,"--manifest",setup.Manifest.Path);
    private Task<(int Code,JsonElement Json)> Commit(JsonElement report)=>Command("import-python","commit","--artifact-dir",setup.Fixture.Root,"--manifest",setup.Manifest.Path,
        "--manifest-hash",report.GetProperty("ManifestHash").GetString()!,"--report-hash",report.GetProperty("ReportHash").GetString()!,"--actor","test");
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ImportStatusExportAndRepeatUseRealProcessesWithZeroHttp(bool partial)
    {
        var human=await Human();var path=Path.Combine(setup.Fixture.Root,"openai/case_00002.response.json");var bytes=await File.ReadAllBytesAsync(path);
        if(partial)File.Delete(path);
        var reported=await Report();Assert.Equal(partial?2:0,reported.Code);var report=reported.Json.GetProperty("Report");
        Assert.Equal(2,report.GetProperty("Total").GetInt32());Assert.Equal(partial?1:0,report.GetProperty("Exceptions").GetInt32());
        var imported=await Commit(report);Assert.Equal(partial?2:0,imported.Code);var before=(await Stored())!;
        var repeated=await Commit(report);Assert.Equal(partial?2:0,repeated.Code);Assert.Equal(0,repeated.Json.GetProperty("Receipt").GetProperty("Added").GetInt32());
        var again=(await Stored())!;Assert.Equal(before.Snapshot.InputHash,again.Snapshot.InputHash);
        foreach(var pair in before.Results.Zip(again.Results)){Assert.Equal(pair.First.ResultId,pair.Second.ResultId);Assert.Equal(pair.First.RowVersion,pair.Second.RowVersion);}
        if(partial)
        {
            var status=await Command("status","--run-key",Key);Assert.Equal("Partial",status.Json.GetProperty("Status").GetString());
            Assert.Equal(1,status.Json.GetProperty("Exceptions").GetInt32());
            await File.WriteAllBytesAsync(path,bytes);var fixedReport=await Report();Assert.Equal(0,fixedReport.Code);
            var fixedCommit=await Commit(fixedReport.Json.GetProperty("Report"));Assert.Equal(0,fixedCommit.Code);
            Assert.Equal(1,fixedCommit.Json.GetProperty("Receipt").GetProperty("Added").GetInt32());
        }
        File.Delete(Path.Combine(setup.Fixture.Root,"prepared.json"));
        var summary=await Command("status","--run-key",Key);Assert.Equal(0,summary.Code);
        Assert.Equal("LegacyPython",summary.Json.GetProperty("Origin").GetString());Assert.Equal("Completed",summary.Json.GetProperty("Status").GetString());
        Assert.Equal(2,summary.Json.GetProperty("Cases").GetInt32());Assert.Equal(3,summary.Json.GetProperty("RemarkJobs").GetInt32());
        Assert.Equal(JsonValueKind.Null,summary.Json.GetProperty("Attempts").ValueKind);Assert.Equal(JsonValueKind.Null,summary.Json.GetProperty("EstimatedCost").ValueKind);
        var output=Path.Combine(setup.Fixture.Root,"review.xlsx");
        var exported=await Command("export","--run-key",Key,"--output",output);Assert.Equal(0,exported.Code);
        using(var xlsx=SpreadsheetDocument.Open(output,false))
        {
            var sheets=xlsx.WorkbookPart!.WorksheetParts.ToArray();Assert.Equal(4,sheets.Length);
            var text=string.Join("",sheets.Select(s=>s.Worksheet!.InnerText));Assert.Contains("合成姓名",text);Assert.Contains("歷史",text);Assert.Contains("Incomplete",text);
            Assert.Contains(LegacyPythonImportSnapshots.Decode((await Stored())!.Snapshot).Models[0].Evidence.Remarks[0].Result!.Note,text);
        }
        var original=await File.ReadAllBytesAsync(output);Assert.Equal(6,(await Command("export","--run-key",Key,"--output",output)).Code);
        Assert.Equal(original,await File.ReadAllBytesAsync(output));
        var replaced=await Command("export","--run-key",Key,"--output",output,"--overwrite");Assert.Equal(0,replaced.Code);
        Assert.Equal(original,await File.ReadAllBytesAsync(Path.Combine(setup.Fixture.Root,replaced.Json.GetProperty("Receipt").GetProperty("Backup").GetString()!)));
        var rejected=await Command("run","--run-key",Key,"--actor","test","--artifact-dir",setup.Fixture.Root);
        Assert.Equal(3,rejected.Code);Assert.Equal("LegacyRunNotExecutable",rejected.Json.GetProperty("Status").GetString());
        Assert.Equal(human,await Human());Assert.Equal(0,(int)await Scalar("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID WHERE n.RUN_KEY=@key"));
    }
    [Theory]
    [InlineData("artifact")][InlineData("target")]
    public async Task ChangedReportReturnsConflictWithoutCreatingRun(string change)
    {
        var report=(await Report()).Json.GetProperty("Report");
        if(change=="artifact")File.Delete(Path.Combine(setup.Fixture.Root,"openai/case_00002.response.json"));
        else await Scalar("UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=N'變更' WHERE RPT_SEQ=100; SELECT 0");
        var rejected=await Commit(report);Assert.Equal(6,rejected.Code);Assert.Equal("ReviewConflict",rejected.Json.GetProperty("Status").GetString());Assert.Null(await Stored());
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task CommitUnknownReturnsKeyAndCanBeReconciledInNewProcess(ReviewCommitFault fault)
    {
        var report=(await Report()).Json.GetProperty("Report");
        await using var proxy=await ReviewCommitFaultProxy.StartAsync(setup.Connection,fault);
        connectionOverride=proxy.ConnectionString;
        var unknown=await Commit(report);Assert.Equal(4,unknown.Code);Assert.Equal("CommitOutcomeUnknown",unknown.Json.GetProperty("Status").GetString());
        Assert.Equal(Key,unknown.Json.GetProperty("RunKey").GetString());proxy.AssertInjected();connectionOverride=null;
        var stored=await Stored();Assert.Equal(fault!=ReviewCommitFault.BeforeRequest,stored is not null);
        if(stored is not null)Assert.Equal(2,(await Command("status","--run-key",Key)).Json.GetProperty("Cases").GetInt32());
        var retry=await Commit(report);Assert.Equal(0,retry.Code);Assert.Equal(stored is null?2:0,retry.Json.GetProperty("Receipt").GetProperty("Added").GetInt32());
        Assert.Equal(2,(await Stored())!.Results.Count);
    }

}
