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
