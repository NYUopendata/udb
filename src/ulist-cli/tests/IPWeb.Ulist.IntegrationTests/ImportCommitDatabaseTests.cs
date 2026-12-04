using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class ImportCommitDatabaseTests : IAsyncLifetime
{
    private string connectionString = "";
    public async Task InitializeAsync()
    {
        await using var c = await ContainerDatabaseTests.OpenAsync();
        connectionString = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await ClearAsync(c);
        await using var seed = new SqlCommand("INSERT dbo.SYS_SEQ(ID,NOW_VALUE) VALUES('SEQ_RPT',1000)", c);
        await seed.ExecuteNonQueryAsync();
    }
    public async Task DisposeAsync()
    {
        await using var c = await ContainerDatabaseTests.OpenAsync(); await ClearAsync(c);
    }
    private static async Task ClearAsync(SqlConnection c)
    {
        // Only the isolated marker-checked container reaches this test helper.
        await using var query = new SqlCommand("SELECT name FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') ORDER BY CASE WHEN name IN ('ULIST_IMPORT_BATCH','ULIST_EXPERTISE_OPERATION','ULIST_MATERIAL_OPERATION') THEN 1 ELSE 0 END",c);
        var names = new List<string>(); await using (var r = await query.ExecuteReaderAsync()) while(await r.ReadAsync()) names.Add(r.GetString(0));
        foreach(var name in names)
        {
            await using var clear = new SqlCommand("DELETE dbo.[" + name.Replace("]", "]]", StringComparison.Ordinal) + "]", c);
            await clear.ExecuteNonQueryAsync();
        }
    }
    internal static PreparedImport Prepared(string batch = "batch-a", string section = "third", bool rejectSchool = false, string campusCategory = "校本部")
    {
        var root = Path.Combine(AppContext.BaseDirectory,"Fixtures","standard-package");
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"manifest.json")));
        var m = json.RootElement;
        var p = new StandardImportPackageReader().Read(Path.Combine(root,"standard.xlsx"),Path.Combine(root,"manifest.json"),
            new(m.GetProperty("year").GetInt32(),m.GetProperty("semester").GetInt32(),m.GetProperty("section").GetString()!,m.GetProperty("batch_id").GetString()!));
        p = p with { Scope = p.Scope with { BatchId = batch, Section = section } };
        void Change(string sheet, Dictionary<string,string?> changes) => p = p with { Tables = p.Tables.Select(t => t.Schema.Name != sheet ? t : new StandardSourceTable(t.Schema,
            t.Rows.Select(r => new StandardSourceRow(r.Schema,r.RowNumber,r.Schema.Headers.Select((h,i) => changes.GetValueOrDefault(h,r.Values[i])))).ToArray())).ToArray() };
        Change("校區", new() { ["校區分類"]=campusCategory,["郵遞區號"]="001234" });
        Change("行政單位", new() { ["是否獨立聘任教師"]="是",["是否有獨立研究成效者"]="否",["單位類型"]="一級行政單位" });
        Change("學制", new() { ["畢業學分"]="128",["一般修業年限"]="4",["最高修業年限"]="4",["學制代碼"]="B" });
        foreach(var sheet in new[]{"行政主管","學院主管","系所主管"}) Change(sheet, new(){["是否代理"]="否"});
        foreach(var sheet in new[]{"行政主管","學院主管","系所主管","行政教師","院聘教師","系聘教師"}) Change(sheet, new(){["聘書職級"]="教授"});
        if (rejectSchool) Change("學校",new() { ["學校中文名稱"]=new string('文',81) });
        var references = new ImportReferenceSnapshot("000000000001",[new("000000000002","B","B")],[new("01","臺北市")]);
        var campuses = new CampusComparison(new(114,1,"second","000000000001",[]),p.Tables.Single(t=>t.Schema.Name=="校區").Rows.Select(r=>
            new IPWeb.Ulist.Domain.Campuses.CampusDeliveryResult(new(r.SourceRowId,r.Provider,r.Text("校庫學校唯一識別碼"),r["校區名稱"],r["地址"],r["公函發送地"]),"Matched","Y","ExactMatch")).ToArray(),[]);
        return new(p,references,campuses,new ImportCandidatePlanner(new ImportStorageContract()).Build(p,references,campuses,DateTimeOffset.UnixEpoch));
    }
    private async Task<long> ScalarAsync(string sql)
    {
        await using var c = await ContainerDatabaseTests.OpenAsync(); await using var q = new SqlCommand(sql,c);
        return Convert.ToInt64(await q.ExecuteScalarAsync(),CultureInfo.InvariantCulture);
    }
    private static ImportCommitRequest Request(PreparedImport p,string? replace=null) => ImportCommitIdentity.Create(p.Package,new(),[],replace);
    private static Func<ImportCommitReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> Report(PreparedImport p)
        => (receipt,map,ct)=>new CommittedImportReport().BuildAsync(p,receipt,map,ct);

    [Theory]
    [InlineData("校本部", 0)]
    [InlineData("分部", 1)]
    public async Task MainCampusQualityPersistsToSchoolErrorAndExcelWithoutBlockingImport(string category, int missing)
    {
        var p = Prepared(campusCategory: category);
        var school = p.Package.Tables.Single(t => t.Schema.Name == "學校").Rows.Single();
        var store = new SqlImportBatchStore(connectionString);
        var saved = await store.CommitAsync(p, Request(p), Report(p));
        Assert.Equal(1, await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        Assert.Equal(1, await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY_AREA WHERE COL_OF_LEETER='Y'"));
        Assert.Equal(missing, await ScalarAsync("""
            SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR E
            JOIN dbo.SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=E.UNIVERSITY_KEY
            WHERE E.COMMENT=N'無校本部' AND E.DATA_KEY=''
            AND E.TABLE_NAME='SYS_B_UNIVERSITY_AREA' AND E.ERROR_DATA_FORM='U_AREA' AND E.ERROR_DATA_KIND='ERROR_ADDRESS'
            """));
        using var zip = new ZipArchive(new MemoryStream(saved.ReportArchive), ZipArchiveMode.Read);
        using var bytes = new MemoryStream();
        using (var entry = zip.GetEntry("import-result.xlsx")!.Open()) await entry.CopyToAsync(bytes);
        bytes.Position = 0;
        using var workbook = SpreadsheetDocument.Open(bytes, false);
        var bookPart = workbook.WorkbookPart ?? throw new InvalidDataException("MissingWorkbook");
        var sheet = (bookPart.Workbook ?? throw new InvalidDataException("MissingWorkbookRoot")).Descendants<Sheet>().Single(s => s.Name == "Issues");
        var part = (WorksheetPart)bookPart.GetPartById(sheet.Id!);
        var rows = (part.Worksheet ?? throw new InvalidDataException("MissingWorksheet")).Descendants<Row>().Select(r => r.Elements<Cell>().Select(c => c.InnerText).ToArray())
            .Where(r => r.Length > 9 && r[9] == "無校本部").ToArray();
        Assert.Equal(missing, rows.Length);
        if (missing == 1)
        {
            var row = Assert.Single(rows);
            Assert.Equal(school.SourceRowId, row[0]);
            Assert.Equal("UL-R04", row[7]);
            Assert.Equal("校區分類", row[8]);
            Assert.Equal("Quality", row[10]);
        }
        var replay = await store.CommitAsync(p, Request(p), (_, _, _) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported);
        Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(missing, await ScalarAsync("SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR WHERE COMMENT=N'無校本部'"));
    }

    [Theory]
    [InlineData(CommitFault.BeforeRequest)]
    [InlineData(CommitFault.AfterResponse)]
    [InlineData(CommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RealCommitNetworkFault_RecoversDurableReceiptOrReportsUnknown_WithoutDuplicateWrites(CommitFault fault)
    {
        var p = Prepared(); var request = Request(p);
        await using var proxy = await CommitFaultProxy.StartAsync(connectionString, fault);
        var interrupted = new SqlImportBatchStore(proxy.ConnectionString);
        if (fault == CommitFault.BeforeRequest)
            await Assert.ThrowsAsync<SqlException>(() => interrupted.CommitAsync(p, request, Report(p)));
        else if (fault == CommitFault.AfterResponseAndReconnectUnavailable)
            await Assert.ThrowsAsync<ImportCommitUnknownException>(() => interrupted.CommitAsync(p, request, Report(p)));
        else
        {
            var recovered = await interrupted.CommitAsync(p, request, Report(p));
            Assert.True(recovered.AlreadyImported);
        }
        proxy.AssertInjected();
        var committed = fault != CommitFault.BeforeRequest;
        Assert.Equal(committed ? 1 : 0, await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(1000 + (committed ? p.Plan.Candidates.Count : 0), await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(committed ? p.Plan.Candidates.Count : 0, await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP"));
        Assert.Equal(committed ? p.Package.Origins.Count : 0, await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SOURCE_RESULT"));
        var direct = new SqlImportBatchStore(connectionString);
        var saved = await direct.CommitAsync(p, request, Report(p));
        Assert.Equal(committed, saved.AlreadyImported);
        var replay = await direct.CommitAsync(p, request, (_,_,_) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported); Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(1000 + p.Plan.Candidates.Count, await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(1, await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(p.Plan.Candidates.Count, await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP"));
        foreach (var group in p.Plan.Candidates.GroupBy(c => c.Table))
            Assert.Equal(group.Count(), await ScalarAsync("SELECT COUNT(*) FROM dbo.[" + group.Key + "]"));
    }

    [Fact]
    public async Task CommitWritesEveryProjectedValueAndReference_WithIndependentTeachersAndConservedSources()
    {
        var p = Prepared(); var store = new SqlImportBatchStore(connectionString);
        var saved = await store.CommitAsync(p,Request(p),Report(p)); Assert.False(saved.AlreadyImported);
        Assert.Equal(1000+p.Plan.Candidates.Count,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(p.Package.Origins.Count,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SOURCE_RESULT"));
        Assert.Equal(p.Plan.Issues.Count,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE"));
        Assert.Equal(p.Plan.Candidates.Count,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP"));
        Assert.Equal(2, await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Teacher'"));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        var map = new Dictionary<string,string>();
        await using(var q = new SqlCommand("SELECT TOKEN,TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP",c))
        await using(var r = await q.ExecuteReaderAsync()) while(await r.ReadAsync()) map.Add(r.GetString(0),r.GetString(1));
        foreach(var candidate in p.Plan.Candidates)
        {
            await using var q = new SqlCommand($"SELECT * FROM dbo.[{candidate.Table}] WHERE [{candidate.KeyColumn}]=@key",c);
            q.Parameters.Add("@key",SqlDbType.NVarChar,12).Value=map[candidate.Key.Token];
            await using var r = await q.ExecuteReaderAsync(); Assert.True(await r.ReadAsync());
            foreach(var (name,value) in candidate.Values)
            {
                object expected = value switch { CandidateKey k=>map[k.Token], decimal d=>decimal.Round(d,0,MidpointRounding.AwayFromZero),null=>DBNull.Value,_=>value };
                Assert.Equal(expected,r[name]);
            }
            Assert.False(await r.ReadAsync());
        }
        var replay = await store.FindAsync(Request(p)); Assert.True(replay!.AlreadyImported); Assert.Equal(saved.ReportArchive,replay.ReportArchive);
    }
    [Fact]
    public async Task RejectedParentsPersistAllFourWrongTablesWithoutNormalOrphans()
    {
        var p=Prepared(rejectSchool:true); var store=new SqlImportBatchStore(connectionString);
        await store.CommitAsync(p,Request(p),Report(p));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER"));
        foreach(var table in new[]{"SYS_B_COLLEGE_WRONG","SYS_B_DEPARTMENT_WRONG","SYS_B_DEP_DET_WRONG","SYS_B_TEACHER_WRONG"})
            Assert.Equal(p.Plan.Candidates.Count(c=>c.Table==table),await ScalarAsync("SELECT COUNT(*) FROM dbo.["+table+"]"));
        Assert.All(p.Plan.Candidates,c=>Assert.EndsWith("_WRONG",c.Table));
        Assert.Equal(p.Package.Origins.Count,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SOURCE_RESULT"));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BusinessOrReportFailureRollsBackAllRowsLedgerAndSequence(bool failReport)
    {
        var p=Prepared();
        var reportReached=false;
        var store=failReport ? new SqlImportBatchStore(connectionString)
            : new SqlImportBatchStore(connectionString, (table,_)=>table=="SYS_B_TEACHER"?Task.FromException(new IOException("InjectedWriteFailure")):Task.CompletedTask);
        var failure=await Assert.ThrowsAsync<IOException>(()=>store.CommitAsync(p,Request(p),failReport
            ? (_,_,_)=> { reportReached=true; throw new IOException("InjectedReportFailure"); } : Report(p)));
        Assert.Equal(failReport,reportReached);
        Assert.Equal(failReport ? "InjectedReportFailure" : "InjectedWriteFailure",failure.Message);
        Assert.Equal(1000,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SOURCE_RESULT"));
        Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE"));
        foreach(var table in p.Plan.Candidates.Select(c=>c.Table).Distinct())
            Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.["+table+"]"));
    }
    [Fact]
    [Trait("CaseId", "D04")]
    public async Task AllocatedCampusKeyCollisionRollsBackWholeBatchAndPreservesExistingCampus()
    {
        var p=Prepared();
        var campus=Assert.Single(p.Plan.Candidates,c=>c.Table=="SYS_B_UNIVERSITY_AREA");
        var index=p.Plan.Candidates.ToList().IndexOf(campus);
        // 依已固定的legacy計數規則，1000之後第index+1個鍵為12碼大寫hex。
        var collisionKey=(1001+index).ToString("X12",CultureInfo.InvariantCulture);
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("""
            INSERT dbo.SYS_B_UNIVERSITY_AREA
            (UNIVERSITY_AREA_KEY,UNIVERSITY_AREA_SERIAL_KEY,UNIVERSITY_KEY,AREA_NAME,UNIVERSITY_TYPE,ADDRESS_NUMBER,COUNTY_ID,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES(@key,1,'existing',N'保留原校區','1','001234','01','Y','2026/11/03 00:00:00','fixture',1)
            """,c))
        {
            q.Parameters.Add("@key",SqlDbType.NVarChar,12).Value=collisionKey;
            await q.ExecuteNonQueryAsync();
        }
        var completedTables=new List<string>();
        var store=new SqlImportBatchStore(connectionString,(table,_)=>{completedTables.Add(table);return Task.CompletedTask;});

        var error=await Assert.ThrowsAsync<SqlException>(()=>store.CommitAsync(p,Request(p),Report(p)));

        Assert.Contains(error.Number,new[]{2601,2627});
        Assert.Contains("SYS_B_UNIVERSITY",completedTables);
        Assert.DoesNotContain("SYS_B_UNIVERSITY_AREA",completedTables);
        Assert.Equal(1000,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        foreach(var table in p.Plan.Candidates.Select(c=>c.Table).Distinct())
            Assert.Equal(table=="SYS_B_UNIVERSITY_AREA"?1:0,await ScalarAsync("SELECT COUNT(*) FROM dbo.["+table+"]"));
        foreach(var table in new[]{"ULIST_IMPORT_BATCH","ULIST_IMPORT_SELECTION","ULIST_IMPORT_SOURCE_RESULT","ULIST_IMPORT_ISSUE","ULIST_IMPORT_ROW_MAP"})
            Assert.Equal(0,await ScalarAsync("SELECT COUNT(*) FROM dbo.["+table+"]"));
        await using var verify=await ContainerDatabaseTests.OpenAsync();
        await using var query=new SqlCommand("SELECT UNIVERSITY_AREA_KEY,AREA_NAME,ACTIVE FROM dbo.SYS_B_UNIVERSITY_AREA",verify);
        await using var reader=await query.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(collisionKey,reader.GetString(0));Assert.Equal("保留原校區",reader.GetString(1));Assert.Equal("Y",reader.GetString(2));
        Assert.False(await reader.ReadAsync());
        // SQL IDENTITY可能已消耗號碼；不把它列為應回復的狀態。
    }
    [Fact]
    public async Task ReplayIsIdempotent_ChangedContentConflicts_ReplacementPreservesPreviousAndPublishedRows()
    {
        var a=Prepared(); var store=new SqlImportBatchStore(connectionString);
        await store.CommitAsync(a,Request(a),Report(a));
        var replay=await store.CommitAsync(a,Request(a),(_,_,_)=>throw new Exception("MustNotRebuild")); Assert.True(replay.AlreadyImported);
        var conflict=Request(a) with {RequestFingerprint=new string('a',64)};
        await Assert.ThrowsAsync<ImportConflictException>(()=>store.FindAsync(conflict));
        var b=Prepared("batch-b");
        await Assert.ThrowsAsync<ImportConflictException>(()=>store.CommitAsync(b,Request(b),Report(b)));
        Assert.Equal(1000+a.Plan.Candidates.Count,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("UPDATE dbo.SYS_B_TEACHER SET ACTIVE='Y'",c)) await q.ExecuteNonQueryAsync();
        await store.CommitAsync(b,Request(b,"batch-a"),Report(b));
        Assert.Equal(2,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.Equal(1,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION WHERE BATCH_ID='batch-b'"));
        Assert.Equal(a.Plan.Candidates.Count(c=>c.Table=="SYS_B_TEACHER"),await ScalarAsync("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER WHERE ACTIVE='Y'"));
        Assert.Equal(2*a.Plan.Candidates.Count,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP"));
        foreach(var section in new[]{"first","second"})
        {
            var p=Prepared("batch-"+section,section); await store.CommitAsync(p,Request(p),Report(p));
        }
        Assert.Equal(3,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION"));
    }
    [Fact]
    public async Task ConcurrentSameBatchOnlyAllocatesAndWritesOnce()
    {
        var p=Prepared(); var store=new SqlImportBatchStore(connectionString);
        var results=await Task.WhenAll(Enumerable.Range(0,3).Select(_=>store.CommitAsync(p,Request(p),Report(p))));
        Assert.Single(results,r=>!r.AlreadyImported);
        Assert.Equal(1000+p.Plan.Candidates.Count,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(1,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
    }
    [Fact]
    public async Task DamagedReportDoesNotTurnDurableCommitIntoFalseRollback()
    {
        var p=Prepared(); var request=Request(p); var store=new SqlImportBatchStore(connectionString);
        await store.CommitAsync(p,request,Report(p));
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("UPDATE dbo.ULIST_IMPORT_BATCH SET REPORT_ARCHIVE=0x00",c)) await q.ExecuteNonQueryAsync();
        var folder=Path.Combine(Path.GetTempPath(),"ulist-corrupt-report-"+Guid.NewGuid().ToString("N"));
        var result=await new CommitImportService(store,new CommittedImportReport()).ExecuteAsync(request,_=>throw new Exception("MustNotPrepare"),folder);
        Assert.False(result.ReportPublished); Assert.True(result.Stored.AlreadyImported); Assert.False(Directory.Exists(folder));
        Assert.Equal(1000+p.Plan.Candidates.Count,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
    }
    [Fact]
    public async Task PublicationFailureAfterCommitRecoversOriginalArchiveWithoutNewRows()
    {
        var p=Prepared();var request=Request(p); var store=new SqlImportBatchStore(connectionString);
        var service=new CommitImportService(store,new CommittedImportReport());
        var root=Path.Combine(Path.GetTempPath(),"ulist-container-report-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
        try
        {
            var destination=Path.Combine(root,"report"); await File.WriteAllTextAsync(destination,"occupied");
            var result=await service.ExecuteAsync(request,_=>Task.FromResult(p),destination);
            Assert.False(result.ReportPublished); Assert.Equal(1,await ScalarAsync("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
            File.Delete(destination);
            var recovery=await service.ExecuteAsync(request,_=>throw new Exception("MustNotPrepare"),destination);
            Assert.True(recovery.ReportPublished);Assert.True(recovery.Stored.AlreadyImported);
            Assert.Equal(result.Stored.ArchiveSha256,recovery.Stored.ArchiveSha256);
            Assert.Equal(1000+p.Plan.Candidates.Count,await ScalarAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
            using var report=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(destination,"import-result.json")));
            Assert.True(report.RootElement.GetProperty("Committed").GetBoolean());
        }
        finally {Directory.Delete(root,true);}
    }
}
