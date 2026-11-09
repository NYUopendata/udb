using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class ErrorReportDatabaseTests : IAsyncLifetime
{
    private readonly MaterialDatabaseTests fixture = new();
    private string connection = "";
    private static ErrorReportRequest Request => new(new(114, 1, "third", "batch-a"), "TVEDB");
    public async Task InitializeAsync()
    {
        await fixture.InitializeAsync();
        connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await Execute("""
            INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('report-error',1,'ERROR_DATA_KIND','ERROR_TEST',N'測試',1,'Y','2026/11/03 00:00:00','test',1);
            INSERT dbo.SBR_IMPORT_ERROR(IMPORT_ERROR_KEY,IMPORT_ERROR_SERIAL_KEY,UNIVERSITY_KEY,TABLE_NAME,DATA_KEY,ERROR_DATA_FORM,ERROR_DATA_KIND,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT x.k,1,u.UNIVERSITY_KEY,'SYS_B_DEPARTMENT',d.DEPARTMENT_KEY,'U_DEPARTMENT','ERROR_TEST',x.message,'Y',x.dt,'test',1
            FROM dbo.SYS_B_UNIVERSITY u CROSS JOIN dbo.SYS_B_DEPARTMENT d
            CROSS JOIN (VALUES ('error-1',N'本批錯誤','2026/11/03 00:00:01'),('error-2',N'本批錯誤','2026/11/03 00:00:02'),('unmapped',N'其他人工記錄不可串入','2026/11/03 00:00:03')) x(k,message,dt);
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            SELECT 'batch-a',m.SOURCE_ROW_ID,m.PROVIDER,'SBR_IMPORT_ERROR','IMPORT_ERROR_KEY',x.k,x.k
            FROM dbo.ULIST_IMPORT_ROW_MAP m CROSS JOIN (VALUES ('error-1'),('error-2')) x(k)
            WHERE m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_UNIVERSITY';
            """);
    }
    public Task DisposeAsync() => fixture.DisposeAsync();
    private async Task Execute(string sql)
    { await using var c = await ContainerDatabaseTests.OpenAsync(); await using var q = new SqlCommand(sql, c); await q.ExecuteNonQueryAsync(); }

    [Fact]
    public async Task AllQueriesExecuteWithScopedAggregationAndHiddenDatesKeepDuplicateReportRows()
    {
        var before = await ImportCliProcessDatabaseTests.Snapshot();
        var snapshot = await new SqlErrorReportQueryService(connection).ReadAsync(Request);
        var rows = snapshot.Rows.Where(r => r.ReportId == "DepartmentInfoError").ToArray();
        Assert.Equal(2, rows.Length);
        Assert.All(rows, r => { Assert.Contains("本批錯誤", r.Values[14]); Assert.DoesNotContain("其他人工記錄", r.Values[14]); });
        Assert.Equal(rows[0].Values.ToArray(), rows[1].Values.ToArray());
        Assert.Equal(before, await ImportCliProcessDatabaseTests.Snapshot());
        await Execute("UPDATE dbo.SYS_B_DEPARTMENT SET WEB_ADDRESS=N'無'");
        Assert.DoesNotContain((await new SqlErrorReportQueryService(connection).ReadAsync(Request)).Rows, r => r.ReportId == "DepartmentInfoError");
    }

    [Fact]
    public async Task WrongScopeProviderStaleSelectionAndDamagedArchiveAreRejected()
    {
        var service = new SqlErrorReportQueryService(connection);
        await Assert.ThrowsAsync<ArgumentException>(() => service.ReadAsync(Request with { Scope = Request.Scope with { Year = 113 } }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.ReadAsync(Request with { Source = "HEDB" }));
        await Execute("UPDATE dbo.ULIST_IMPORT_BATCH SET ARCHIVE_SHA256=REPLICATE('0',64)");
        await Assert.ThrowsAsync<InvalidDataException>(() => service.ReadAsync(Request));
        await Execute("DELETE dbo.ULIST_IMPORT_SELECTION");
        await Assert.ThrowsAsync<ImportConflictException>(() => service.ReadAsync(Request));
    }

    [Fact]
    public async Task InactiveErrorsAreExcludedFromRowsAndAggregatedReasons()
    {
        await Execute("UPDATE dbo.SBR_IMPORT_ERROR SET ACTIVE='N',COMMENT=N'覆核已排除' WHERE IMPORT_ERROR_KEY='error-2'");
        var snapshot = await new SqlErrorReportQueryService(connection).ReadAsync(Request);
        var row = Assert.Single(snapshot.Rows, r => r.ReportId == "DepartmentInfoError");
        Assert.Contains("本批錯誤", row.Values[14]);
        Assert.DoesNotContain("覆核已排除", row.Values[14]);
        await Execute("UPDATE dbo.SBR_IMPORT_ERROR SET ACTIVE='N' WHERE IMPORT_ERROR_KEY='error-1'");
        Assert.DoesNotContain((await new SqlErrorReportQueryService(connection).ReadAsync(Request)).Rows, r => r.ReportId == "DepartmentInfoError");
    }

    [Fact]
    public async Task UrlReviewComesFromSbrImportErrorIsBatchScopedAndChangesSnapshot()
    {
        // A school-level URL-check error links to its source row through UNIVERSITY_KEY; one copy is mapped
        // to batch-a, an identical copy belongs only to another batch and must be ignored.
        await Execute("""
            INSERT dbo.SBR_IMPORT_ERROR(IMPORT_ERROR_KEY,IMPORT_ERROR_SERIAL_KEY,UNIVERSITY_KEY,TABLE_NAME,DATA_KEY,ERROR_DATA_FORM,ERROR_DATA_KIND,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT x.k,1,m.TARGET_KEY,'SYS_B_UNIVERSITY','','U_DATA','ERROR_WEBSITE',N'網址連線逾時，詳見UrlChecks',x.a,'2026/11/03 00:00:04','test',1
            FROM dbo.ULIST_IMPORT_ROW_MAP m CROSS JOIN (VALUES ('url-a','N'),('url-other','Y')) x(k,a)
            WHERE m.BATCH_ID='batch-a' AND m.PROVIDER='TVEDB' AND m.TARGET_TABLE='SYS_B_UNIVERSITY';
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            SELECT 'batch-a',SOURCE_ROW_ID,PROVIDER,'SBR_IMPORT_ERROR','IMPORT_ERROR_KEY','url-a','url-a'
            FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='batch-a' AND PROVIDER='TVEDB' AND TARGET_TABLE='SYS_B_UNIVERSITY';
            """);
        var service = new SqlErrorReportQueryService(connection);
        var before = await service.ReadAsync(Request);
        var review = Assert.Single(before.UrlReviews);
        Assert.Equal(("TVEDB", "N"), (review.Provider, review.Active));
        Assert.Contains(before.Sources, s => s.SourceRowId == review.SourceRowId && s.StandardSheet == "學校");
        await Execute("UPDATE dbo.SBR_IMPORT_ERROR SET ACTIVE='Y' WHERE IMPORT_ERROR_KEY='url-a'");
        var after = await service.ReadAsync(Request);
        Assert.Equal("Y", Assert.Single(after.UrlReviews).Active);
        Assert.NotEqual(before.ContentHash, after.ContentHash);
        Assert.Equal(before.ArchiveHash, after.ArchiveHash);
    }

    [Fact]
    public async Task UrlCheckErrorsAreReportedOnlyOnUrlSheetsNotInFieldReasons()
    {
        // Same department, one URL-check error and one ordinary website-format error.
        await Execute("""
            INSERT dbo.SBR_IMPORT_ERROR(IMPORT_ERROR_KEY,IMPORT_ERROR_SERIAL_KEY,UNIVERSITY_KEY,TABLE_NAME,DATA_KEY,ERROR_DATA_FORM,ERROR_DATA_KIND,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT x.k,1,u.UNIVERSITY_KEY,'SYS_B_DEPARTMENT',d.DEPARTMENT_KEY,'U_DEPARTMENT','ERROR_WEBSITE',x.message,'Y','2026/11/03 00:00:05','test',1
            FROM dbo.SYS_B_UNIVERSITY u CROSS JOIN dbo.SYS_B_DEPARTMENT d
            CROSS JOIN (VALUES ('web-check',N'網址連線失敗，詳見UrlChecks'),('web-format',N'網址格式錯誤')) x(k,message);
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            SELECT 'batch-a',m.SOURCE_ROW_ID,m.PROVIDER,'SBR_IMPORT_ERROR','IMPORT_ERROR_KEY',x.k,x.k
            FROM dbo.ULIST_IMPORT_ROW_MAP m CROSS JOIN (VALUES ('web-check'),('web-format')) x(k)
            WHERE m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_UNIVERSITY';
            """);
        var snapshot = await new SqlErrorReportQueryService(connection).ReadAsync(Request);
        var rows = snapshot.Rows.Where(r => r.ReportId == "DepartmentInfoError").ToArray();
        Assert.NotEmpty(rows);
        Assert.All(rows, r => { Assert.Contains("網址格式錯誤", r.Values[14]); Assert.DoesNotContain("詳見UrlChecks", r.Values[14]); });
    }

    [Fact]
    public async Task SchoolCampusCollegeAndCollegeTeacherErrorsEachLandOnTheirOwnSheet()
    {
        // Errors keyed to batch entities, plus school-level errors with an empty DATA_KEY.
        await Execute("""
            DECLARE @school nvarchar(12)=(SELECT TOP(1) TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='batch-a' AND PROVIDER='TVEDB' AND TARGET_TABLE='SYS_B_UNIVERSITY');
            DECLARE @area nvarchar(12)=(SELECT TOP(1) TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='batch-a' AND TARGET_TABLE='SYS_B_UNIVERSITY_AREA');
            DECLARE @college nvarchar(12)=(SELECT TOP(1) TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='batch-a' AND TARGET_TABLE='SYS_B_COLLEGE');
            DECLARE @teacher nvarchar(12)=(SELECT TOP(1) c.TEACHER_KEY FROM dbo.SYS_B_COL_TEA c JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=c.TEACHER_KEY
                JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_COL_TEA' AND m.TARGET_KEY=c.COL_TEA_KEY WHERE t.TEACHER_TYPE='Teacher');
            UPDATE dbo.SYS_B_TEACHER SET TEACHER_TYPE='Manager' WHERE TEACHER_KEY=(SELECT TOP(1) c.TEACHER_KEY FROM dbo.SYS_B_COL_TEA c
                JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_COL_TEA' AND m.TARGET_KEY=c.COL_TEA_KEY WHERE c.TEACHER_KEY<>@teacher);
            DECLARE @manager nvarchar(12)=(SELECT TOP(1) c.TEACHER_KEY FROM dbo.SYS_B_COL_TEA c JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=c.TEACHER_KEY
                JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_COL_TEA' AND m.TARGET_KEY=c.COL_TEA_KEY WHERE t.TEACHER_TYPE='Manager');
            IF @school IS NULL OR @area IS NULL OR @college IS NULL OR @teacher IS NULL OR @manager IS NULL THROW 50000,'fixture lacks entities',1;
            INSERT dbo.SBR_IMPORT_ERROR(IMPORT_ERROR_KEY,IMPORT_ERROR_SERIAL_KEY,UNIVERSITY_KEY,TABLE_NAME,DATA_KEY,ERROR_DATA_FORM,ERROR_DATA_KIND,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            SELECT x.k,1,@school,x.t,x.d,'F','ERROR_TEST',x.message,x.a,'2026/11/03 00:00:06','test',1 FROM (VALUES
              ('s-uni','SYS_B_UNIVERSITY','',N'含有不知名字元','Y',1),('s-hist','SYS_B_UNIVERSITY_DETAIL','',N'無創校沿革','Y',2),
              ('s-uni-off','SYS_B_UNIVERSITY','',N'覆核排除','N',3),
              ('s-area0','SYS_B_UNIVERSITY_AREA','',N'無校本部','Y',4),('s-area','SYS_B_UNIVERSITY_AREA',@area,N'郵遞區號錯誤','Y',5),
              ('s-area2','SYS_B_UNIVERSITY_AREA',@area,N'校區電話格式錯誤','Y',6),
              ('s-col0','SYS_B_COLLEGE','',N'學校無任何學院','Y',7),('s-col','SYS_B_COLLEGE',@college,N'學院錯誤','Y',8),
              ('s-col-nom','SYS_B_COL_TEA',@college,N'學院無任何學院主管','Y',9),
              ('s-colm','SYS_B_COL_TEA',@manager,N'學院主管電話格式','Y',10),('s-colt','SYS_B_COL_TEA',@teacher,N'學院聘教師姓名亂碼','Y',11)) x(k,t,d,message,a,seq) ORDER BY x.seq;
            INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN)
            SELECT 'batch-a',m.SOURCE_ROW_ID,m.PROVIDER,'SBR_IMPORT_ERROR','IMPORT_ERROR_KEY',e.IMPORT_ERROR_KEY,e.IMPORT_ERROR_KEY
            FROM dbo.ULIST_IMPORT_ROW_MAP m JOIN dbo.SBR_IMPORT_ERROR e ON e.IMPORT_ERROR_KEY LIKE 's-%'
            WHERE m.BATCH_ID='batch-a' AND m.TARGET_TABLE='SYS_B_UNIVERSITY' AND m.TARGET_KEY=@school;
            """);
        var rows = (await new SqlErrorReportQueryService(connection).ReadAsync(Request)).Rows;
        // The fixture import already writes its own school-level errors, so assert membership, not equality.
        string[] Reasons(string id) => rows.Where(r => r.ReportId == id).Select(r => r.Values[^2]!).ToArray();
        var school = Assert.Single(Reasons("UniversityInfoError"));
        Assert.Contains("含有不知名字元", school); Assert.Contains("無創校沿革", school); Assert.DoesNotContain("覆核排除", school);
        var campus = rows.Where(r => r.ReportId == "CampusInfoError").ToArray();
        Assert.Contains(campus, r => r.Values[3] == "" && r.Values[^2]!.Contains("無校本部"));
        Assert.Contains(campus, r => r.Values[3] != "" && r.Values[^2]!.Contains("郵遞區號錯誤") && r.Values[^2]!.Contains("校區電話格式錯誤") && r.Values[^1] == "表3.校區");
        Assert.Contains(rows, r => r.ReportId == "CollegeInfoError" && r.Values[3] == "" && r.Values[^2]!.Contains("學校無任何學院"));
        Assert.Contains(rows, r => r.ReportId == "CollegeInfoError" && r.Values[3] != "" && r.Values[^2]!.Contains("學院錯誤"));
        Assert.Contains("學院主管電話格式", Reasons("CollegeManagerInfoError"));
        Assert.Contains("學院聘教師姓名亂碼", Reasons("CollegeTeacherInfoError"));
        Assert.DoesNotContain("學院聘教師姓名亂碼", Reasons("CollegeManagerInfoError"));
        Assert.DoesNotContain("學院主管電話格式", Reasons("CollegeTeacherInfoError"));
        foreach (var id in new[] { "UniversityInfoError", "CampusInfoError", "CollegeInfoError", "CollegeManagerInfoError", "CollegeTeacherInfoError" })
            Assert.All(Reasons(id), r => Assert.DoesNotContain("學院無任何學院主管", r));
    }

    [Fact]
    public async Task ManualExpertiseUsesReviewedErrorsUserJoinAndAExclusionWithoutActiveFilter()
    {
        await Execute("""
            DECLARE @teacher nvarchar(12)=(SELECT TOP(1) TEACHER_KEY FROM dbo.SYS_B_TEACHER WHERE TEACHER_TYPE='Teacher');
            DECLARE @school nvarchar(12)=(SELECT TOP(1) UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY);
            INSERT dbo.SYS_B_USER(USER_KEY,USER_SERIAL_KEY,USER_ID,USER_NAME,JOB_TITLE,PASSWORD,E_MAIL,IP_ADR,FIRST_TIME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('reviewer',1,'reviewer',N'檢核人員', '', '', '', '', 'N','N','2026/11/03 00:00:00','test',1);
            INSERT dbo.QC_TEACHER_EXPERTISE(QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('review-qc',1,'000000000001',@school,N'學系甲',@teacher,N'舊專長','Y','N','2026/11/03 00:00:00','test',1);
            INSERT dbo.QCT_EXPERTISE_ERROR(EXPERTISE_ERROR_KEY,EXPERTISE_ERROR_SERIAL_KEY,TEACHER_KEY,ERROR_COLUMN,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('review-ok',1,@teacher,'SKILL','B',N'請確認專長','N','2026/11/03 00:00:00','reviewer',1),
                  ('review-a',1,@teacher,'SKILL','A',N'不列A','Y','2026/11/03 00:00:00','reviewer',1),
                  ('review-user',1,@teacher,'SKILL','B',N'缺人員','Y','2026/11/03 00:00:00','missing',1);
            """);
        var snapshot = await new SqlErrorReportQueryService(connection).ReadAsync(Request);
        var row = Assert.Single(snapshot.Rows, r => r.ReportId == "ExpertiseErrorList");
        Assert.Equal("114", row.Values[0]); Assert.Equal("請確認專長", row.Values[11]); Assert.Equal("檢核人員", row.Values[12]);
        Assert.Equal("表1-1教師基本資料表", row.Values[14]);
    }
}
