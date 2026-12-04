using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewCaseDatabaseTests : IAsyncLifetime
{
    private string connection = "";
    internal static ReviewScope Scope => new(115,"first","all",["case-batch","case-batch"],3);
    internal static ReviewSettings Settings => new(1,new("choice","fixture-decision"),new("per-option","fixture-remarks"),new());
    internal static ReviewRules Rules => new(1,"固定合成規則",new Dictionary<string,string>{{"A","無誤"}},
        new Dictionary<string,string>{{"A","無誤規則"},{"REVIEW","需人工複核"}});
    private Task<PreparedReview> Read(ReviewScope? scope = null)
        => new SqlReviewCaseQuery(connection).PrepareAsync(scope??Scope,Settings,Rules);
    private async Task Execute(string sql)
    {
        await using var c=new SqlConnection(connection);await c.OpenAsync();
        await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();
    }
    private async Task<int> Number(string sql)
    {
        await using var c=new SqlConnection(connection);await c.OpenAsync();
        await using var q=new SqlCommand(sql,c);return (int)(await q.ExecuteScalarAsync())!;
    }
    public async Task InitializeAsync()
    {
        connection=await ReviewRunDatabaseTests.ConnectionAsync();
        await Execute("""
            DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ>=100;
            DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID IN (N'case-batch',N'case-other');
            DELETE dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID IN (N'case-batch',N'case-other');
            DELETE dbo.SYS_B_TEACHER; DELETE dbo.SYS_B_TEACHER_WRONG; DELETE dbo.SYS_B_UNIVERSITY; DELETE dbo.SYS_B_PERIOD;
            INSERT dbo.ULIST_IMPORT_BATCH VALUES(N'case-batch',115,1,'first',REPLICATE('a',64),REPLICATE('b',64),N'{}',0x01,REPLICATE('c',64),SYSDATETIMEOFFSET());
            INSERT dbo.ULIST_IMPORT_BATCH VALUES(N'case-other',115,1,'first',REPLICATE('a',64),REPLICATE('b',64),N'{}',0x01,REPLICATE('c',64),SYSDATETIMEOFFSET());
            INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('p115',1,115,1,'Y','2026/11/04 00:00:00','test',1);
            INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES(N'uh',1,N'p115',N'001',N'001',N'Reg',N'public',N'1',N'first',N'合成普通校',N'N',N'2026/11/04 00:00:00',N'test',1),
            (N'ut',1,N'p115',N'002',N'002',N'Tech',N'public',N'1',N'first',N'合成技職校',N'N',N'2026/11/04 00:00:00',N'test',1);
            INSERT dbo.SYS_B_TEACHER(TEACHER_KEY,TEACHER_SERIAL_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,CUSTOMIEZ_TEACHER_ID,EXPERTISE,IMPORT_TYPE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES(N'shared',1,N'p115',N'Teacher',N'合成姓名',N'private-id',N' 合成姓名 private-id 合成普通校 量子😀 ',N'first',N'N',N'2026/11/04 00:00:00',N'test',1);
            INSERT dbo.SYS_B_TEACHER_WRONG(TEACHER_WRONG_KEY,TEACHER_WRONG_SERIAL_KEY,RPT_MST_KEY,DATA_SOURCE,CUSTOMIEZ_UNIVERSITY_ID,CUSTOMIEZ_COLLEGE_ID,CUSTOMIEZ_DEPARTMENT_ID,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES(N'shared',1,N'p115',N'TVEDB',N'002',N'c',N'd',N'Teacher',N'另一姓名',N' 錯誤來源研究 ',N'N',N'2026/11/04 00:00:00',N'test',1);
            INSERT dbo.ULIST_IMPORT_ROW_MAP VALUES(N'case-batch','normal-row','HEDB','SYS_B_TEACHER','TEACHER_KEY','shared','synthetic'),
              (N'case-batch','wrong-row','TVEDB','SYS_B_TEACHER_WRONG','TEACHER_WRONG_KEY','shared','synthetic');
            INSERT dbo.QC_TEACHER_EXPERTISE(RPT_SEQ,QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE,IMPORT_BATCH_ID,SOURCE_ROW_ID)
            VALUES(100,N'qc100',1,N'p115',N'uh',N'unit',N'shared',N' 去年普通研究 ','N','Y',N'2026/11/04 00:00:00',N'test',1,N'SYS_B_TEACHER',N'case-batch','normal-row'),
              (101,N'qc101',1,N'p115',N'uh',N'unit2',N'shared',N'另一案去年研究','N','Y',N'2026/11/04 00:00:00',N'test',1,N'SYS_B_TEACHER',NULL,NULL),
              (102,N'qc102',1,N'p115',N'ut',N'unit',N'shared',N'去年錯誤來源研究','N','Y',N'2026/11/04 00:00:00',N'test',1,N'SYS_B_TEACHER_WRONG',NULL,NULL);
            """);
    }
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CorrectTableAndQcIdentityPreserveDistinctCasesAndRedactedProjection()
    {
        var before=await Number("SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QC_TEACHER_EXPERTISE");
        var p=await Read(); Assert.Equal(new[]{100,101,102},p.Cases.Select(x=>x.Source.QcRptSeq));
        Assert.Equal(" 去年普通研究 ",p.Cases[0].Source.PreviousText);
        Assert.Equal("另一案去年研究",p.Cases[1].Source.PreviousText);
        Assert.Equal(" 錯誤來源研究 ",p.Cases[2].Source.CurrentText);
        Assert.Equal("unit",p.Cases[0].Source.UnitName);Assert.Equal("unit2",p.Cases[1].Source.UnitName);
        Assert.Equal("normal-row",p.Cases[0].Source.SourceRowId); Assert.Equal("wrong-row",p.Cases[2].Source.SourceRowId);
        Assert.Equal(" [已隱去] [已隱去] [已隱去] 量子😀 ",p.Cases[0].ApiInput.CurrentExpertise);
        Assert.Contains("\"resolvedPeriodKey\":\"p115\"",p.ScopeJson);Assert.Contains("\"resolvedSemester\":1",p.ScopeJson);
        Assert.Equal(before,await Number("SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QC_TEACHER_EXPERTISE"));
    }
    [Theory]
    [InlineData("HEDB",2)]
    [InlineData("TVEDB",1)]
    public async Task ExplicitProviderCanSelectPartOfMixedBatch(string provider,int count)
    {
        var p=await Read(Scope with {Source=provider,ExpectedCount=count});
        Assert.Equal(count,p.Cases.Count);Assert.All(p.Cases,x=>Assert.Equal(provider,x.Source.Provider));
    }
    [Fact]
    public async Task InactiveAndCheckedCasesAreExcludedButEmptyScopeStillHasResolvedPeriod()
    {
        await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET ACTIVE='N' WHERE RPT_SEQ=100; UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ IN(101,102)");
        var p=await Read(Scope with {ExpectedCount=0});Assert.Empty(p.Cases);Assert.Contains("p115",p.ScopeJson);
        await Assert.ThrowsAsync<ArgumentException>(()=>Read(Scope with {ExpectedCount=0,BatchIds=["missing"]}));
    }
    [Theory]
    [InlineData("missing-batch")]
    [InlineData("batch-case")]
    [InlineData("year")]
    [InlineData("section")]
    [InlineData("count")]
    [InlineData("source")]
    public async Task InvalidRequestedScopeRejectsWithoutRun(string variant)
    {
        var before=await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN");
        var scope=variant switch
        {
            "missing-batch"=>Scope with {BatchIds=["case-batch","missing"]},"batch-case"=>Scope with {BatchIds=["CASE-BATCH"]},
            "year"=>Scope with {Year=114},"section"=>Scope with {Section="third"},"count"=>Scope with {ExpectedCount=2},
            _=>Scope with {Source="INVALID"}
        };
        await Assert.ThrowsAsync<ArgumentException>(()=>Read(scope));
        Assert.Equal(before,await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN"));
    }
    [Theory]
    [InlineData("no-period")]
    [InlineData("multiple-periods")]
    [InlineData("duplicate-period-key")]
    [InlineData("different-semester-period")]
    [InlineData("same-period-key-other-year")]
    [InlineData("unknown-legacy-source")]
    [InlineData("qc-period")]
    [InlineData("teacher-period")]
    [InlineData("university-period")]
    [InlineData("teacher-section")]
    [InlineData("missing-teacher")]
    [InlineData("missing-university")]
    [InlineData("duplicate-teacher")]
    [InlineData("duplicate-university")]
    [InlineData("null-text")]
    [InlineData("unknown-provider")]
    [InlineData("provider-school-conflict")]
    [InlineData("wrong-key-column")]
    [InlineData("known-batch-missing-map")]
    [InlineData("known-source-row-conflict")]
    [InlineData("known-invalid-data-source")]
    [InlineData("ambiguous-legacy-batch")]
    public async Task AmbiguousOrBrokenSourcesCannotBeFilteredAway(string variant)
    {
        var sql=variant switch
        {
            "same-period-key-other-year"=>"INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('p115',1,114,1,'Y','2026/11/04 00:00:00','test',1)",
            "unknown-legacy-source"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET DATA_SOURCE=NULL WHERE RPT_SEQ=101",
            "no-period"=>"DELETE dbo.SYS_B_PERIOD",
            "multiple-periods"=>"INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('another',1,115,1,'Y','2026/11/04 00:00:00','test',1)",
            "different-semester-period"=>"INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('p115s2',1,115,2,'Y','2026/11/04 00:00:00','test',1)",
            "duplicate-period-key"=>"INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('p115',2,115,1,'Y','2026/11/04 00:00:00','test',1)",
            "qc-period"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET PERIOD_KEY='another' WHERE RPT_SEQ=100",
            "teacher-period"=>"UPDATE dbo.SYS_B_TEACHER SET RPT_MST_KEY='another'",
            "university-period"=>"UPDATE dbo.SYS_B_UNIVERSITY SET RPT_MST_KEY='another'",
            "teacher-section"=>"UPDATE dbo.SYS_B_TEACHER SET IMPORT_TYPE='third'",
            "missing-teacher"=>"DELETE dbo.SYS_B_TEACHER_WRONG",
            "missing-university"=>"DELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_KEY='ut'",
            "duplicate-teacher"=>"INSERT dbo.SYS_B_TEACHER(TEACHER_KEY,TEACHER_SERIAL_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,IMPORT_TYPE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('shared',2,'p115','Teacher',N'重複人','first','Y','2026/11/04 00:00:00','test',1)",
            "duplicate-university"=>"INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('uh',2,'p115','003','003','Reg','public','1','first',N'重複校','Y','2026/11/04 00:00:00','test',1)",
            "null-text"=>"UPDATE dbo.SYS_B_TEACHER_WRONG SET EXPERTISE=NULL",
            "unknown-provider"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET PROVIDER='UNKNOWN' WHERE BATCH_ID='case-batch'",
            "provider-school-conflict"=>"UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_TYPE='Tech' WHERE UNIVERSITY_KEY='uh'",
            "wrong-key-column"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET KEY_COLUMN='TEACHER_KEY' WHERE TARGET_TABLE='SYS_B_TEACHER_WRONG'",
            "known-batch-missing-map"=>"DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='case-batch' AND TARGET_TABLE='SYS_B_TEACHER'",
            "known-source-row-conflict"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET SOURCE_ROW_ID='different' WHERE RPT_SEQ=100",
            "known-invalid-data-source"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET DATA_SOURCE='UNKNOWN' WHERE RPT_SEQ=100",
            _=>"INSERT dbo.ULIST_IMPORT_ROW_MAP VALUES('case-other','normal-other','HEDB','SYS_B_TEACHER','TEACHER_KEY','shared','synthetic')"
        };
        await Execute(sql);var error=await Assert.ThrowsAsync<ArgumentException>(()=>Read());
        Assert.StartsWith("ExpertiseReview.",error.Message);Assert.DoesNotContain("合成姓名",error.Message);
    }
    [Fact]
    public async Task ExplicitBatchTakesPrecedenceOverOtherMappingAndExcludesOtherKnownQc()
    {
        await Execute("""
            UPDATE dbo.QC_TEACHER_EXPERTISE SET IMPORT_BATCH_ID='case-other' WHERE RPT_SEQ=101;
            INSERT dbo.ULIST_IMPORT_ROW_MAP VALUES('case-other','other-normal','HEDB','SYS_B_TEACHER','TEACHER_KEY','shared','synthetic');
            """);
        var p=await Read(Scope with {ExpectedCount=2});Assert.Equal(new[]{100,102},p.Cases.Select(x=>x.Source.QcRptSeq));
    }
    [Fact]
    public async Task BatchSourceMustBeProvenEvenWhenExpectedCountIsZero()
    {
        await Execute("DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='case-batch'");
        await Assert.ThrowsAsync<ArgumentException>(()=>Read(Scope with {ExpectedCount=0}));
    }
    [Fact]
    public async Task InternalBatchSemesterDoesNotOverrideUniqueYearPeriod()
    {
        await Execute("UPDATE dbo.ULIST_IMPORT_BATCH SET SEMESTER=2 WHERE BATCH_ID='case-other'; INSERT dbo.ULIST_IMPORT_ROW_MAP VALUES('case-other','school','HEDB','SYS_B_UNIVERSITY','UNIVERSITY_KEY','uh','synthetic')");
        var p=await Read(Scope with {BatchIds=["case-batch","case-other"]});
        Assert.Equal(3,p.Cases.Count); Assert.Contains("\"resolvedSemester\":1",p.ScopeJson);
    }
    [Fact]
    public async Task MultipleWrongCasesAndResolvedSnapshotSurviveStoreRoundTrip()
    {
        await Execute("""
            INSERT dbo.QC_TEACHER_EXPERTISE(RPT_SEQ,QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE)
            SELECT 103,'qc103',QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,N'另一錯誤案原文',CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE
            FROM dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ=102;
            """);
        var p=await Read(Scope with {ExpectedCount=4});
        Assert.Equal(new[]{102,103},p.Cases.Where(x=>x.Source.DataSource=="SYS_B_TEACHER_WRONG").Select(x=>x.Source.QcRptSeq));
        var store=new SqlReviewRunStore(connection); var saved=await store.SaveAsync(p,"test");
        try
        {
            var loaded=await store.FindByKeyAsync(p.RunKey);
            Assert.Equal(ReviewPreparation.CanonicalJson(p),ReviewPreparation.CanonicalJson(loaded!.Snapshot));
        }
        finally
        {
            await using var c=new SqlConnection(connection);await c.OpenAsync();
            await using var q=new SqlCommand("DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id; DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id",c);
            q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=saved.RunId;await q.ExecuteNonQueryAsync();
        }
    }
    [Fact]
    public async Task BatchTextRemainsDataAndCannotExecuteSql()
    {
        await Assert.ThrowsAsync<ArgumentException>(()=>Read(Scope with {BatchIds=["x');DELETE dbo.QC_TEACHER_EXPERTISE;--"]}));
        Assert.Equal(3,await Number("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ>=100"));
    }
    [Fact]
    public async Task KnownSourceWithoutRequestedProviderIsRejected()
    {
        await Execute("DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID='case-batch' AND PROVIDER='TVEDB'");
        await Assert.ThrowsAsync<ArgumentException>(()=>Read(Scope with {Source="TVEDB",ExpectedCount=0}));
    }

}
