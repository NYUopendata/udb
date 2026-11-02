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
