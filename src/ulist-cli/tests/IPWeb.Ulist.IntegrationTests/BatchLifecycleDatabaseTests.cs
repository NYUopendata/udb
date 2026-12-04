using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class BatchLifecycleDatabaseTests : IAsyncLifetime
{
    private readonly MaterialDatabaseTests fixture=new();
    private string connection="";
    private static MaterialRequest MaterialRequest=>new(new(114,1,"third","batch-a"),"TVEDB");
    private BatchLifecycleRequest Request(string action,bool commit=true)=>new("batch-a",action,commit,Guid.NewGuid());
    public async Task InitializeAsync()
    {
        await fixture.InitializeAsync();
        connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
    }
    public Task DisposeAsync()=>fixture.DisposeAsync();
    private static async Task Execute(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}
    private static async Task<long> Number(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);return Convert.ToInt64(await q.ExecuteScalarAsync(),CultureInfo.InvariantCulture);}
    private static async Task Unchanged(IReadOnlyDictionary<string,string> before)
        =>Assert.Equal(before.OrderBy(x=>x.Key), (await ImportCliProcessDatabaseTests.Snapshot()).OrderBy(x=>x.Key));
    private async Task<MaterialPlan> Materialize(string? replace=null)
    {
        var p=new TeacherMaterialPlanner(new ImportStorageContract()).Build(await new SqlMaterialQueryService(connection).ReadAsync(MaterialRequest),SqlMaterialQueryService.RulesHash,DateTimeOffset.UnixEpoch);
        await new SqlMaterialStore(connection).CommitAsync(p,replace,(r,m,ct)=>new MaterialReport().BuildAsync(p,r,m,ct));return p;
    }
    private static async Task AddQc()
    {
        // Owned operation plus a manually reviewed QC row. Removal owns it; approval must leave it unchanged.
        await Execute("""
            INSERT dbo.ULIST_EXPERTISE_OPERATION VALUES(REPLICATE('e',64),N'{"Current":{"BatchId":"batch-a"}}',REPLICATE('a',64),REPLICATE('b',64),REPLICATE('c',64),'{}',0x00,REPLICATE('d',64),SYSUTCDATETIME());
            INSERT dbo.QC_TEACHER_EXPERTISE(QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
              SELECT TOP(1) 'qc-owned',1,'000000000001',U.UNIVERSITY_KEY,N'部門',T.TEACHER_KEY,N'前期','Y','N','2026/11/03 00:00:00','human',1
              FROM dbo.SYS_B_TEACHER T CROSS JOIN dbo.SYS_B_UNIVERSITY U;
            INSERT dbo.ULIST_EXPERTISE_ROW_MAP VALUES(REPLICATE('e',64),REPLICATE('f',64),'source','current',NULL,'qc-owned');
            """);
    }
    [Theory]
    [InlineData("remove")]
    [InlineData("approve")]
    public async Task WholeOptionalModulesMayBeAbsentWithoutSkippingOwnershipChecks(string action)
    {
        var names=new[]{"ULIST_MATERIAL_SELECTION","ULIST_MATERIAL_ROW_MAP","ULIST_MATERIAL_OPERATION",
            "ULIST_EXPERTISE_ROW_MAP","ULIST_EXPERTISE_OPERATION"};
        var renamed=new List<string>();
        try
        {
            foreach(var name in names){await Execute($"EXEC sp_rename 'dbo.{name}', 'Hidden_{name}'");renamed.Add(name);}
            var store=new SqlBatchLifecycleStore(connection);
            var preview=await store.ExecuteAsync(Request(action,false));Assert.False(preview.Committed);
            Assert.Contains(preview.Tables,x=>x.Table=="SYS_B_TEACHER");
            if(action=="remove")
            {
                await Execute("""
                    INSERT dbo.QCT_EXPERTISE_ERROR(EXPERTISE_ERROR_KEY,EXPERTISE_ERROR_SERIAL_KEY,TEACHER_KEY,ERROR_ID,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                    SELECT TOP(1) 'manual',1,TEACHER_KEY,'error','Y','2026/11/03 00:00:00','human',1 FROM dbo.SYS_B_TEACHER;
                    """);
                Assert.Equal(51052,(await Assert.ThrowsAsync<SqlException>(()=>store.ExecuteAsync(Request(action)))).Number);
                Assert.True(await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER")>0);
                await Execute("DELETE dbo.QCT_EXPERTISE_ERROR WHERE EXPERTISE_ERROR_KEY='manual'");
            }
            Assert.True((await store.ExecuteAsync(Request(action))).Committed);
            if(action=="remove")Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER"));
        }
        finally{foreach(var name in renamed.AsEnumerable().Reverse())await Execute($"EXEC sp_rename 'dbo.Hidden_{name}', '{name}'");}
    }
    [Fact]
    public async Task PartialOptionalModuleBlocksRemoval()
    {
        await Execute("EXEC sp_rename 'dbo.ULIST_MATERIAL_ROW_MAP', 'Hidden_ULIST_MATERIAL_ROW_MAP'");
        try
        {
            var before=await ImportCliProcessDatabaseTests.Snapshot();
            Assert.Equal("IncompleteOptionalBatchLedger",(await Assert.ThrowsAsync<ImportConflictException>(()=>
                new SqlBatchLifecycleStore(connection).ExecuteAsync(Request("remove")))).Message);
            await Unchanged(before);
        }
        finally{await Execute("EXEC sp_rename 'dbo.Hidden_ULIST_MATERIAL_ROW_MAP', 'ULIST_MATERIAL_ROW_MAP'");}
    }
    [Fact]
    public async Task ApproveOnlyNormalAndSelectedMaterial_NeverChangesErrorsQcChecksOldMaterialOrOtherBatch()
    {
        var old=await Materialize();
        await Execute("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'新的專長'");
        var latest=await Materialize(old.OperationId);await AddQc();
        var other=ImportCommitDatabaseTests.Prepared("batch-b","first");
        await new SqlImportBatchStore(connection).CommitAsync(other,ImportCommitIdentity.Create(other.Package,new(),[],null),(r,m,ct)=>new CommittedImportReport().BuildAsync(other,r,m,ct));
        var before=await ImportCliProcessDatabaseTests.Snapshot();var store=new SqlBatchLifecycleStore(connection);
        var preview=await store.ExecuteAsync(Request("approve",false));Assert.False(preview.Committed);
        Assert.Contains(preview.Tables,x=>x.Table=="SYS_RPT_TEACHER_QUERY" && x.AffectedRows==latest.Candidates.Count);
        await Unchanged(before);
        var request=Request("approve");var result=await store.ExecuteAsync(request);Assert.True(result.Committed);
        Assert.Equal(latest.Candidates.Count,await Number("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE ACTIVE='Y' AND CHECK_STATUS='N'"));
        Assert.Equal(old.Candidates.Count,await Number("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE ACTIVE='N'"));
        Assert.Equal(before["SBR_IMPORT_ERROR"], (await ImportCliProcessDatabaseTests.Snapshot())["SBR_IMPORT_ERROR"]);
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE ACTIVE='N' AND CHECK_STATUS='Y' AND TRX_USER_KEY='human'"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER T JOIN dbo.ULIST_IMPORT_ROW_MAP M ON M.TARGET_TABLE='SYS_B_TEACHER' AND M.TARGET_KEY=T.TEACHER_KEY WHERE M.BATCH_ID='batch-b' AND T.ACTIVE<>'N'"));
        before=await ImportCliProcessDatabaseTests.Snapshot();Assert.True((await store.ExecuteAsync(request)).Replayed);await Unchanged(before);
        Assert.All((await store.ExecuteAsync(Request("approve"))).Tables,t=>Assert.Equal(0,t.AffectedRows));
    }
    [Fact]
    public async Task RemoveOwnedRowsAndDerivedData_PreservesAuditAndOtherSelection_RejectsReimportAndApprove()
    {
        var material=await Materialize();await AddQc();
        var other=ImportCommitDatabaseTests.Prepared("batch-b");
        await new SqlImportBatchStore(connection).CommitAsync(other,ImportCommitIdentity.Create(other.Package,new(),[],"batch-a"),(r,m,ct)=>new CommittedImportReport().BuildAsync(other,r,m,ct));
        var store=new SqlBatchLifecycleStore(connection);var before=await ImportCliProcessDatabaseTests.Snapshot();
        var preview=await store.ExecuteAsync(Request("remove",false));Assert.Contains(preview.Tables,t=>t.Table=="QC_TEACHER_EXPERTISE");await Unchanged(before);
        var request=Request("remove");var removed=await store.ExecuteAsync(request);
        Assert.True(removed.Committed);Assert.Equal("Removed",removed.Status);
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_SELECTION"));
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION WHERE BATCH_ID='batch-b'"));
        Assert.Equal(2,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH"));
        Assert.True(await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='batch-a'")>0);
        foreach(var group in other.Plan.Candidates.GroupBy(x=>x.Table))Assert.Equal(group.Count(),await Number("SELECT COUNT(*) FROM dbo.["+group.Key+"]"));
        before=await ImportCliProcessDatabaseTests.Snapshot();Assert.True((await store.ExecuteAsync(request)).Replayed);
        Assert.Equal("AlreadyRemoved",(await store.ExecuteAsync(Request("remove"))).Status);await Unchanged(before);
        Assert.Equal("ImportBatchRemoved",(await Assert.ThrowsAsync<ImportConflictException>(()=>store.ExecuteAsync(Request("approve")))).Message);
        var original=ImportCommitDatabaseTests.Prepared();
        await Assert.ThrowsAsync<ImportConflictException>(()=>new SqlImportBatchStore(connection).CommitAsync(original,ImportCommitIdentity.Create(original.Package,new(),[],null),(_,_,_)=>throw new Exception("DoNotRebuild")));
        await Assert.ThrowsAsync<ImportConflictException>(()=>new SqlMaterialStore(connection).FindAsync(material.OperationId,MaterialRequest));
        await Assert.ThrowsAsync<ImportConflictException>(()=>new SqlExpertiseStore(connection).FindAsync(new string('e',64),new(new(MaterialRequest.Scope.Year,MaterialRequest.Scope.Section,MaterialRequest.Scope.BatchId),"TVEDB",113,"second")));
        await Unchanged(before);
    }
    [Theory]
    [InlineData("remove")]
    [InlineData("approve")]
    public async Task MidTransactionFailureRollsBackBusinessSelectionsAndAudit(string action)
    {
        await Materialize();var before=await ImportCliProcessDatabaseTests.Snapshot();
        var store=new SqlBatchLifecycleStore(connection,(table,_)=>table=="SYS_B_TEACHER"?Task.FromException(new IOException("Injected")):Task.CompletedTask);
        await Assert.ThrowsAsync<IOException>(()=>store.ExecuteAsync(Request(action)));await Unchanged(before);
    }
    [Fact]
    public async Task ManualDependentRowBlocksRemovalWithoutChangingAnything()
    {
        await Materialize();
        await Execute("""
            INSERT dbo.QCT_EXPERTISE_ERROR(EXPERTISE_ERROR_KEY,EXPERTISE_ERROR_SERIAL_KEY,TEACHER_KEY,ERROR_ID,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
             SELECT TOP(1) 'manual',1,TEACHER_KEY,'error','Y','2026/11/03 00:00:00','human',1 FROM dbo.SYS_B_TEACHER;
            """);
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        var failure=await Assert.ThrowsAsync<SqlException>(()=>new SqlBatchLifecycleStore(connection).ExecuteAsync(Request("remove")));
        Assert.Equal(51052,failure.Number);await Unchanged(before);
    }
    [Theory]
    [InlineData("unknown-table")]
    [InlineData("wrong-column")]
    [InlineData("missing-target")]
    public async Task DamagedMappingFailsClosed(string damage)
    {
        await Execute(damage switch{
            "unknown-table"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET TARGET_TABLE='SYS_SEQ' WHERE TARGET_TABLE='SYS_B_TEACHER'",
            "wrong-column"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET KEY_COLUMN='UNIVERSITY_KEY' WHERE TARGET_TABLE='SYS_B_TEACHER'",
            _=>"DELETE dbo.SYS_B_UNIVERSITY_AREA"});
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        var store=new SqlBatchLifecycleStore(connection);
        if(damage=="missing-target")Assert.Equal(51051,(await Assert.ThrowsAsync<SqlException>(()=>store.ExecuteAsync(Request("remove")))).Number);
        else Assert.Equal("InvalidBatchRowMap",(await Assert.ThrowsAsync<ImportConflictException>(()=>store.ExecuteAsync(Request("remove")))).Message);
        await Unchanged(before);
    }
    [Theory]
    [InlineData("remove",CommitFault.BeforeRequest)]
    [InlineData("remove",CommitFault.AfterResponse)]
    [InlineData("remove",CommitFault.AfterResponseAndReconnectUnavailable)]
    [InlineData("approve",CommitFault.BeforeRequest)]
    [InlineData("approve",CommitFault.AfterResponse)]
    [InlineData("approve",CommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task CommitNetworkFailureCanBeRetriedWithOperationId(string action,CommitFault fault)
    {
        var request=Request(action);await using var proxy=await CommitFaultProxy.StartAsync(connection,fault);
        var interrupted=new SqlBatchLifecycleStore(proxy.ConnectionString);
        if(fault==CommitFault.BeforeRequest)await Assert.ThrowsAsync<SqlException>(()=>interrupted.ExecuteAsync(request));
        else if(fault==CommitFault.AfterResponseAndReconnectUnavailable)await Assert.ThrowsAsync<ImportCommitUnknownException>(()=>interrupted.ExecuteAsync(request));
        else Assert.True((await interrupted.ExecuteAsync(request)).Replayed);
        proxy.AssertInjected();
        var retried=await new SqlBatchLifecycleStore(connection).ExecuteAsync(request);
        Assert.Equal(fault!=CommitFault.BeforeRequest,retried.Replayed);
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.ULIST_BATCH_OPERATION"));
    }
    [Fact]
    public async Task ConcurrentRemovalAndApprovalLeaveNoPublishedSurvivors()
    {
        var store=new SqlBatchLifecycleStore(connection);
        async Task Run(string action)
        {try{await store.ExecuteAsync(Request(action));}catch(ImportConflictException e){Assert.Equal("ImportBatchRemoved",e.Message);}}
        await Task.WhenAll(Run("remove"),Run("approve"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION"));
        Assert.Equal(1,await Number("SELECT COUNT(*) FROM dbo.ULIST_BATCH_OPERATION WHERE ACTION='remove'"));
    }
    [Fact]
    public async Task PublishedCliSupportsBatchOnlyPreviewCommitReplayAndMissingBatch()
    {
        async Task<(int Exit,JsonElement Output)> Run(string action,string mode,string batch,Guid id)
        {
            var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
            foreach(var arg in new[]{Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL")!,action,"--batch",batch,"--mode",mode,"--connection-env","ULIST_LIFECYCLE_TEST","--operation",id.ToString("D")})start.ArgumentList.Add(arg);
            start.Environment["ULIST_LIFECYCLE_TEST"]=connection;
            using var process=Process.Start(start)!;var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
            using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(60));
            try{await process.WaitForExitAsync(timeout.Token);}catch{process.Kill(true);throw;}
            var text=await stdout;Assert.Equal("",await stderr);Assert.DoesNotContain(new SqlConnectionStringBuilder(connection).Password,text);
            return(process.ExitCode,JsonSerializer.Deserialize<JsonElement>(text));
        }
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        var preview=await Run("remove","preview","batch-a",Guid.NewGuid());Assert.Equal(0,preview.Exit);Assert.False(preview.Output.GetProperty("Committed").GetBoolean());await Unchanged(before);
        var approval=await Run("approve","commit","batch-a",Guid.NewGuid());Assert.Equal(0,approval.Exit);Assert.Equal("Approved",approval.Output.GetProperty("Status").GetString());
        var id=Guid.NewGuid();Assert.Equal(0,(await Run("remove","commit","batch-a",id)).Exit);
        var replay=await Run("remove","commit","batch-a",id);Assert.True(replay.Output.GetProperty("Replayed").GetBoolean());
        Assert.Equal(6,(await Run("approve","commit","batch-a",Guid.NewGuid())).Exit);
        Assert.Equal(6,(await Run("remove","commit","BATCH-A",Guid.NewGuid())).Exit);
        Assert.Equal(6,(await Run("remove","commit","missing",Guid.NewGuid())).Exit);
        Assert.Equal(6,(await Run("approve","commit","batch-a",id)).Exit);
    }
}
