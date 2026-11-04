using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class LegacyPythonSnapshotDatabaseTests : IAsyncLifetime
{
    private readonly LegacyPythonImportReportDatabaseTests setup=new();
    private readonly Guid runId=Guid.NewGuid();
    private LegacyPythonImportSnapshot snapshot=null!;
    public async Task InitializeAsync()
    {
        await setup.InitializeAsync();
        var e=await new LegacyPythonEvidenceReader(setup.Fixture.Root).ReadAsync(setup.Manifest.Path,setup.Manifest.Sha256);
        var targets=await new SqlLegacyPythonTargetQuery(setup.Connection).ReadAsync(LegacyPythonImportReports.Keys(e));
        snapshot=LegacyPythonImportSnapshots.Freeze(e,targets,LegacyPythonImportReports.Build(e,targets).ReportHash);
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
        await using var q=new SqlCommand("""
            INSERT dbo.QC_EXPERTISE_AI_RUN(RUN_ID,RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION)
            VALUES(@id,@key,@scope,@input,@rulesHash,@rules,@settings,@status,'test',1);
            INSERT dbo.QC_EXPERTISE_AI_RESULT(RUN_ID,QC_RPT_SEQ,INPUT_HASH,PREVIOUS_TEXT,CURRENT_TEXT,DECISION_STATUS,REMARK_STATUS,
                LOCAL_CHECK_JSON,MODEL_RESULT_JSON,FINAL_CODES_JSON,OPTION_REMARKS_JSON,NEEDS_REVIEW,UPDATED_AT)
            SELECT @id,qc,inputHash,previousText,currentText,decisionStatus,remarkStatus,localJson,modelJson,finalCodesJson,optionRemarksJson,needsReview,SYSDATETIMEOFFSET()
            FROM OPENJSON(@cases) WITH(qc int '$.qcRptSeq',inputHash char(64) '$.inputHash',previousText nvarchar(max) '$.previousText',currentText nvarchar(max) '$.currentText',
                decisionStatus varchar(24) '$.decisionStatus',remarkStatus varchar(24) '$.remarkStatus',localJson nvarchar(max) '$.localJson',modelJson nvarchar(max) '$.modelJson',
                finalCodesJson nvarchar(max) '$.finalCodesJson',optionRemarksJson nvarchar(max) '$.optionRemarksJson',needsReview bit '$.needsReview');
            """,c);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=runId;
        foreach(var pair in new[]{("@key",snapshot.RunKey),("@scope",snapshot.ScopeJson),("@input",snapshot.InputHash),("@rulesHash",snapshot.RulesHash),
            ("@rules",snapshot.RulesJson),("@settings",snapshot.SettingsJson),("@status",snapshot.Status),("@cases",ReviewPreparation.CanonicalJson(snapshot.Cases))})
            q.Parameters.Add(pair.Item1,SqlDbType.NVarChar,-1).Value=pair.Item2;
        await q.ExecuteNonQueryAsync();
    }
    public async Task DisposeAsync()
    {
        await Execute("DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id;DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id");
        await setup.DisposeAsync();
    }
    private async Task Execute(string sql)
    {
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=runId;await q.ExecuteNonQueryAsync();
    }
    [Fact]
    public async Task StoredColumnsReconstructHistoricalSnapshotWithoutAttempts()
    {
        var loaded=await new SqlLegacyPythonImportStore(setup.Connection).FindByKeyAsync(snapshot.RunKey);
        Assert.NotNull(loaded);Assert.Equal(runId,loaded.RunId);Assert.Equal(2,loaded.Results.Count);
        Assert.Equal(ReviewPreparation.CanonicalJson(snapshot),ReviewPreparation.CanonicalJson(loaded.Snapshot));
        Assert.Equal(76,LegacyPythonImportSnapshots.Decode(loaded.Snapshot).Models[0].Evidence.Remarks[0].Result!.Note.EnumerateRunes().Count());
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
        await using var q=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@id",c);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=runId;Assert.Equal(0,(int)(await q.ExecuteScalarAsync())!);
    }
    [Fact]
    public async Task NormalRunReaderExplicitlyRejectsHistoricalExecution()
    {
        var error=await Assert.ThrowsAsync<ArgumentException>(()=>new SqlReviewRunStore(setup.Connection).FindByKeyAsync(snapshot.RunKey));
        Assert.Equal("ExpertiseReview.LegacyRunNotExecutable",error.Message);
    }
    [Fact]
    public async Task LeaseCannotBypassHistoricalRunGuard()
    {
        var error=await Record.ExceptionAsync(async()=>{await using var lease=await new SqlReviewRunLeaseProvider(setup.Connection).AcquireAsync(runId);});
        Assert.Equal("ExpertiseReview.LegacyRunNotExecutable",Assert.IsType<ArgumentException>(error).Message);
    }
    [Theory]
    [InlineData("text")][InlineData("projection")][InlineData("input")][InlineData("scope")][InlineData("rules")][InlineData("status")]
    public async Task CorruptDatabaseProjectionCannotBeReadAsValidHistory(string field)
    {
        await Execute(field switch
        {
            "text"=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET CURRENT_TEXT=N'改寫' WHERE RUN_ID=@id",
            "projection"=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET FINAL_CODES_JSON=N'[]' WHERE RUN_ID=@id",
            "input"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET INPUT_HASH=REPLICATE('c',64) WHERE RUN_ID=@id",
            "scope"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCOPE_JSON=JSON_MODIFY(SCOPE_JSON,'$.manifestHash',REPLICATE('c',64)) WHERE RUN_ID=@id",
            "rules"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET RULES_SNAPSHOT=N'{}' WHERE RUN_ID=@id",
            _=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET STATUS='Running' WHERE RUN_ID=@id"
        });
        await Assert.ThrowsAsync<InvalidDataException>(()=>new SqlLegacyPythonImportStore(setup.Connection).FindByKeyAsync(snapshot.RunKey));
    }
    [Fact]
    public async Task OrdinaryRunIsNotMisclassifiedAsHistoricalImport()
    {
        var ordinary=await new SqlReviewRunStore(setup.Connection).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        Assert.Null(await new SqlLegacyPythonImportStore(setup.Connection).FindByKeyAsync(ordinary.Snapshot.RunKey));
    }
    [Fact]
    public async Task ExistingLeaseLosesEligibilityWhenOriginChanges()
    {
        var ordinary=await new SqlReviewRunStore(setup.Connection).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        try
        {
            await using var lease=await new SqlReviewRunLeaseProvider(setup.Connection).AcquireAsync(ordinary.RunId);
            await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
            await using var q=new SqlCommand("UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCOPE_JSON=JSON_MODIFY(SCOPE_JSON,'$.origin','LegacyPython') WHERE RUN_ID=@id",c);
            q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=ordinary.RunId;await q.ExecuteNonQueryAsync();
            await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>lease.CheckAsync());
        }
        finally
        {
            await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
            await using var q=new SqlCommand("DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id;DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id",c);
            q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=ordinary.RunId;await q.ExecuteNonQueryAsync();
        }
    }
}
