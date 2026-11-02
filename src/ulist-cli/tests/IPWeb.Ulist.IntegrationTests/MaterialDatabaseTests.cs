using System.Data;
using System.Globalization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class MaterialDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database=new();
    private string connection="";
    private static MaterialRequest Request=>new(new(114,1,"third","batch-a"),"TVEDB");
    public async Task InitializeAsync()
    {
        await database.InitializeAsync();connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var p=ImportCommitDatabaseTests.Prepared();
        await new SqlImportBatchStore(connection).CommitAsync(p,ImportCommitIdentity.Create(p.Package,new(),[],null),
            (r,m,ct)=>new CommittedImportReport().BuildAsync(p,r,m,ct));
        await ExecuteAsync("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000001',1,114,1,'Y','2026/11/03 00:00:00','test',1);
            UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_TYPE='Tech',UNIVERSITY_KIND='Public',WEB_ADDRESS='https://school.test';
            UPDATE dbo.SYS_B_TEACHER SET RANK=N'教授',TRANSFER=N'否',ORGAN=N'行政單位';
            UPDATE dbo.SYS_B_COLLEGE SET COLLEGE_NAME=N'學院甲';
            UPDATE dbo.SYS_B_DEP_TEA SET REGULAR='Full'; UPDATE dbo.SYS_B_COL_TEA SET REGULAR='Part'; UPDATE dbo.SYS_B_UNI_TEA SET REGULAR='Full';
            UPDATE dbo.SYS_B_DEPARTMENT SET DEPARTMENT_NAME=N'學系甲',ISCED_ID='011301',WEB_ADDRESS='https://department.test';
            INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('kind',1,'BUILD_TYPE','Public',N'公立',1,'Y','2026/11/03 00:00:00','test',1),
                  ('type',1,'UNIVERSITY_TYPE','Tech',N'技專',1,'Y','2026/11/03 00:00:00','test',1),
                  ('rank',1,'RANK','1',N'教授',1,'Y','2026/11/03 00:00:00','test',1);
            INSERT dbo.SYS_SYSTEM_DET(SYSTEM_DET_KEY,SYSTEM_DET_SERIAL_KEY,UNIVERSITY_TYPE,SCHOOL_SYSTEM,SYSTEM_NAME,SYSTEM_TYPE,DATA_ID,SORTING,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000002',1,'Tech','B',N'學士','B','B',1,'Y','2026/11/03 00:00:00','test',1);
            """);
    }
    public Task DisposeAsync()=>database.DisposeAsync();
    private async Task ExecuteAsync(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}
    private async Task<long> NumberAsync(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);return Convert.ToInt64(await q.ExecuteScalarAsync(),CultureInfo.InvariantCulture);}
    private async Task<MaterialPlan> Plan()=>new TeacherMaterialPlanner(new ImportStorageContract()).Build(await new SqlMaterialQueryService(connection).ReadAsync(Request),SqlMaterialQueryService.RulesHash,DateTimeOffset.UnixEpoch);
    private static Func<MaterialReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> Report(MaterialPlan p)=>(r,m,ct)=>new MaterialReport().BuildAsync(p,r,m,ct);
    [Theory]
    [InlineData(CommitFault.BeforeRequest)]
    [InlineData(CommitFault.AfterResponse)]
    [InlineData(CommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RealCommitNetworkFault_RecoversDurableReceiptOrReportsUnknown_WithoutDuplicateWrites(CommitFault fault)
    {
        var p = await Plan();
        var before = await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        await using var proxy = await CommitFaultProxy.StartAsync(connection, fault);
        var interrupted = new SqlMaterialStore(proxy.ConnectionString);
        if (fault == CommitFault.BeforeRequest)
            await Assert.ThrowsAsync<SqlException>(() => interrupted.CommitAsync(p, null, Report(p)));
        else if (fault == CommitFault.AfterResponseAndReconnectUnavailable)
            await Assert.ThrowsAsync<ImportCommitUnknownException>(() => interrupted.CommitAsync(p, null, Report(p)));
        else
        {
            var recovered = await interrupted.CommitAsync(p, null, Report(p));
            Assert.True(recovered.AlreadyCommitted);
        }
        proxy.AssertInjected();
        var committed = fault != CommitFault.BeforeRequest;
        Assert.Equal(committed ? 1 : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION"));
        Assert.Equal(before + (committed ? p.Candidates.Count : 0), await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(committed ? p.Candidates.Count : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_ROW_MAP"));
        Assert.Equal(committed ? p.Candidates.Count : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        var direct = new SqlMaterialStore(connection);
        var saved = await direct.CommitAsync(p, null, Report(p));
        Assert.Equal(committed, saved.AlreadyCommitted);
        var replay = await direct.CommitAsync(p, null, (_,_,_) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyCommitted); Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(before + p.Candidates.Count, await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(1, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION"));
        Assert.Equal(p.Candidates.Count, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_ROW_MAP"));
        Assert.Equal(p.Candidates.Count, await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
    }

    [Fact]
    public async Task ThreePathsMap28Fields_MultipleProgramsDoNotMultiplyTeachers_AdditionalAppointmentRemains()
    {
        var before=await Plan();Assert.Equal(4,before.Candidates.Count);Assert.Equal(7,before.Results.Count);
        Assert.All(before.Candidates,c=>{Assert.Equal("公立",c.Values["UNIVERSITY_KIND"]);Assert.Equal("技專",c.Values["UNIVERSITY_TYPE"]);Assert.Equal("1",c.Values["RANKNO"]);Assert.Equal("THIRD",c.Values["IMPORT_TYPE"]);});
        var department=before.Candidates.Where(c=>Equals(c.Values["DEPARTMENT_NAME"],"學系甲")).ToArray();
        Assert.Equal(2,department.Length);Assert.All(department,c=>{Assert.Equal("0113",c.Values["DEPARTMENT_ID"]);Assert.Equal("011301",c.Values["isced_id"]);Assert.Equal("專任",c.Values["REGULAR"]);Assert.Equal("Full",c.Values["POSITION"]);});
        var college=Assert.Single(before.Candidates,c=>Equals(c.Values["DEPARTMENT_NAME"],"學院甲"));
        Assert.Equal("兼任",college.Values["REGULAR"]);Assert.Equal("Part",college.Values["POSITION"]);Assert.Equal("",college.Values["isced_id"]);
        var university=Assert.Single(before.Candidates,c=>Equals(c.Values["DEPARTMENT_NAME"],"行政單位"));Assert.Equal("https://school.test",university.Values["WEB_ADDRESS"]);

        await ExecuteAsync("""
            INSERT dbo.SYS_B_DEP_DET(DEP_DET_KEY,DEP_DET_SERIAL_KEY,CUSTOMIEZ_SYSTEM_ID,DEPARTMENT_KEY,DEP_DET_ID,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'extra-prog',1,'B2',DEPARTMENT_KEY,DEP_DET_ID,'N',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM dbo.SYS_B_DEP_DET;
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            VALUES('batch-a','extra-program','TVEDB','SYS_B_DEP_DET','DEP_DET_KEY','extra-prog','extra-program');
            """);
        var after=await Plan();Assert.Equal(4,after.Candidates.Count);
        await ExecuteAsync("""
            INSERT dbo.SYS_B_DEP_TEA(DEP_TEA_KEY,DEP_TEA_SERIAL_KEY,DEPARTMENT_KEY,TEACHER_KEY,REGULAR,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT TOP(1) 'x-appoint',1,d.DEPARTMENT_KEY,d.TEACHER_KEY,'Part','N',d.TRX_DATE,d.TRX_USER_KEY,d.TRX_USER_SERIAL_KEY
            FROM dbo.SYS_B_DEP_TEA d JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=d.TEACHER_KEY WHERE t.TEACHER_TYPE='Teacher';
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            VALUES('batch-a','extra-appointment','TVEDB','SYS_B_DEP_TEA','DEP_TEA_KEY','x-appoint','extra-appointment');
            """);
        after=await Plan();Assert.Equal(5,after.Candidates.Count);
        var store=new SqlMaterialStore(connection);await store.CommitAsync(after,null,Report(after));
        Assert.Equal(5,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        await using var c=await ContainerDatabaseTests.OpenAsync();
        foreach(var candidate in after.Candidates)
        {
            await using var q=new SqlCommand("SELECT q.* FROM dbo.SYS_RPT_TEACHER_QUERY q JOIN dbo.ULIST_MATERIAL_ROW_MAP m ON m.TEACHER_QUERY_KEY=q.TEACHER_QUERY_KEY WHERE m.PROJECTION_ID=@id",c);
            q.Parameters.Add("@id",SqlDbType.NVarChar,256).Value=candidate.Key.Token;
            await using var r=await q.ExecuteReaderAsync();Assert.True(await r.ReadAsync());
            foreach(var (column,value) in candidate.Values.Where(v=>v.Value is not CandidateKey))Assert.Equal(value,r[column]);
            Assert.False(await r.ReadAsync());
        }
        Assert.Equal(3,after.Candidates.Count(x=>Equals(x.Values["DEPARTMENT_ID"],"0113")));
        Assert.Equal(3,after.Candidates.Count(x=>Equals(x.Values["WEB_ADDRESS"],"https://department.test")));
    }
    [Fact]
    public async Task RankActiveFilterDiffersByPath_AndMissingProgramOrDictionaryNeverSilentlyDropsSources()
    {
        await ExecuteAsync("UPDATE dbo.SSYS_COMBOBOX_LIST SET ACTIVE='N' WHERE DATA_TYPE='RANK'");
        var p=await Plan();Assert.Equal(2,p.Candidates.Count);Assert.Equal(2,p.Results.Count(r=>r.Reason=="LegacyActiveRankMissing"));
        await ExecuteAsync("DELETE dbo.SYS_SYSTEM_DET");p=await Plan();Assert.Empty(p.Candidates);Assert.Equal(7,p.Results.Count);
        Assert.Equal(2,p.Results.Count(r=>r.Reason=="LegacyProgramReferenceMissing"));
        await ExecuteAsync("UPDATE dbo.SSYS_COMBOBOX_LIST SET ACTIVE='N' WHERE DATA_TYPE='BUILD_TYPE'");
        p=await Plan();Assert.Equal(4,p.Results.Count(r=>r.Reason=="LegacyRequiredDictionaryMissing"));
    }
    [Fact]
    public async Task DifferentDictionaryLabelsPreserveLegacyVariants_IdenticalLookupCopiesDoNotExpandSource()
    {
        await ExecuteAsync("""
            INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'copy',1,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE='BUILD_TYPE';
            """);
        Assert.Equal(4,(await Plan()).Candidates.Count);
        await ExecuteAsync("UPDATE dbo.SSYS_COMBOBOX_LIST SET DATA_NAME=N'另一標籤' WHERE COMBOBOX_KEY='copy'");
        var p=await Plan();Assert.Equal(8,p.Candidates.Count);Assert.Equal(8,p.Issues.Count);Assert.Equal(4,p.Snapshot.References.Count);Assert.Equal(8,p.Candidates.Select(c=>c.Key).Distinct().Count());
    }
    [Fact]
    public async Task ConcurrentReplayWritesOnce_ReplacementNeedsExplicitOperationAndFailurePreservesSelection()
    {
        var p=await Plan();var store=new SqlMaterialStore(connection);var seq=await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        var saved=await Task.WhenAll(Enumerable.Range(0,3).Select(_=>store.CommitAsync(p,null,Report(p))));Assert.Single(saved,r=>!r.AlreadyCommitted);
        Assert.Equal(seq+4,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        await ExecuteAsync("UPDATE dbo.SYS_RPT_TEACHER_QUERY SET CHECK_STATUS='Y',ACTIVE='Y'; UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'更新專長' WHERE TEACHER_TYPE='Teacher'");
        var next=await Plan();await Assert.ThrowsAsync<ImportConflictException>(()=>store.CommitAsync(next,null,Report(next)));
        await Assert.ThrowsAsync<IOException>(()=>new SqlMaterialStore(connection,_=>Task.FromException(new IOException("Injected"))).CommitAsync(next,p.OperationId,Report(next)));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(seq+4,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        await store.CommitAsync(next,p.OperationId,Report(next));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE ACTIVE='Y' AND CHECK_STATUS='Y'"));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_SELECTION s JOIN dbo.ULIST_MATERIAL_ROW_MAP m ON m.OPERATION_ID=s.OPERATION_ID AND m.PROVIDER=s.PROVIDER JOIN dbo.SYS_RPT_TEACHER_QUERY q ON q.TEACHER_QUERY_KEY=m.TEACHER_QUERY_KEY WHERE q.EXPERTISE=N'更新專長'"));
    }
    [Fact]
    [Trait("CaseId", "M05")]
    public async Task ThirdProjectedKeyCollisionPreservesPreviousSelectionRowsAndManualData()
    {
        var old=await Plan();var store=new SqlMaterialStore(connection);await store.CommitAsync(old,null,Report(old));
        await ExecuteAsync("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'新版本專長' WHERE TEACHER_TYPE='Teacher'");
        var next=await Plan();Assert.Equal(4,next.Candidates.Count);
        var before=await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        var collision=(before+3).ToString("X12",CultureInfo.InvariantCulture);
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("""
            INSERT dbo.SYS_RPT_TEACHER_QUERY(TEACHER_QUERY_KEY,TEACHER_QUERY_SERIAL_KEY,YEAR,IMPORT_TYPE,TEACHER_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES(@key,1,113,'SECOND',N'人工保留','Y','2026/11/03 00:00:00','human',1)
            """,c))
        {q.Parameters.Add("@key",SqlDbType.NVarChar,12).Value=collision;await q.ExecuteNonQueryAsync();}

        var error=await Assert.ThrowsAsync<SqlException>(()=>store.CommitAsync(next,old.OperationId,Report(next)));

        Assert.Contains(error.Number,new[]{2601,2627});
        Assert.Equal(before,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(5,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(1,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE YEAR=113 AND IMPORT_TYPE='SECOND' AND TEACHER_NAME=N'人工保留' AND ACTIVE='Y'"));
        Assert.Equal(0,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE EXPERTISE=N'新版本專長'"));
        Assert.Equal(1,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION"));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_ROW_MAP"));
        await using var verify=await ContainerDatabaseTests.OpenAsync();
        await using var selection=new SqlCommand("SELECT OPERATION_ID FROM dbo.ULIST_MATERIAL_SELECTION",verify);
        Assert.Equal(old.OperationId,await selection.ExecuteScalarAsync());
    }

    [Fact]
    [Trait("CaseId", "M05")]
    public async Task ConcurrentDifferentReplacementsOfSameSelectionHaveOneWinner()
    {
        var old=await Plan();var store=new SqlMaterialStore(connection);await store.CommitAsync(old,null,Report(old));
        await ExecuteAsync("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'競爭版本專長' WHERE TEACHER_TYPE='Teacher'");
        var one=await Plan();
        var allSnapshot=await new SqlMaterialQueryService(connection).ReadAsync(Request with {Source="all"});
        var two=new TeacherMaterialPlanner(new ImportStorageContract()).Build(allSnapshot,SqlMaterialQueryService.RulesHash,DateTimeOffset.UnixEpoch);
        Assert.NotEqual(one.OperationId,two.OperationId);
        Assert.Equal(4,one.Candidates.Count);Assert.Equal(4,two.Candidates.Count);
        var before=await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        async Task<(string Id,bool Won)> Attempt(MaterialPlan plan)
        {
            try {var saved=await store.CommitAsync(plan,old.OperationId,Report(plan));Assert.False(saved.AlreadyCommitted);return(plan.OperationId,true);}
            catch(ImportConflictException e){Assert.Equal("MaterialReplacementRequired",e.Message);return(plan.OperationId,false);}
        }

        var outcomes=await Task.WhenAll(Attempt(one),Attempt(two));

        var winner=Assert.Single(outcomes,r=>r.Won);Assert.Single(outcomes,r=>!r.Won);
        Assert.Equal(before+4,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(8,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE EXPERTISE=N'競爭版本專長'"));
        Assert.Equal(2,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION"));
        Assert.Equal(8,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_ROW_MAP"));
        await using var c=await ContainerDatabaseTests.OpenAsync();
        await using var selection=new SqlCommand("SELECT OPERATION_ID FROM dbo.ULIST_MATERIAL_SELECTION",c);
        Assert.Equal(winner.Id,await selection.ExecuteScalarAsync());
    }

    [Fact]
    public async Task SnapshotChangeAndEmptyProjectionCannotReplaceExistingSelection()
    {
        var p=await Plan();var store=new SqlMaterialStore(connection);await store.CommitAsync(p,null,Report(p));
        await ExecuteAsync("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'字典更新前' WHERE TEACHER_TYPE='Teacher'");
        var next=await Plan();await ExecuteAsync("UPDATE dbo.SSYS_COMBOBOX_LIST SET DATA_NAME=N'更新名稱' WHERE DATA_TYPE='BUILD_TYPE'");
        await Assert.ThrowsAsync<ImportConflictException>(()=>store.CommitAsync(next,p.OperationId,Report(next)));
        await ExecuteAsync("UPDATE dbo.SSYS_COMBOBOX_LIST SET ACTIVE='N' WHERE DATA_TYPE='BUILD_TYPE'");
        next=await Plan();await Assert.ThrowsAsync<ArgumentException>(()=>store.CommitAsync(next,p.OperationId,Report(next)));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(1,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION"));
    }
    [Fact]
    public async Task AnotherSectionKeepsItsOwnSelectionAndGeneratedRows()
    {
        var p=await Plan();var store=new SqlMaterialStore(connection);await store.CommitAsync(p,null,Report(p));
        var first=ImportCommitDatabaseTests.Prepared("batch-first","first");
        await new SqlImportBatchStore(connection).CommitAsync(first,ImportCommitIdentity.Create(first.Package,new(),[],null),(r,m,ct)=>new CommittedImportReport().BuildAsync(first,r,m,ct));
        await ExecuteAsync("UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_TYPE='Tech',UNIVERSITY_KIND='Public' WHERE IMPORT_TYPE='FIRST'; UPDATE dbo.SYS_B_TEACHER SET RANK=N'教授',TRANSFER=N'否' WHERE IMPORT_TYPE='FIRST'");
        var request=Request with {Scope=new(114,1,"first","batch-first")};
        var firstPlan=new TeacherMaterialPlanner(new ImportStorageContract()).Build(await new SqlMaterialQueryService(connection).ReadAsync(request),SqlMaterialQueryService.RulesHash,DateTimeOffset.UnixEpoch);
        Assert.Equal(4,firstPlan.Candidates.Count);await store.CommitAsync(firstPlan,null,Report(firstPlan));
        Assert.Equal(2,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_SELECTION"));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE IMPORT_TYPE='THIRD'"));
        Assert.Equal(4,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE IMPORT_TYPE='FIRST'"));
    }

    [Theory]
    [InlineData("DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE TARGET_TABLE='SYS_B_UNIVERSITY'")]
    [InlineData("UPDATE dbo.SYS_B_UNIVERSITY SET IMPORT_TYPE='FIRST'")]
    [InlineData("UPDATE dbo.SYS_B_PERIOD SET YEAR=113")]
    public async Task MissingOrOutOfScopeParentKeepsAllTeacherSourcesWithExplicitDetachedReasons(string change)
    {
        await ExecuteAsync(change);
        var p=await Plan();Assert.Empty(p.Candidates);Assert.Equal(7,p.Snapshot.Rows.Count);
        Assert.Equal(4,p.Results.Count(r=>r.Reason=="LegacyRelationMissing"));
        Assert.Equal(3,p.Results.Count(r=>r.Reason=="NotTeacherRole"));
        Assert.All(p.Snapshot.Rows,r=>Assert.NotEmpty(r.Fields["TEACHER_KEY"]));
    }

    [Fact]
    public async Task DepartmentNullsAndUnknownRegularKeepLegacyToStringAndCaseSemantics()
    {
        await ExecuteAsync("UPDATE t SET EXPERTISE=NULL,RANK=NULL,TRANSFER=NULL FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY; UPDATE dbo.SYS_B_DEPARTMENT SET ISCED_ID=NULL,WEB_ADDRESS=NULL; UPDATE dbo.SYS_B_DEP_TEA SET REGULAR='Other'");
        var p=await Plan();Assert.Equal(4,p.Candidates.Count);
        var rows=p.Candidates.Where(c=>Equals(c.Values["DEPARTMENT_NAME"],"學系甲")).ToArray();Assert.Equal(2,rows.Length);
        Assert.All(rows,c=>
        {
            foreach(var field in new[]{"EXPERTISE","RANK","RANKNO","TRANSFER","REGULAR","isced_id","DEPARTMENT_ID","WEB_ADDRESS"})Assert.Equal("",c.Values[field]);
            Assert.Equal("Other",c.Values["POSITION"]);
        });
    }

}
