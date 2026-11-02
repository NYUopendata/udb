using System.Data;
using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class ExpertiseDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database=new();
    private string connection="";
    private static ExpertiseRequest Request=>new(new(114,1,"third","batch-a"),"TVEDB",113,1,"second");
    public async Task InitializeAsync()
    {
        await database.InitializeAsync();connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var p=ImportCommitDatabaseTests.Prepared();
        await new SqlImportBatchStore(connection).CommitAsync(p,ImportCommitIdentity.Create(p.Package,new(),[],null),
            (receipt,map,ct)=>new CommittedImportReport().BuildAsync(p,receipt,map,ct));
        await ExecuteAsync("UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_TYPE='Tech'");
        await using var c=await ContainerDatabaseTests.OpenAsync();
        await using(var q=new SqlCommand("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000001',1,114,1,'Y','2026/11/03 00:00:00','test',1),('B00000000000',1,113,1,'Y','2026/11/03 00:00:00','test',1);
            """,c))await q.ExecuteNonQueryAsync();
        var tables=new[]{"SYS_B_UNIVERSITY","SYS_B_COLLEGE","SYS_B_DEPARTMENT","SYS_B_COLLEGE_GROUP","SYS_B_TEACHER","SYS_B_UNI_TEA","SYS_B_COL_TEA","SYS_B_DEP_TEA"};
        var map=new Dictionary<string,string>();
        await using(var q=new SqlCommand("SELECT TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP ORDER BY TARGET_KEY",c))
        await using(var r=await q.ExecuteReaderAsync()){var i=0;while(await r.ReadAsync())map.Add(r.GetString(0),"B"+(++i).ToString("X11",CultureInfo.InvariantCulture));}
        foreach(var table in tables)
        {
            using var data=new DataTable(table);
            await using(var q=new SqlCommand("SELECT * FROM dbo.["+table+"]",c))
            await using(var r=await q.ExecuteReaderAsync())data.Load(r);
            if(data.Columns.Contains("RPT_SEQ"))data.Columns.Remove("RPT_SEQ");
            foreach(DataRow row in data.Rows)
            {
                foreach(DataColumn column in data.Columns)
                    if(column.ColumnName.EndsWith("_KEY",StringComparison.Ordinal) && row[column] is string key && map.TryGetValue(key,out var replacement))row[column]=replacement;
                if(data.Columns.Contains("RPT_MST_KEY"))row["RPT_MST_KEY"]="B00000000000";
                if(data.Columns.Contains("IMPORT_TYPE"))row["IMPORT_TYPE"]="SECOND";
                row["ACTIVE"]="Y";
                if(table=="SYS_B_TEACHER")row["EXPERTISE"]="歷史專長";
            }
            using var bulk=new SqlBulkCopy(c){DestinationTableName="dbo.["+table+"]"};
            foreach(DataColumn col in data.Columns)bulk.ColumnMappings.Add(col.ColumnName,col.ColumnName);
            await bulk.WriteToServerAsync(data);
        }
    }
    public Task DisposeAsync()=>database.DisposeAsync();
    private async Task ExecuteAsync(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}
    private async Task<long> NumberAsync(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);return Convert.ToInt64(await q.ExecuteScalarAsync(),CultureInfo.InvariantCulture);}
    private Task<ExpertiseSnapshot> Snapshot()=>new SqlExpertiseQueryService(connection).ReadAsync(Request);
    private async Task<ExpertisePlan> Plan()=>new ExpertisePlanner(new ImportStorageContract()).Build(await Snapshot(),SqlExpertiseQueryService.RulesHash,DateTimeOffset.UnixEpoch);
    private static Func<ExpertiseReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> Report(ExpertisePlan p)=>(r,m,ct)=>new ExpertiseReport().BuildAsync(p,r,m,ct);

    [Theory]
    [InlineData(CommitFault.BeforeRequest)]
    [InlineData(CommitFault.AfterResponse)]
    [InlineData(CommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RealCommitNetworkFault_RecoversDurableReceiptOrReportsUnknown_WithoutDuplicateWrites(CommitFault fault)
    {
        var p = await Plan();
        var before = await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        await using var proxy = await CommitFaultProxy.StartAsync(connection, fault);
        var interrupted = new SqlExpertiseStore(proxy.ConnectionString);
        if (fault == CommitFault.BeforeRequest)
            await Assert.ThrowsAsync<SqlException>(() => interrupted.CommitAsync(p, Report(p)));
        else if (fault == CommitFault.AfterResponseAndReconnectUnavailable)
            await Assert.ThrowsAsync<ImportCommitUnknownException>(() => interrupted.CommitAsync(p, Report(p)));
        else
        {
            var recovered = await interrupted.CommitAsync(p, Report(p));
            Assert.True(recovered.AlreadyCommitted);
        }
        proxy.AssertInjected();
        var committed = fault != CommitFault.BeforeRequest;
        Assert.Equal(committed ? 1 : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_OPERATION"));
        Assert.Equal(before + (committed ? p.Candidates.Count : 0), await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(committed ? p.Candidates.Count : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_ROW_MAP"));
        Assert.Equal(committed ? p.Candidates.Count : 0, await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
        var direct = new SqlExpertiseStore(connection);
        var saved = await direct.CommitAsync(p, Report(p));
        Assert.Equal(committed, saved.AlreadyCommitted);
        var replay = await direct.CommitAsync(p, (_,_,_) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyCommitted); Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(before + p.Candidates.Count, await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(1, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_OPERATION"));
        Assert.Equal(p.Candidates.Count, await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_ROW_MAP"));
        Assert.Equal(p.Candidates.Count, await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
    }

    [Fact]
    public async Task SqlJoinsKeepAllThreePathsAndRepeatedHistory_WithoutTeacherQueryOrCurrentPublicationGate()
    {
        await ExecuteAsync("UPDATE dbo.SYS_B_UNIVERSITY SET ACTIVE='Y' WHERE IMPORT_TYPE='THIRD'; UPDATE dbo.SYS_B_TEACHER SET ACTIVE='Y' WHERE IMPORT_TYPE='THIRD';");
        var snapshot=await Snapshot();var teachers=snapshot.Current.Where(r=>r.Role=="Teacher").ToArray();
        Assert.Equal(4,teachers.Length);Assert.Equal(4,snapshot.Baseline.Count);
        Assert.Equal(new[]{"College","Department","University"},teachers.Select(t=>t.Path).Distinct().Order());
        Assert.Equal(4,snapshot.Pairs.Count(p=>snapshot.Current.Single(r=>r.Id==p.CurrentId).Path=="Department" && snapshot.Current.Single(r=>r.Id==p.CurrentId).Role=="Teacher"));
        var plan=await Plan();Assert.Equal(6,plan.Candidates.Count);
        Assert.Equal(0,await NumberAsync("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY"));
        Assert.Equal(0,await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
    }
    [Fact]
    public async Task TwoPhysicalHistoricalVersionsSharingTeacherKeyRemainSeparateCombinations()
    {
        await ExecuteAsync("""
            INSERT dbo.SYS_B_TEACHER(TEACHER_KEY,TEACHER_SERIAL_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,IMPORT_TYPE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT TOP(1) t.TEACHER_KEY,2,t.RPT_MST_KEY,t.TEACHER_TYPE,t.TEACHER_NAME,t.EXPERTISE,t.IMPORT_TYPE,t.ACTIVE,t.TRX_DATE,t.TRX_USER_KEY,t.TRX_USER_SERIAL_KEY
            FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY WHERE t.IMPORT_TYPE='SECOND' AND t.TEACHER_TYPE='Teacher';
            """);
        var plan=await Plan();Assert.Equal(5,plan.Snapshot.Baseline.Count);Assert.Equal(8,plan.Candidates.Count);
        Assert.Equal(8,plan.Candidates.Select(c=>c.Key).Distinct().Count());
    }
    [Fact]
    public async Task NativeSqlCollationAndNullTruthAreObserved_AndWrongUsesDepartmentHistory()
    {
        await ExecuteAsync("""
            UPDATE t SET EXPERTISE=CASE WHEN t.IMPORT_TYPE='THIRD' THEN N'ai' ELSE N'AI ' END
            FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_UNI_TEA u ON u.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Teacher';
            UPDATE t SET EXPERTISE=NULL FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_COL_TEA c ON c.TEACHER_KEY=t.TEACHER_KEY WHERE t.IMPORT_TYPE='THIRD' AND t.TEACHER_TYPE='Teacher';
            UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=NULL WHERE TEACHER_KEY=(SELECT MIN(t.TEACHER_KEY) FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY WHERE t.IMPORT_TYPE='SECOND' AND t.TEACHER_TYPE='Teacher');
            INSERT dbo.SYS_B_TEACHER_WRONG(TEACHER_WRONG_KEY,TEACHER_WRONG_SERIAL_KEY,RPT_MST_KEY,DATA_SOURCE,CUSTOMIEZ_UNIVERSITY_ID,CUSTOMIEZ_COLLEGE_ID,CUSTOMIEZ_DEPARTMENT_ID,CUSTOMIEZ_DEPARTMENT_NAME,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'C00000000001',1,'000000000001','TVEDB',u.CUSTOMIEZ_UNIVERSITY_ID,'missing','missing',d.DEPARTMENT_NAME,'Teacher',t.TEACHER_NAME,N'錯誤資料專長','N','2026/11/03 00:00:00','test',1
            FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA dt ON dt.TEACHER_KEY=t.TEACHER_KEY JOIN dbo.SYS_B_DEPARTMENT d ON d.DEPARTMENT_KEY=dt.DEPARTMENT_KEY
            JOIN dbo.SYS_B_COLLEGE_GROUP cg ON cg.DEPARTMENT_KEY=d.DEPARTMENT_KEY JOIN dbo.SYS_B_COLLEGE c ON c.COLLEGE_KEY=cg.COLLEGE_KEY JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=c.UNIVERSITY_KEY
            WHERE t.TEACHER_KEY=(SELECT MIN(TEACHER_KEY) FROM dbo.SYS_B_DEP_TEA WHERE TEACHER_KEY IN (SELECT TEACHER_KEY FROM dbo.SYS_B_TEACHER WHERE IMPORT_TYPE='THIRD' AND TEACHER_TYPE='Teacher'));
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            VALUES('batch-a','wrong-source','TVEDB','SYS_B_TEACHER_WRONG','TEACHER_WRONG_KEY','C00000000001','wrong-source:teacher-wrong');
            """);
        var plan=await Plan();Assert.Contains(plan.Results,r=>r.Reason=="Equal");Assert.Contains(plan.Results,r=>r.Reason=="CurrentNullSqlUnknown");
        Assert.Equal(2,plan.Candidates.Count(c=>Equals(c.Values["DATA_SOURCE"],"SYS_B_TEACHER_WRONG")));
        Assert.Contains(plan.Candidates,c=>Equals(c.Values["HIS_EXPERTISE"],""));
        Assert.Equal(6,plan.Candidates.Count);
    }
    [Fact]
    public async Task LegacySchoolTypeFilterKeepsUnrecognizedSchoolTeachersAsExcluded()
    {
        await ExecuteAsync("UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_TYPE=N'未知' WHERE IMPORT_TYPE='THIRD'");
        var p=await Plan();Assert.Empty(p.Candidates);Assert.Equal(7,p.Snapshot.Current.Count);
        Assert.All(p.Results,r=>Assert.Equal("Excluded",r.Status));
    }
    [Fact]
    public async Task SameSchoolCodeAndTeacherNameInOtherProviderDoesNotCreateCrossSourceMatch()
    {
        await ExecuteAsync("""
            INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'D00000000001',1,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,'Reg',UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,'Y',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM dbo.SYS_B_UNIVERSITY WHERE IMPORT_TYPE='SECOND';
            INSERT dbo.SYS_B_TEACHER(TEACHER_KEY,TEACHER_SERIAL_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,IMPORT_TYPE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT TOP(1) 'D00000000002',1,t.RPT_MST_KEY,t.TEACHER_TYPE,t.TEACHER_NAME,N'另一來源不可配對',t.IMPORT_TYPE,t.ACTIVE,t.TRX_DATE,t.TRX_USER_KEY,t.TRX_USER_SERIAL_KEY
            FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_UNI_TEA u ON u.TEACHER_KEY=t.TEACHER_KEY WHERE t.IMPORT_TYPE='SECOND' AND t.TEACHER_TYPE='Teacher';
            INSERT dbo.SYS_B_UNI_TEA(UNI_TEA_KEY,UNI_TEA_SERIAL_KEY,UNIVERSITY_KEY,TEACHER_KEY,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('D00000000003',1,'D00000000001','D00000000002','Y','2026/11/03 00:00:00','test',1);
            """);
        var snapshot=await new SqlExpertiseQueryService(connection).ReadAsync(Request with {Source="all"});
        Assert.Equal(5,snapshot.Baseline.Count);
        var p=new ExpertisePlanner(new ImportStorageContract()).Build(snapshot,SqlExpertiseQueryService.RulesHash,DateTimeOffset.UnixEpoch);
        Assert.Equal(6,p.Candidates.Count);Assert.DoesNotContain(p.Candidates,c=>Equals(c.Values["HIS_EXPERTISE"],"另一來源不可配對"));
    }
    [Fact]
    public async Task MissingBaselineAndUnselectedRevisionAreRejected()
    {
        await Assert.ThrowsAsync<ArgumentException>(()=>new SqlExpertiseQueryService(connection).ReadAsync(Request with {BaselineYear=112}));
        await Assert.ThrowsAsync<ArgumentException>(()=>new SqlExpertiseQueryService(connection).ReadAsync(Request with {BaselineSection="third"}));
        await ExecuteAsync("DELETE dbo.ULIST_IMPORT_SELECTION");
        await Assert.ThrowsAsync<ImportConflictException>(()=>Snapshot());
    }
    [Fact]
    public async Task CommitKeepsManualQcAndEveryHistoricalCombination_AndConcurrentReplayDoesNotAllocateTwice()
    {
        await ExecuteAsync("""
            INSERT dbo.QC_TEACHER_EXPERTISE(QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE)
            SELECT TOP(1) 'manual',1,RPT_MST_KEY,'manual',N'人工',TEACHER_KEY,N'人工紀錄','Y','N','2026/11/03 00:00:00','human',1,'SYS_B_TEACHER' FROM dbo.SYS_B_TEACHER WHERE IMPORT_TYPE='THIRD' AND TEACHER_TYPE='Teacher';
            """);
        var p=await Plan();var sequence=await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        var store=new SqlExpertiseStore(connection);
        var results=await Task.WhenAll(Enumerable.Range(0,3).Select(_=>store.CommitAsync(p,Report(p))));
        Assert.Single(results,r=>!r.AlreadyCommitted);Assert.Equal(6,p.Candidates.Count);
        Assert.Equal(sequence+6,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(7,await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
        Assert.Equal(1,await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE QC_TEACHER_KEY='manual' AND CHECK_STATUS='Y' AND ACTIVE='N' AND HIS_EXPERTISE=N'人工紀錄'"));
        Assert.Equal(6,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_ROW_MAP m JOIN dbo.QC_TEACHER_EXPERTISE q ON q.QC_TEACHER_KEY=m.QC_TEACHER_KEY WHERE q.CHECK_STATUS='N' AND q.ACTIVE='Y' AND q.HIS_EXPERTISE=N'歷史專長'"));
    }
    [Fact]
    public async Task ChangedSnapshotConflictsBeforeWriting_AndInjectedQcFailureRollsBackLedgerAndKeys()
    {
        var p=await Plan();var sequence=await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        await ExecuteAsync("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'基準已更新' WHERE IMPORT_TYPE='SECOND'");
        await Assert.ThrowsAsync<ImportConflictException>(()=>new SqlExpertiseStore(connection).CommitAsync(p,Report(p)));
        p=await Plan();
        await Assert.ThrowsAsync<IOException>(()=>new SqlExpertiseStore(connection,_=>Task.FromException(new IOException("Injected"))).CommitAsync(p,Report(p)));
        Assert.Equal(sequence,await NumberAsync("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(0,await NumberAsync("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE"));
        Assert.Equal(0,await NumberAsync("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_OPERATION"));
    }
}
