using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

/// <summary>由已核對marker的容器啟動真正CLI；不使用命令handler或store替身。</summary>
public sealed class ImportCliProcessDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database=new();
    private LoopbackHttpServer http = null!;
    private string connection="",root="";
    private string Output=>Path.Combine(root,"result");
    public async Task InitializeAsync()
    {
        await database.InitializeAsync();
        http = new LoopbackHttpServer();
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
        await http.DisposeAsync();
        if(Directory.Exists(root))Directory.Delete(root,true);
    }

    private sealed record CliResult(int ExitCode,JsonElement Output);
    private async Task<CliResult> RunAsync(string target,string? temporary=null,string mode="commit",string? replace=null,
        string fixtureName="special-text-package")
    {
        // Published afresh by the container runner, never a stale working-tree artifact.
        var dll=Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL") ?? throw new InvalidOperationException("FreshCliRequired");
        Assert.True(File.Exists(dll));
        var fixture=Path.Combine(AppContext.BaseDirectory,"Fixtures",fixtureName);
        var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(var argument in new[]{dll,"import","--input",Path.Combine(fixture,"standard.xlsx"),"--manifest",Path.Combine(fixture,"manifest.json"),
            "--year","114","--semester","1","--section","third","--source","TVEDB","--mode",mode,
            "--connection-env","ULIST_PROCESS_TEST_CONNECTION","--result-dir",Output})start.ArgumentList.Add(argument);
        if(replace is not null){start.ArgumentList.Add("--replace-batch");start.ArgumentList.Add(replace);}
        start.Environment["ULIST_PROCESS_TEST_CONNECTION"]=target;
        start.Environment["ULIST_CONTAINER_HTTP_TEST_PROXY"] = http.BaseUrl;
        start.Environment["DOTNET_EnableDiagnostics"]="0";
        // All synthetic URLs terminate at this test server; it never forwards CONNECT or GET externally.
        foreach (var name in new[] { "HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY", "http_proxy", "https_proxy", "all_proxy" })
            start.Environment[name] = http.BaseUrl;
        start.Environment["NO_PROXY"] = ""; start.Environment["no_proxy"] = "";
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

    internal static async Task<IReadOnlyDictionary<string,string>> Snapshot()
        => (await CaptureRows()).ToDictionary(t=>t.Key,t=>Convert.ToHexStringLower(
            SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(t.Value)))));

    private static async Task<IReadOnlyDictionary<string,string[]>> CaptureRows()
    {
        await using var c=await ContainerDatabaseTests.OpenAsync();
        var tables=new List<string>();
        await using(var names=new SqlCommand("SELECT name FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') ORDER BY name",c))
        await using(var reader=await names.ExecuteReaderAsync())while(await reader.ReadAsync())tables.Add(reader.GetString(0));
        var result=new SortedDictionary<string,string[]>(StringComparer.Ordinal);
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
            result.Add(table,rows.ToArray());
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
    [Trait("CaseId", "R25")]
    public async Task RealCliRejectsHtmlEncodedCellsFromPythonExcelAndArchivesEveryColumnWithoutRewriting()
    {
        const string fixtureName = "html-encoding-package";
        var fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", fixtureName);
        var package = new StandardImportPackageReader().Read(Path.Combine(fixture, "standard.xlsx"), Path.Combine(fixture, "manifest.json"),
            new(114, 1, "third", "synthetic-html-encoding"));
        var teachers = package.Tables.Single(t => t.Schema.Name == "系聘教師").Rows;
        Assert.Equal(new[] { "&amp;", "&nbsp;", "&#123;", "&#x4E00;", "一般 & 文字" }, teachers.Select(r => r.Text("教師姓名")));
        Assert.Equal("&AMP;", teachers[0].Text("學術專長"));
        var expected = teachers.Take(4).Select(r => r.SourceRowId + ":教師姓名")
            .Append(teachers[0].SourceRowId + ":學術專長").Order(StringComparer.Ordinal).ToArray();
        void AssertReport()
        {
            using var workbook = SpreadsheetDocument.Open(Path.Combine(Output, "import-result.xlsx"), false);
            var part = workbook.WorkbookPart!;
            string[][] Rows(string name)
            {
                var sheet = part.Workbook!.Descendants<Sheet>().Single(s => s.Name == name);
                return ((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>().Skip(1)
                    .Select(r => r.Elements<Cell>().Select(c => c.InnerText).ToArray()).ToArray();
            }
            var issues = Rows("Issues").Where(r => r[7] == "UL-R26").ToArray();
            Assert.Equal(expected, issues.Select(r => r[0] + ":" + r[8]).Order(StringComparer.Ordinal));
            Assert.All(issues, r => { Assert.Equal("Rejected", r[10]); Assert.Equal("系聘教師", r[5]); Assert.NotEmpty(r[4]); });
            Assert.Equal(teachers.Take(4).Select(r => r.SourceRowId).Order(), Rows("Rejected").Select(r => r[0]).Order());
        }
        var before = await Snapshot();
        AssertOutcome(await RunAsync(connection, mode: "validate", fixtureName: fixtureName), 2, "ValidatedWithIssues", false);
        AssertSame(before, await Snapshot());
        AssertReport();
        Directory.Delete(Output, true);
        AssertOutcome(await RunAsync(connection, fixtureName: fixtureName), 2, "CommittedWithIssues", true);
        AssertReport();
        Assert.Equal(1, await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER WHERE TEACHER_NAME=N'一般 & 文字'"));
        Assert.Equal(1, await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER"));
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER_WRONG"));
        Assert.Equal(5, await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R26' AND DISPOSITION='Rejected'"));
        Assert.Equal(4, await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SOURCE_RESULT WHERE DISPOSITION='Rejected'"));
        Assert.Equal(0, await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP M JOIN dbo.ULIST_IMPORT_ISSUE I ON I.BATCH_ID=M.BATCH_ID AND I.SOURCE_ROW_ID=M.SOURCE_ROW_ID WHERE I.CODE='UL-R26'"));
        var once = await Snapshot(); var reports = ReportFiles(Output); var requests = http.Requests.Count;
        AssertOutcome(await RunAsync(connection, fixtureName: fixtureName), 2, "AlreadyImported", true);
        AssertSame(once, await Snapshot()); Assert.Equal(reports, ReportFiles(Output)); Assert.Equal(requests, http.Requests.Count);
    }

    [Fact]
    public async Task RealCliArchivesAllUrlChecksAndReplayDoesNotAccessNetworkAgain()
    {
        AssertOutcome(await RunAsync(connection), 2, "CommittedWithIssues", true);
        using var report = JsonDocument.Parse(File.ReadAllText(Path.Combine(Output, "import-result.json")));
        Assert.Equal("Completed", report.RootElement.GetProperty("UrlInspectionStatus").GetString());
        var checks = report.RootElement.GetProperty("UrlInspection").GetProperty("Rows");
        // The standard synthetic package has one school and one department; unit sheet is explicitly empty.
        Assert.Equal(2, checks.GetArrayLength());
        Assert.Contains(checks.EnumerateArray(), x => x.GetProperty("Column").GetString() == "學校網址");
        Assert.Contains(checks.EnumerateArray(), x => x.GetProperty("Column").GetString() == "學系網址");
        Assert.NotEmpty(http.Requests);
        var requests = http.Requests.Count;
        var before = await Snapshot(); var files = ReportFiles(Output);
        AssertOutcome(await RunAsync(connection), 2, "AlreadyImported", true);
        Assert.Equal(requests, http.Requests.Count);
        AssertSame(before, await Snapshot()); Assert.Equal(files, ReportFiles(Output));
    }

    [Fact]
    [Trait("CaseId","D07")]
    public async Task RealCliReplacementPreservesAllExistingRowsAcrossYearProviderSemesterSectionAndBatch()
    {
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var seed=new SqlCommand("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000003',1,113,1,'Y','2026/11/03 00:00:00','fixture',1),
                  ('000000000004',1,114,2,'Y','2026/11/03 00:00:00','fixture',1);
            INSERT dbo.SYS_SEQ(ID,DESCRIPTION,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN)
            VALUES('OTHER_RPT','preserve other sequence',123,10,99999,8);
            UPDATE dbo.SYS_SEQ SET DESCRIPTION='preserve import settings',START_VAL=1,MAX_VAL=2147483647,ID_LEN=12 WHERE ID='SEQ_RPT';
            """,c))await seed.ExecuteNonQueryAsync();
        var scopes=new[]{
            (Batch:"outside-year",Year:113,Semester:1,Section:"third",Provider:"TVEDB",Reject:false),
            (Batch:"outside-provider",Year:114,Semester:1,Section:"third",Provider:"HEDB",Reject:false),
            (Batch:"outside-section",Year:114,Semester:1,Section:"first",Provider:"TVEDB",Reject:false),
            (Batch:"outside-semester",Year:114,Semester:2,Section:"third",Provider:"TVEDB",Reject:false),
            (Batch:"old-selected",Year:114,Semester:1,Section:"third",Provider:"TVEDB",Reject:false),
            (Batch:"outside-rejected",Year:113,Semester:1,Section:"first",Provider:"HEDB",Reject:true)
        };
        var store=new SqlImportBatchStore(connection);
        foreach(var scope in scopes)
        {
            // Synthetic arranged history: rebuild candidates for its actual period/provider.
            // These modified in-memory packages are not claimed to be reader-verified external workbooks.
            var original=ImportCommitDatabaseTests.Prepared(scope.Batch,scope.Section,scope.Reject);
            var package=original.Package with {
                Scope=new(scope.Year,scope.Semester,scope.Section,scope.Batch),
                Origins=original.Package.Origins.ToDictionary(o=>o.Key,o=>o.Value with {Provider=scope.Provider}),
                Tables=original.Package.Tables.Select(t=>new StandardSourceTable(t.Schema,t.Rows.Select(r=>new StandardSourceRow(r.Schema,r.RowNumber,
                    r.Schema.Headers.Select((h,i)=>h=="來源單位"?scope.Provider:h=="縣市別名稱"?"臺北市":r.Values[i]))).ToArray())).ToArray()
            };
            var references=new ImportReferenceSnapshot(scope.Year==113?"000000000003":scope.Semester==2?"000000000004":"000000000001",
                original.References.Systems,original.References.Cities);
            var campuses=original.Campuses with {Rows=original.Campuses.Rows.Select(r=>r with {Input=r.Input with {Provider=scope.Provider}}).ToArray()};
            var prepared=new PreparedImport(package,references,campuses,new ImportCandidatePlanner(new ImportStorageContract()).Build(package,references,campuses,DateTimeOffset.UnixEpoch));
            var request=ImportCommitIdentity.Create(package,new(),[],null);
            await store.CommitAsync(prepared,request,(receipt,map,ct)=>new CommittedImportReport().BuildAsync(prepared,receipt,map,ct));
        }
        Assert.Equal(6,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(6,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION"));
        var before=await CaptureRows();var sequence=await Number("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        // Existing histories must exercise normal, rejected and diagnostic rows, not just empty tables.
        foreach(var table in new[]{"SYS_B_UNIVERSITY","SYS_B_TEACHER","SYS_B_COLLEGE_WRONG","SYS_B_DEPARTMENT_WRONG",
            "SYS_B_DEP_DET_WRONG","SYS_B_TEACHER_WRONG","SBR_IMPORT_ERROR","ULIST_IMPORT_ISSUE"})Assert.NotEmpty(before[table]);
        AssertOutcome(await RunAsync(connection),6,"ExplicitBatchReplacementRequired",false);
        AssertRowsEqual(before,await CaptureRows());Assert.False(Directory.Exists(Output));

        var result=await RunAsync(connection,replace:"old-selected");
        AssertOutcome(result,2,"CommittedWithIssues",true);
        var batch=result.Output.GetProperty("Scope").GetProperty("BatchId").GetString()!;
        Assert.Equal("synthetic-special-text",batch);
        ImportCommitReceipt receipt;
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("SELECT RECEIPT_JSON FROM dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID=@batch",c))
        {q.Parameters.AddWithValue("@batch",batch);receipt=JsonSerializer.Deserialize<ImportCommitReceipt>((string)(await q.ExecuteScalarAsync())!)!;}
        // Seven data rows plus twelve provenance header rows; source conservation includes both.
        Assert.Equal(19,receipt.SourceRows);Assert.Equal(result.Output.GetProperty("Issues").GetInt32(),receipt.IssueCount);
        var added=receipt.CandidateTables.ToDictionary(t=>t.Key,t=>t.Value,StringComparer.Ordinal);
        added.Add("ULIST_IMPORT_BATCH",1);added.Add("ULIST_IMPORT_ROW_MAP",receipt.CandidateTables.Values.Sum());
        added.Add("ULIST_IMPORT_SOURCE_RESULT",receipt.SourceRows);added.Add("ULIST_IMPORT_ISSUE",receipt.IssueCount);
        var after=await CaptureRows();Assert.Equal(before.Keys,after.Keys);
        foreach(var table in before.Keys.Except(new[]{"SYS_SEQ","ULIST_IMPORT_SELECTION"}))
        {
            // All columns, including binary report archives, timestamps and NULLs; preserve duplicate counts.
            var actual=after[table].GroupBy(r=>r,StringComparer.Ordinal).ToDictionary(g=>g.Key,g=>g.Count());
            foreach(var old in before[table].GroupBy(r=>r,StringComparer.Ordinal))
                Assert.True(actual.GetValueOrDefault(old.Key)>=old.Count(),"ChangedOrMissingExistingRow:"+table);
            Assert.Equal(before[table].Length+added.GetValueOrDefault(table),after[table].Length);
        }
        // Selection replacement is the single authorized existing-row change; all five other scopes stay selected.
        var selections=before["ULIST_IMPORT_SELECTION"].Select(row=>{
            var values=JsonSerializer.Deserialize<JsonElement[]>(row)!;
            return values[4].GetString()=="old-selected" ? JsonSerializer.Serialize(new object[]{114,1,"third","TVEDB",batch}) : row;
        }).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(selections,after["ULIST_IMPORT_SELECTION"]);
        Assert.Equal(2,before["SYS_SEQ"].Length);
        var next=sequence+receipt.CandidateTables.Values.Sum();
        var sequences=before["SYS_SEQ"].Select(row=>{
            var values=JsonSerializer.Deserialize<object?[]>(row)!;
            if(((JsonElement)values[0]!).GetString()=="SEQ_RPT")values[2]=next;
            return JsonSerializer.Serialize(values);
        }).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(sequences,after["SYS_SEQ"]);
        Assert.Equal(next,await Number("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        var reports=ReportFiles(Output);Assert.Equal(7,reports.Length);
        AssertOutcome(await RunAsync(connection,replace:"old-selected"),2,"AlreadyImported",true);
        AssertRowsEqual(after,await CaptureRows());Assert.Equal(reports,ReportFiles(Output));
    }
    private static void AssertRowsEqual(IReadOnlyDictionary<string,string[]> before,IReadOnlyDictionary<string,string[]> after)
    {Assert.Equal(before.Keys,after.Keys);foreach(var table in before.Keys)Assert.Equal(before[table],after[table]);}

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
