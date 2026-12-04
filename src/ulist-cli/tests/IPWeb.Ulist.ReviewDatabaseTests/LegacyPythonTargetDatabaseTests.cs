using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class LegacyPythonTargetDatabaseTests : IAsyncLifetime
{
    private string connection="";
    public async Task InitializeAsync(){await new ReviewCaseDatabaseTests().InitializeAsync();connection=await ReviewRunDatabaseTests.ConnectionAsync();}
    public Task DisposeAsync()=>Task.CompletedTask;
    private async Task Execute(string sql)
    {await using var c=new SqlConnection(connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c);await q.ExecuteNonQueryAsync();}
    private Task<LegacyPythonTargetSnapshot> Read(params string[] keys)=>new SqlLegacyPythonTargetQuery(connection).ReadAsync(keys);
    [Fact]
    public async Task BothSourcesAndHistoricalCasesRemainVisibleWithoutWrites()
    {
        await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET ACTIVE='N',CHECK_STATUS='Y' WHERE RPT_SEQ=100");
        var r=await Read("qc100","qc101","qc102");Assert.Equal(3,r.Rows.Count);Assert.All(r.Rows,x=>Assert.Null(x.Error));
        var normal=r.Rows[0].Target!;var wrong=r.Rows[2].Target!;
        Assert.Equal("N",normal.Active);Assert.Equal("Y",normal.CheckStatus);Assert.Equal(" 去年普通研究 ",normal.PreviousText);
        Assert.Equal(" 錯誤來源研究 ",wrong.CurrentText);Assert.Equal("TVEDB",wrong.Provider);Assert.Equal("wrong-row",wrong.SourceRowId);
        Assert.Equal("SYS_B_TEACHER_WRONG",wrong.DataSource);Assert.Equal("002",wrong.UniversityCode);
        Assert.Equal(r.EvidenceHash,(await Read("qc102","qc101","qc100","qc100")).EvidenceHash);
    }
    [Fact]
    public async Task DuplicateQcKeyKeepsAllCandidatesRegardlessOfStatusOrIdentity()
    {
        await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc100',ACTIVE='N',CHECK_STATUS='Y' WHERE RPT_SEQ=102");
        var r=await Read("qc100");Assert.Equal(new[]{100,102},r.Rows.Select(x=>x.QcRptSeq));
    }
    [Theory]
    [InlineData("missing-teacher")][InlineData("missing-school")][InlineData("missing-period")]
    [InlineData("null-text")][InlineData("unknown-source")][InlineData("teacher-period")][InlineData("school-period")]
    [InlineData("duplicate-period")][InlineData("duplicate-map")][InlineData("source-row-conflict")]
    public async Task InvalidOrAmbiguousSourceIsAnObservationNotAMissingQc(string variant)
    {
        var sql=variant switch
        {
            "missing-teacher"=>"DELETE dbo.SYS_B_TEACHER_WRONG",
            "missing-school"=>"DELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_KEY='ut'",
            "missing-period"=>"DELETE dbo.SYS_B_PERIOD",
            "null-text"=>"UPDATE dbo.SYS_B_TEACHER_WRONG SET EXPERTISE=NULL",
            "unknown-source"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET DATA_SOURCE=NULL WHERE RPT_SEQ=102",
            "teacher-period"=>"UPDATE dbo.SYS_B_TEACHER_WRONG SET RPT_MST_KEY='other'",
            "school-period"=>"UPDATE dbo.SYS_B_UNIVERSITY SET RPT_MST_KEY='other' WHERE UNIVERSITY_KEY='ut'",
            "duplicate-period"=>"INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('p115',2,114,1,'Y','2026/11/04 00:00:00','test',1)",
            "duplicate-map"=>"INSERT dbo.ULIST_IMPORT_ROW_MAP VALUES('case-other','other','TVEDB','SYS_B_TEACHER_WRONG','TEACHER_WRONG_KEY','shared','synthetic')",
            _=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET SOURCE_ROW_ID='conflict' WHERE RPT_SEQ=102"
        };
        var before=await Read("qc102");await Execute(sql);var r=await Read("qc102");
        var row=Assert.Single(r.Rows);Assert.Equal(102,row.QcRptSeq);Assert.Null(row.Target);Assert.NotNull(row.Error);
        Assert.NotEqual(before.EvidenceHash,r.EvidenceHash);
    }
    [Fact]
    public async Task MissingMapRetainsUnknownProviderAndDoesNotFabricateBatch()
    {
        await Execute("DELETE dbo.ULIST_IMPORT_ROW_MAP WHERE TARGET_TABLE='SYS_B_TEACHER_WRONG'");
        var row=Assert.Single((await Read("qc102")).Rows);Assert.Null(row.Error);
        Assert.Null(row.Target!.Provider);Assert.Null(row.Target.BatchId);Assert.Null(row.Target.SourceRowId);
    }
    [Theory]
    [InlineData("QC100")][InlineData("qc100 ")][InlineData("x');DELETE dbo.QC_TEACHER_EXPERTISE;--")][InlineData("missing")]
    public async Task RequestedKeysUseExactParameterizedComparison(string key)
    {
        Assert.Empty((await Read(key)).Rows);Assert.Equal(3,(await Read("qc100","qc101","qc102")).Rows.Count);
    }
    [Fact]
    public async Task UnrequestedChangesDoNotAffectFingerprint()
    {
        var before=await Read("qc100");await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=N'變更' WHERE RPT_SEQ=102");
        Assert.Equal(before.EvidenceHash,(await Read("qc100")).EvidenceHash);
    }
    [Theory]
    [InlineData("teacher-key-case")][InlineData("school-key-case")][InlineData("period-key-case")][InlineData("map-key-case")][InlineData("map-table-case")]
    public async Task CaseInsensitiveDatabaseJoinsCannotSupplyDifferentIdentity(string variant)
    {
        await Execute(variant switch
        {
            "teacher-key-case"=>"UPDATE dbo.SYS_B_TEACHER_WRONG SET TEACHER_WRONG_KEY='SHARED'",
            "school-key-case"=>"UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_KEY='UT' WHERE UNIVERSITY_KEY='ut'",
            "map-key-case"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET TARGET_KEY='SHARED' WHERE TARGET_TABLE='SYS_B_TEACHER_WRONG' AND BATCH_ID='case-batch'",
            "map-table-case"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET TARGET_TABLE='sys_b_teacher_wrong' WHERE TARGET_TABLE='SYS_B_TEACHER_WRONG' AND BATCH_ID='case-batch'",
            _=>"UPDATE dbo.SYS_B_PERIOD SET PERIOD_KEY='P115'"
        });
        var row=Assert.Single((await Read("qc102")).Rows);
        if(variant.StartsWith("map-",StringComparison.Ordinal)&&row.Target is not null)Assert.Null(row.Target.Provider);
        else {Assert.Null(row.Target);Assert.NotNull(row.Error);}
    }
    [Fact]
    public async Task QueryDoesNotWriteHumanOrAiTables()
    {
        async Task<string> Fingerprint()
        {
            await using var c=new SqlConnection(connection);await c.OpenAsync();
            var values=new List<string>();
            foreach(var table in new[]{"QC_TEACHER_EXPERTISE","QCT_EXPERTISE_ERROR","QC_EXPERTISE_AI_RUN","QC_EXPERTISE_AI_RESULT","QC_EXPERTISE_AI_ATTEMPT"})
            {
                await using var q=new SqlCommand("SELECT COUNT_BIG(*),CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo."+table,c);
                await using var reader=await q.ExecuteReaderAsync();await reader.ReadAsync();
                values.Add(reader.GetInt64(0)+":"+(reader.IsDBNull(1)?"null":reader.GetInt32(1).ToString()));
            }
            return string.Join(";",values);
        }
        var before=await Fingerprint();await Read("qc100","qc101","qc102");Assert.Equal(before,await Fingerprint());
    }
}
