using System.Data;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class BookDatabaseTests : IAsyncLifetime
{
    private readonly MaterialDatabaseTests fixture=new();
    private string connection="";
    private static BookRequest Request=>new(new(114,1,"third","batch-a"),"TVEDB");
    public async Task InitializeAsync()
    {
        await fixture.InitializeAsync();connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await Execute("""
            UPDATE dbo.SYS_B_DEP_DET SET STATUS='Y';
            UPDATE dbo.SYS_B_UNIT SET UNIT_NAME=N'教務處',UNIT_TYPE='Admin';
            UPDATE t SET ORGAN=N'教務處',JOB_TITLE=N'教務長',TEACHER_NAME=N'主管甲',IS_AGENT='Y',AREA_PHONE_NUMBER='2',PHONE='12345678',EXTENSION='1'
            FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_UNI_TEA r ON r.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Manager';
            INSERT dbo.ORAGAN_RELATION(RELATION_KEY,RELATION_SERIAL_KEY,ORGANE,R_ORGAN,SEQ,ORGAN_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('book-org',1,N'教務處',N'教務處',10,10,'Y','2026/11/03 00:00:00','fixture',1);
            INSERT dbo.SYS_QUERY_EDU_SYSTEM(EDU_SYSTEM_KEY,EDU_SYSTEM_SERIAL_KEY,QUERY_EDU_SYSTEM,QUERY_EDU_SYSTEM_NAME,BASIC_EDU_SYSTEM,SORING_CODE,LEVEL,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('book-edu',1,N'學士',N'學士','B',1,'1','Y','2026/11/03 00:00:00','fixture',1);
            """);
    }
    public Task DisposeAsync()=>fixture.DisposeAsync();
    private async Task Execute(string sql)
    {await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}

    [Fact]
    public async Task BatchQueryBuildsThirdBookFromBaseTablesWithLegacyManagerAndProgramFormatting()
    {
        var snapshot=await new SqlBookQueryService(connection).ReadAsync(Request);
        Assert.Equal(7,snapshot.Tables.Count);Assert.Single(snapshot.SourceSchools);
        var model=new BookAssemblyService().Build(snapshot);var file=Assert.Single(model.Files);var school=Assert.Single(file.Schools);
        Assert.Equal("1-1.docx",file.FileName);Assert.Equal("https://school.test",school.Website);
        var admin=Assert.Single(school.Administrators.Rows);
        Assert.Equal("教務長",admin[0].Text);Assert.Equal("主管甲",admin[1].Text);Assert.Equal("02-12345678",admin[2].Text);Assert.Equal("01",admin[3].Text);
        var college=Assert.Single(school.Colleges);Assert.Equal("學院甲",college.Name);
        Assert.Contains(college.Managers.Rows,r=>r[0].Text=="學系甲" && r[1].Text=="學士");
        Assert.Empty(school.OtherUnits.Rows);
        await using var c=await ContainerDatabaseTests.OpenAsync();await using var q=new SqlCommand("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY",c);
        Assert.Equal(0,Convert.ToInt32(await q.ExecuteScalarAsync()));
    }

    [Fact]
    public async Task StoppedProgramsRemoveCollegeButKeepSchoolAndSourceDisposition()
    {
        await Execute("UPDATE dbo.SYS_B_DEP_DET SET STATUS='N'");
        var model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Empty(Assert.Single(Assert.Single(model.Files).Schools).Colleges);
        Assert.Equal("Selected",Assert.Single(model.Results).Status);
        await Execute("UPDATE dbo.SYS_B_UNIVERSITY SET IMPORT_TYPE='FIRST'");
        model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Empty(model.Files);Assert.Equal("Excluded",Assert.Single(model.Results).Status);
    }

    [Fact]
    [Trait("CaseId", "R11")]
    public async Task InternalRecruitmentAndSpecialProgramLabelsDoNotReplaceLegacyStatusSelection()
    {
        await Execute("UPDATE dbo.SYS_B_DEP_DET SET STATUS='Y',Additional=N'對內招生',SchoolSystemType=N'特殊專班'");
        var selected=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        var school=Assert.Single(Assert.Single(selected.Files).Schools);
        var college=Assert.Single(school.Colleges);
        Assert.Contains(college.Managers.Rows,r=>r[0].Text=="學系甲" && r[1].Text=="學士");
        await Execute("UPDATE dbo.SYS_B_DEP_DET SET STATUS='N'");
        var stopped=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Empty(Assert.Single(Assert.Single(stopped.Files).Schools).Colleges);
        Assert.Equal("Selected",Assert.Single(stopped.Results).Status);
    }

    [Fact]
    [Trait("CaseId", "B05")]
    public async Task YearsSectionsAndRevisionsCoexistButBookUsesOnlySelectedRequestedBatch()
    {
        await Execute("""
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('000000000113',1,113,1,'Y','2026/11/03 00:00:00','fixture',1);
            UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_NAME=N'114-third-old';
            """);
        async Task Seed(int year,string section,string batch,string? replace=null)
        {
            var initial=ImportCommitDatabaseTests.Prepared(batch,section);
            var package=initial.Package with { Scope=initial.Package.Scope with { Year=year } };
            package=package with { Tables=package.Tables.Select(t=>new StandardSourceTable(t.Schema,t.Rows.Select(r=>
                new StandardSourceRow(r.Schema,r.RowNumber,r.Schema.Headers.Select((h,i)=>h=="學年度"?year.ToString(System.Globalization.CultureInfo.InvariantCulture):r.Values[i]))).ToArray())).ToArray() };
            var refs=new ImportReferenceSnapshot(year==113?"000000000113":"000000000001",initial.References.Systems,initial.References.Cities);
            var prepared=new PreparedImport(package,refs,initial.Campuses,
                new ImportCandidatePlanner(new ImportStorageContract()).Build(package,refs,initial.Campuses,DateTimeOffset.UnixEpoch));
            await new SqlImportBatchStore(connection).CommitAsync(prepared,ImportCommitIdentity.Create(package,new(),[],replace),
                (r,m,ct)=>new CommittedImportReport().BuildAsync(prepared,r,m,ct));
            await using var c=await ContainerDatabaseTests.OpenAsync();
            await using var q=new SqlCommand("""
                UPDATE u SET UNIVERSITY_NAME=@label,UNIVERSITY_TYPE='Tech',UNIVERSITY_KIND='Public'
                FROM dbo.SYS_B_UNIVERSITY u JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_TABLE='SYS_B_UNIVERSITY' AND m.TARGET_KEY=u.UNIVERSITY_KEY WHERE m.BATCH_ID=@batch;
                UPDATE p SET STATUS='Y' FROM dbo.SYS_B_DEP_DET p JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_TABLE='SYS_B_DEP_DET' AND m.TARGET_KEY=p.DEP_DET_KEY WHERE m.BATCH_ID=@batch;
                """,c);
            q.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=batch;
            q.Parameters.Add("@label",SqlDbType.NVarChar,80).Value=$"{year}-{section}-{batch}";
            await q.ExecuteNonQueryAsync();
        }
        await Seed(114,"first","book-first");await Seed(114,"second","book-second");
        await Seed(113,"third","book-prior");await Seed(114,"third","book-revised","batch-a");
        foreach(var scope in new[]{new ImportScope(114,1,"first","book-first"),new(114,1,"second","book-second"),
            new(113,1,"third","book-prior"),new(114,1,"third","book-revised")})
        {
            var snapshot=await new SqlBookQueryService(connection).ReadAsync(new(scope,"TVEDB"));
            var source=Assert.Single(snapshot.SourceSchools);
            var school=Assert.Single(Assert.Single(new BookAssemblyService().Build(snapshot).Files).Schools);
            Assert.Equal($"{scope.Year}-{scope.Section}-{scope.BatchId}",school.Name);
            Assert.Equal(source["UNIVERSITY_KEY"],school.Key);
            Assert.Single(school.Colleges);Assert.Single(school.Campuses);
            foreach(var (name,table) in snapshot.Tables)
                Assert.All(table,r=>
                {
                    // Original ORAGAN_RELATION LEFT JOIN emits an all-NULL placeholder for unmatched dictionary rows.
                    if(name=="Administrators" && r["UNIVERSITY_KEY"]=="")
                        Assert.All(r.Values.Values,value=>Assert.Equal("",value));
                    else Assert.Equal(school.Key,r["UNIVERSITY_KEY"]);
                });
            // The original fallback branch still includes the real manager; the dictionary placeholder adds no row.
            var administrator=Assert.Single(school.Administrators.Rows);
            Assert.Equal("測試值測試值",administrator[0].Text);Assert.Equal("測試人員",administrator[1].Text);
        }
        var stale=await Assert.ThrowsAsync<ImportConflictException>(()=>new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Equal("ImportBatchNotSelected",stale.Message);
        var wrongScope=await Assert.ThrowsAsync<ArgumentException>(()=>new SqlBookQueryService(connection).ReadAsync(new(new(113,1,"third","book-revised"),"TVEDB")));
        Assert.Equal("ImportBatchNotFoundForScope",wrongScope.Message);
        await using var verify=await ContainerDatabaseTests.OpenAsync();
        await using var count=new SqlCommand("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY",verify);
        Assert.Equal(5,Convert.ToInt32(await count.ExecuteScalarAsync()));
    }

    [Fact]
    public async Task OriginalViewDoesNotFilterDictionaryActiveAndRetainsLookupMultiplicity()
    {
        await Execute("UPDATE dbo.SSYS_COMBOBOX_LIST SET ACTIVE='N' WHERE DATA_TYPE IN ('BUILD_TYPE','UNIVERSITY_TYPE')");
        Assert.Single((await new SqlBookQueryService(connection).ReadAsync(Request)).Tables["Universities"]);
        await Execute("""
            INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'book-copy',1,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE='BUILD_TYPE';
            """);
        var model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Equal(2,Assert.Single(model.Files).Schools.Count);Assert.Equal("LegacyDictionaryMultiplicity",Assert.Single(model.Results).Reason);
    }

    [Fact]
    public async Task DepartmentWithoutManagerStillAppearsWithEmptyNameAndNoContact()
    {
        await Execute("UPDATE t SET TEACHER_TYPE='Teacher' FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA r ON r.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Manager'");
        var model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        var college=Assert.Single(Assert.Single(Assert.Single(model.Files).Schools).Colleges);
        var row=Assert.Single(college.Managers.Rows,r=>r[0].Text=="學系甲");
        Assert.Equal("學士",row[1].Text);Assert.Equal("",row[3].Text);Assert.Equal("無",row[4].Text);Assert.Equal("無",row[6].Text);
    }

    [Fact]
    public async Task OtherAcademicManagerUsesOwnChapterWithoutInventingCrossChapterDeduplication()
    {
        await Execute("UPDATE dbo.SYS_B_UNIT SET UNIT_TYPE='Science'");
        var model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        var school=Assert.Single(Assert.Single(model.Files).Schools);
        Assert.Single(school.Administrators.Rows);var row=Assert.Single(school.OtherUnits.Rows);
        Assert.Equal("教務處",row[0].Text);Assert.Equal("教務長",row[1].Text);Assert.Equal("主管甲",row[2].Text);
    }

    [Fact]
    public async Task UndividedCollegeUsesActualCollegeKeyOrderingNotUnusedSequence99()
    {
        await Execute("""
            INSERT dbo.SYS_B_COLLEGE(COLLEGE_KEY,COLLEGE_SERIAL_KEY,UNIVERSITY_KEY,CUSTOMIEZ_COLLEGE_ID,COLLEGE_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT '000000000000',1,UNIVERSITY_KEY,'book-extra',N'不分院','N','2026/11/03 00:00:00','fixture',1 FROM dbo.SYS_B_UNIVERSITY;
            INSERT dbo.SYS_B_COLLEGE_GROUP(COLLEGE_GROUP_KEY,COLLEGE_GROUP_SERIAL_KEY,COLLEGE_KEY,DEPARTMENT_KEY,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT 'book-group',1,'000000000000',DEPARTMENT_KEY,'N','2026/11/03 00:00:00','fixture',1 FROM dbo.SYS_B_DEPARTMENT;
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            VALUES('batch-a','extra-college','TVEDB','SYS_B_COLLEGE','COLLEGE_KEY','000000000000','extra-college'),
                  ('batch-a','extra-college-group','TVEDB','SYS_B_COLLEGE_GROUP','COLLEGE_GROUP_KEY','book-group','extra-college-group');
            """);
        var model=new BookAssemblyService().Build(await new SqlBookQueryService(connection).ReadAsync(Request));
        Assert.Equal(new[]{"不分院","學院甲"},Assert.Single(Assert.Single(model.Files).Schools).Colleges.Select(c=>c.Name));
    }
}
