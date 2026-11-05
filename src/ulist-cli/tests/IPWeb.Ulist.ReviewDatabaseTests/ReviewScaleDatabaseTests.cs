using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
using Xunit.Abstractions;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewScaleDatabaseTests(ITestOutputHelper output) : IAsyncLifetime
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"review-scale-"+Guid.NewGuid().ToString("N"));
    private string connection="";
    private Guid? runId;
    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(root);Directory.CreateDirectory(Path.Combine(root,"empty-trust"));
        await new ReviewCaseDatabaseTests().InitializeAsync();connection=await ReviewRunDatabaseTests.ConnectionAsync();
    }
    public async Task DisposeAsync()
    {
        await Execute("""
            DELETE a FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@id;
            DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id;
            DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id;
            DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ>=1000;
            """);
        Directory.Delete(root,true);
    }
    private async Task Execute(string sql,int count=0)
    {
        await using var c=new SqlConnection(connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c){CommandTimeout=120};
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=(object?)runId??DBNull.Value;
        q.Parameters.Add("@count",SqlDbType.Int).Value=count;await q.ExecuteNonQueryAsync();
    }
    private void Progress(object value)
    {
        var text=JsonSerializer.Serialize(value);output.WriteLine("scale-evidence:"+text);
        if(Environment.GetEnvironmentVariable("ULIST_SCALE_PROGRESS_FILE") is {} path)File.AppendAllText(path,text+Environment.NewLine);
    }
    private async Task<JsonElement> Command(ReviewHttpsProxy proxy,int count,params string[] args)
    {
        var dir=new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null&&!Directory.Exists(Path.Combine(dir.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli")))dir=dir.Parent;
        Assert.NotNull(dir);
        var start=new ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
        start.ArgumentList.Add(Path.Combine(dir!.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli/bin/Debug/net10.0/ulist.dll"));
        start.ArgumentList.Add("expertise-review");foreach(var a in args)start.ArgumentList.Add(a);
        start.ArgumentList.Add("--connection-env");start.ArgumentList.Add("ULIST_SCALE_CONNECTION");
        start.Environment["ULIST_SCALE_CONNECTION"]=connection;start.Environment["OPENAI_API_KEY"]="synthetic-test-key";
        start.Environment["ULIST_REVIEW_SETTINGS_FILE"]=Path.Combine(root,"settings.json");start.Environment["ULIST_REVIEW_RULES_FILE"]=Path.Combine(root,"rules.json");
        foreach(var key in new[]{"HTTPS_PROXY","https_proxy","HTTP_PROXY","http_proxy"})start.Environment[key]=proxy.Address;
        foreach(var key in new[]{"ALL_PROXY","all_proxy","NO_PROXY","no_proxy"})start.Environment[key]="";
        start.Environment["SSL_CERT_FILE"]=proxy.RootCertificate;start.Environment["SSL_CERT_DIR"]=Path.Combine(root,"empty-trust");
        using var process=Process.Start(start)!;var timer=Stopwatch.StartNew();
        var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
        long peak=0;var last=TimeSpan.Zero;
        try
        {
            while(!process.HasExited)
            {
                process.Refresh();peak=Math.Max(peak,process.WorkingSet64);
                if(timer.Elapsed-last>TimeSpan.FromSeconds(30))
                {last=timer.Elapsed;Progress(new{Count=count,Stage=args[0],Running=true,Seconds=timer.Elapsed.TotalSeconds,Http=proxy.Requests.Count,PeakWorkingSetBytes=peak});}
                if(timer.Elapsed>TimeSpan.FromMinutes(45))throw new TimeoutException("SyntheticScaleProcessTimeout");
                await Task.Delay(250);
            }
        }
        finally{if(!process.HasExited){process.Kill(true);await process.WaitForExitAsync();}}
        var text=await stdout;var error=await stderr;
        foreach(var secret in new[]{connection,"synthetic-test-key","合成姓名","private-id"})Assert.DoesNotContain(secret,text+error);
        Progress(new{Count=count,Stage=args[0],Running=false,Seconds=timer.Elapsed.TotalSeconds,ExitCode=process.ExitCode,Http=proxy.Requests.Count,PeakWorkingSetBytes=peak});
        Assert.Equal("",error);Assert.Equal(0,process.ExitCode);
        using var json=JsonDocument.Parse(text);return json.RootElement.Clone();
    }
    [Theory]
    [InlineData(37)]
    [InlineData(16720)]
    public async Task FullCliReplayConservesCasesJobsAttemptsAndWorkbook(int count)
    {
        var timer=Stopwatch.StartNew();
        await Execute("""
            UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=REPLICATE(N'文',36);
            UPDATE dbo.SYS_B_TEACHER_WRONG SET EXPERTISE=N'短研究';
            WITH numbers AS (SELECT 1 n UNION ALL SELECT n+1 FROM numbers WHERE n<@count)
            INSERT dbo.QC_TEACHER_EXPERTISE(RPT_SEQ,QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE,IMPORT_BATCH_ID,SOURCE_ROW_ID)
            SELECT 1000+n,CONCAT('qc',n),1,q.PERIOD_KEY,q.UNIVERSITY_KEY,q.UNIT_NAME,q.TEACHER_KEY,CONCAT(N'=原始',n),q.CHECK_STATUS,q.ACTIVE,q.TRX_DATE,q.TRX_USER_KEY,q.TRX_USER_SERIAL_KEY,q.DATA_SOURCE,N'case-batch',CASE WHEN n%2=0 THEN 'normal-row' ELSE 'wrong-row' END
            FROM numbers JOIN dbo.QC_TEACHER_EXPERTISE q ON q.RPT_SEQ=CASE WHEN n%2=0 THEN 100 ELSE 102 END OPTION(MAXRECURSION 0);
            DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ BETWEEN 100 AND 102;
            """,count);
        var settings=ReviewCaseDatabaseTests.Settings with{Execution=new(60,3,8)};
        var rules=new ReviewRules(1,"全量合成規則",new Dictionary<string,string>{{"A","無誤"},{"D","內容待複核"},{"K","超過35字"}},
            new Dictionary<string,string>{{"A","無誤規則"},{"D","內容規則"},{"K","字數規則"},{"REVIEW","人工複核"}});
        await File.WriteAllTextAsync(Path.Combine(root,"settings.json"),ReviewPreparation.CanonicalJson(settings));
        await File.WriteAllTextAsync(Path.Combine(root,"rules.json"),ReviewPreparation.CanonicalJson(rules));
        await using var proxy=new ReviewHttpsProxy(root);
        proxy.Reply=(request,_)=>
        {
            if(request.Path!="/v1/decisions")return Task.FromResult(ReviewHttpsProxy.Success(request));
            using var doc=JsonDocument.Parse(request.Body);var q=doc.RootElement.GetProperty("questions")[0];
            var choices=q.GetProperty("choices").EnumerateArray().Select(x=>x.GetProperty("value").GetString()!).ToArray();Assert.DoesNotContain("K",choices);
            return Task.FromResult(new ReviewProxyReply(200,JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=q.GetProperty("name").GetString(),type="choice",choice="D",confidence=.9,
                probabilities=choices.Select(x=>new{value=x,probability=x=="D"?1d:0d}).ToArray()}},usage=new{input_tokens=10,output_tokens=5}})));
        };
        var prepared=await Command(proxy,count,"prepare","--year","115","--section","first","--source","all","--batch","case-batch","--expected-count",count.ToString(CultureInfo.InvariantCulture),"--actor","test");
        runId=prepared.GetProperty("RunId").GetGuid();var key=prepared.GetProperty("RunKey").GetString()!;Assert.Equal(count,prepared.GetProperty("Cases").GetInt32());Assert.Empty(proxy.Requests);
        await File.WriteAllTextAsync(Path.Combine(root,"settings.json"),"changed invalid deployment");
        await Command(proxy,count,"run","--run-key",key,"--actor","test","--artifact-dir",root);
        var jobs=count*2+count/2;Assert.Equal(jobs,proxy.Requests.Count);
        var summary=await Command(proxy,count,"status","--run-key",key);
        Assert.Equal("Completed",summary.GetProperty("Status").GetString());
        foreach(var field in new[]{"Cases","CompletedCases","DecisionJobs"})Assert.Equal(count,summary.GetProperty(field).GetInt32());
        Assert.Equal(count+count/2,summary.GetProperty("RemarkJobs").GetInt32());
        foreach(var field in new[]{"SuccessfulJobs","Attempts","UnknownCostAttempts"})Assert.Equal(jobs,summary.GetProperty(field).GetInt32());
        Assert.Empty(summary.GetProperty("KnownCosts").EnumerateObject());
        await Command(proxy,count,"run","--run-key",key,"--actor","test","--artifact-dir",root);Assert.Equal(jobs,proxy.Requests.Count);
        var path=Path.Combine(root,"review.xlsx");var exported=await Command(proxy,count,"export","--run-key",key,"--output",path);Assert.Equal(jobs,proxy.Requests.Count);
        Assert.Equal(count,exported.GetProperty("Receipt").GetProperty("Cases").GetInt32());
        var digest=Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(path)));Assert.Equal(digest,exported.GetProperty("Receipt").GetProperty("Sha256").GetString());
        VerifyWorkbook(path,count);
        if(count==37)
        {
            var damaged=Path.Combine(root,"missing-row.xlsx");File.Copy(path,damaged);
            using(var book=SpreadsheetDocument.Open(damaged,true))
            {
                var part=book.WorkbookPart!;var sheet=part.Workbook!.Sheets!.Elements<Sheet>().Single(s=>s.Name=="正式檢核");
                var worksheet=((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!;
                worksheet.Descendants<Row>().Last().Remove();worksheet.Save();
            }
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(()=>VerifyWorkbook(damaged,count));
            Progress(new{Count=count,Stage="negative-control",MissingWorkbookRowDetected=true});
        }
        await using(var c=new SqlConnection(connection))
        {
            await c.OpenAsync();await using var q=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ>=1000 AND ACTIVE='Y' AND CHECK_STATUS='N'; SELECT COUNT(*) FROM dbo.QCT_EXPERTISE_ERROR WHERE QC_RPT_SEQ>=1000",c);
            await using var r=await q.ExecuteReaderAsync();Assert.True(await r.ReadAsync());Assert.Equal(count,r.GetInt32(0));await r.NextResultAsync();Assert.True(await r.ReadAsync());Assert.Equal(0,r.GetInt32(0));
        }
        Progress(new{Count=count,Stage="verified",Cases=count,MultiOptionCases=count/2,Jobs=jobs,Http=proxy.Requests.Count,WorkbookSha256=digest,Seconds=timer.Elapsed.TotalSeconds});
    }
    private static void VerifyWorkbook(string path,int count)
    {
        using var book=SpreadsheetDocument.Open(path,false);var part=book.WorkbookPart!;
        var sheets=part.Workbook!.Sheets!.Elements<Sheet>().ToArray();Assert.Equal(4,sheets.Length);
        WorksheetPart Get(string name)=>(WorksheetPart)part.GetPartById(sheets.Single(s=>s.Name==name).Id!);
        var rows=Get("正式檢核").Worksheet!.Descendants<Row>().Skip(2).ToArray();Assert.Equal(count,rows.Length);
        for(var i=0;i<count;i++)
        {
            var cells=rows[i].Elements<Cell>().ToArray();Assert.Equal(19,cells.Length);
            Assert.Equal("case-"+(i+1).ToString("D6",CultureInfo.InvariantCulture),cells[0].InnerText);
            Assert.Equal("=原始"+(i+1).ToString(CultureInfo.InvariantCulture),cells[6].InnerText);
            Assert.Equal(CellValues.InlineString,cells[6].DataType!.Value);Assert.Empty(cells[15].InnerText);Assert.Empty(cells[16].InnerText);
            if((i+1)%2==0){Assert.Contains("D、K",cells[8].InnerText);Assert.Equal("是",cells[17].InnerText);Assert.Equal(4u,cells[0].StyleIndex!.Value);}
            else Assert.StartsWith("D｜",cells[8].InnerText);
        }
        Assert.Equal(count+count/2,Get("逐選項備註").Worksheet!.Descendants<Row>().Count()-1);
        Assert.All(part.WorksheetParts,p=>Assert.Empty(p.Worksheet!.Descendants<CellFormula>()));
    }
}
