using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using IPWeb.Ulist.TestFixtures;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class LegacyPythonImportReportDatabaseTests : IAsyncLifetime
{
    private readonly LegacyPythonReportFixture fixture=new();
    private string connection="";
    private ReviewArtifactRef manifest=null!;
    internal string Connection=>connection;
    internal LegacyPythonReportFixture Fixture=>fixture;
    internal ReviewArtifactRef Manifest=>manifest;
    private async Task Execute(string sql)
    {await using var c=new SqlConnection(connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}
    public async Task InitializeAsync()
    {
        await new ReviewCaseDatabaseTests().InitializeAsync();connection=await ReviewRunDatabaseTests.ConnectionAsync();
        manifest=await fixture.CreateAsync();
        await Execute("""
            DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID IN('batch1','batch2');
            DELETE dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID IN('batch1','batch2');
            INSERT dbo.ULIST_IMPORT_BATCH VALUES(N'batch1',115,1,'first',REPLICATE('a',64),REPLICATE('b',64),N'{}',0x01,REPLICATE('c',64),SYSDATETIMEOFFSET());
            INSERT dbo.ULIST_IMPORT_BATCH VALUES(N'batch2',115,1,'first',REPLICATE('a',64),REPLICATE('b',64),N'{}',0x01,REPLICATE('c',64),SYSDATETIMEOFFSET());
            UPDATE dbo.ULIST_IMPORT_ROW_MAP SET BATCH_ID='batch1',TARGET_KEY='teacher1' WHERE TARGET_TABLE='SYS_B_TEACHER' AND BATCH_ID='case-batch';
            UPDATE dbo.ULIST_IMPORT_ROW_MAP SET BATCH_ID='batch2',TARGET_KEY='teacher2' WHERE TARGET_TABLE='SYS_B_TEACHER_WRONG' AND BATCH_ID='case-batch';
            UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc1',TEACHER_KEY='teacher1',IMPORT_BATCH_ID='batch1' WHERE RPT_SEQ=100;
            UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc2',TEACHER_KEY='teacher2' WHERE RPT_SEQ=102;
            UPDATE dbo.SYS_B_TEACHER SET TEACHER_KEY='teacher1';
            UPDATE dbo.SYS_B_TEACHER_WRONG SET TEACHER_WRONG_KEY='teacher2';
            """);
        var samples=LegacyPythonReportFixture.Fixture("source")["variants"]![0]!["prepared"]!["samples"]!;
        await using var c=new SqlConnection(connection);await c.OpenAsync();
        await using var q=new SqlCommand("""
            UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=@p1 WHERE RPT_SEQ=100;
            UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=@p2 WHERE RPT_SEQ=102;
            UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=@c1;
            UPDATE dbo.SYS_B_TEACHER_WRONG SET EXPERTISE=@c2;
            """,c);
        q.Parameters.Add("@p1",SqlDbType.NVarChar,-1).Value=samples[0]!["previous"]!.GetValue<string>();
        q.Parameters.Add("@p2",SqlDbType.NVarChar,-1).Value=samples[1]!["previous"]!.GetValue<string>();
        q.Parameters.Add("@c1",SqlDbType.NVarChar,-1).Value=samples[0]!["current_text"]!.GetValue<string>();
        q.Parameters.Add("@c2",SqlDbType.NVarChar,-1).Value=samples[1]!["current_text"]!.GetValue<string>();
        await q.ExecuteNonQueryAsync();
    }
    public async Task DisposeAsync()
    {
        try {await Execute("DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ BETWEEN 100 AND 102; DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID IN('batch1','batch2'); DELETE dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID IN('batch1','batch2')");}
        finally {fixture.Dispose();}
    }
    private Task<LegacyPythonImportReport> Report()=>new SqlLegacyPythonImportReporter(fixture.Root,connection).ReportAsync(manifest.Path,manifest.Sha256);
    [Fact]
    public async Task NativePackageThroughSqlProducesStablePrivateReport()
    {
        var r=await Report();Assert.Equal(2,r.Eligible);Assert.Equal(2,r.CompletedCases);Assert.Equal(2,r.IncompleteCostCases);
        Assert.Equal(new int?[]{100,102},r.Rows.Select(x=>x.QcRptSeq));Assert.Equal(r.ReportHash,(await Report()).ReportHash);
        var json=JsonSerializer.Serialize(r);Assert.DoesNotContain("teacher1",json);Assert.DoesNotContain("量子",json);
    }
    [Theory]
    [InlineData("previous")][InlineData("current")][InlineData("active")][InlineData("checked")]
    public async Task CurrentSourceChangeInvalidatesReportAndMarksHistory(string variant)
    {
        var before=await Report();await Execute(variant switch
        {"previous"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=N'變更原文' WHERE RPT_SEQ=100",
         "current"=>"UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'變更新文'",
         "active"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET ACTIVE='N' WHERE RPT_SEQ=100",
         _=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ=100"});
        var after=await Report();Assert.Equal(2,after.Eligible);Assert.Equal(1,after.Stale);Assert.NotEqual(before.ReportHash,after.ReportHash);
    }
    [Theory]
    [InlineData("ambiguous")][InlineData("broken-ambiguous")][InlineData("missing")][InlineData("identity")][InlineData("source")]
    public async Task SqlExceptionsConserveManifestTotal(string variant)
    {
        await Execute(variant switch
        {"ambiguous"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc1',TEACHER_KEY='teacher1' WHERE RPT_SEQ=101",
         "broken-ambiguous"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc1',DATA_SOURCE=NULL WHERE RPT_SEQ=101",
         "missing"=>"DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ=100",
         "identity"=>"UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_ID='009' WHERE UNIVERSITY_KEY='uh'",
         _=>"DELETE dbo.SYS_B_TEACHER"});
        var r=await Report();Assert.Equal(2,r.Total);Assert.Equal(1,r.Eligible);Assert.Equal(1,r.Exceptions);
        Assert.Equal(variant switch{"ambiguous" or "broken-ambiguous"=>"AmbiguousQc","missing"=>"MissingQc","identity"=>"IdentityMismatch",_=>"TargetSourceIncomplete"},r.Rows[0].MappingStatus);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ArtifactMutationRemainsAnExplicitException(bool missing)
    {
        var before=await Report();var path=Path.Combine(fixture.Root,"openai/case_00001.response.json");
        if(missing)File.Delete(path);else await File.WriteAllTextAsync(path,"{}");
        var r=await Report();Assert.Equal(1,r.Eligible);Assert.Equal(1,r.Exceptions);Assert.NotEqual(before.ReportHash,r.ReportHash);
        Assert.Equal(missing?"ArtifactMissing":"ArtifactHashMismatch",r.Rows[0].EvidenceStatus);
        Assert.Equal(1,missing?r.MissingFiles:r.HashMismatchFiles);
    }
}
