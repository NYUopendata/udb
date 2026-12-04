using System.Data;
using System.Text.Json;
using Xunit.Abstractions;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class LegacyPythonCommitDatabaseTests : IAsyncLifetime
{
    private readonly LegacyPythonImportReportDatabaseTests setup=new();
    private readonly ITestOutputHelper output;
    public LegacyPythonCommitDatabaseTests(ITestOutputHelper output)=>this.output=output;
    private string Key=>LegacyPythonImportSnapshots.RunKey(setup.Manifest.Sha256);
    public Task InitializeAsync()=>setup.InitializeAsync();
    public async Task DisposeAsync()
    {
        await Execute("DELETE r FROM dbo.QC_EXPERTISE_AI_RESULT r JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID WHERE n.RUN_KEY=@key; DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_KEY=@key");
        await setup.DisposeAsync();
    }
    private async Task Execute(string sql)
    {await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();await using var q=new SqlCommand(sql,c);if(sql.Contains("@key",StringComparison.Ordinal))q.Parameters.Add("@key",SqlDbType.Char,64).Value=Key;await q.ExecuteNonQueryAsync();}
    private Task<LegacyPythonImportReport> Report()=>new SqlLegacyPythonImportReporter(setup.Fixture.Root,setup.Connection).ReportAsync(setup.Manifest.Path,setup.Manifest.Sha256);
    private Task<LegacyPythonCommitReceipt> Commit(LegacyPythonImportReport r,string actor="test",CancellationToken ct=default)
        =>new SqlLegacyPythonImportCommitter(setup.Fixture.Root,setup.Connection).CommitAsync(setup.Manifest.Path,setup.Manifest.Sha256,r.ReportHash,actor,ct);
    private Task<StoredLegacyPythonImport?> Stored()=>new SqlLegacyPythonImportStore(setup.Connection).FindByKeyAsync(Key);
    private async Task<string> HumanFingerprint()
    {
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
        await using var q=new SqlCommand("SELECT (SELECT * FROM dbo.QC_TEACHER_EXPERTISE ORDER BY RPT_SEQ FOR JSON PATH) + (SELECT * FROM dbo.QCT_EXPERTISE_ERROR ORDER BY RPT_SEQ FOR JSON PATH)",c);
        return (string)(await q.ExecuteScalarAsync())!;
    }
    [Fact]
    public async Task CommitAndRepeatedSubmissionPreserveIdentityAndHumanData()
    {
        var r=await Report();var human=await HumanFingerprint();var first=await Commit(r);var stored=await Stored();
        var second=await Commit(r,"other");var again=await Stored();
        Assert.Equal(2,first.Added);Assert.Equal(2,first.Imported);Assert.Equal(0,first.Exceptions);Assert.False(first.AlreadyImported);
        Assert.Equal(first.RunId,second.RunId);Assert.Equal(0,second.Added);Assert.True(second.AlreadyImported);
        Assert.Equal(stored!.Snapshot.InputHash,again!.Snapshot.InputHash);
        Assert.Equal(stored.Results.Select(x=>x.ResultId),again.Results.Select(x=>x.ResultId));
        foreach(var pair in stored.Results.Zip(again.Results))Assert.Equal(pair.First.RowVersion,pair.Second.RowVersion);
        Assert.Equal(human,await HumanFingerprint());Assert.Equal(76,LegacyPythonImportSnapshots.Decode(stored.Snapshot).Models[0].Evidence.Remarks[0].Result!.Note.EnumerateRunes().Count());
        await using var c=new SqlConnection(setup.Connection);await c.OpenAsync();
        await using var q=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID WHERE n.RUN_KEY=@key",c);
        q.Parameters.Add("@key",SqlDbType.Char,64).Value=Key;Assert.Equal(0,(int)(await q.ExecuteScalarAsync())!);
    }
    [Fact]
    public async Task ConcurrentCommitsHaveOneRunAndOneInsertPerCase()
    {
        var r=await Report();var receipts=await Task.WhenAll(Enumerable.Range(0,4).Select(_=>Commit(r)));
        Assert.Single(receipts.Select(x=>x.RunId).Distinct());Assert.Equal(2,receipts.Sum(x=>x.Added));Assert.Equal(2,(await Stored())!.Results.Count);
    }
    [Theory]
    [InlineData("qc")][InlineData("artifact")][InlineData("requested-hash")]
    public async Task ChangedReportRejectsBeforeAnyWrite(string variant)
    {
        var r=await Report();if(variant=="qc")await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET HIS_EXPERTISE=N'變更' WHERE RPT_SEQ=100");
        else if(variant=="artifact")await File.WriteAllTextAsync(Path.Combine(setup.Fixture.Root,"openai/case_00001.response.json"),"{}");
        else r=r with{ReportHash=new('c',64)};
        await Assert.ThrowsAsync<InvalidDataException>(()=>Commit(r));Assert.Null(await Stored());
    }
    [Fact]
    public async Task RestoringMissingEvidenceAppendsOnlyPreviouslyExcludedCase()
    {
        var path=Path.Combine(setup.Fixture.Root,"openai/case_00002.response.json");var original=await File.ReadAllBytesAsync(path);File.Delete(path);
        var first=await Commit(await Report());var before=(await Stored())!;Assert.Equal(1,first.Imported);Assert.Equal(1,first.Exceptions);
        await File.WriteAllBytesAsync(path,original);var second=await Commit(await Report(),"repair");var after=(await Stored())!;
        Assert.Equal(first.RunId,second.RunId);Assert.Equal(1,second.Added);Assert.Equal(2,second.Imported);Assert.Equal(0,second.Exceptions);
        Assert.Equal(before.Results[0].ResultId,after.Results[0].ResultId);Assert.Equal(before.Results[0].RowVersion,after.Results[0].RowVersion);
        Assert.Equal(before.Snapshot.Cases[0],after.Snapshot.Cases[0]);Assert.Equal("Completed",after.Snapshot.Status);
        var scope=LegacyPythonImportSnapshots.Decode(after.Snapshot).Scope;
        Assert.Equal(2,scope.Reports.Count);var actions=scope.Actions!;Assert.Equal(new[]{"test","repair"},actions.Select(a=>a.Actor));
        Assert.Equal(new[]{1,1},actions.Select(a=>a.Added));Assert.Equal(new[]{1,2},actions.Select(a=>a.Stored));
    }
    [Fact]
    public async Task RepairedCaseDoesNotRewriteAlreadyImportedHistoricalState()
    {
        var path=Path.Combine(setup.Fixture.Root,"openai/case_00002.response.json");var original=await File.ReadAllBytesAsync(path);File.Delete(path);
        await Commit(await Report());var before=(await Stored())!;
        await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ=100");await File.WriteAllBytesAsync(path,original);
        await Commit(await Report());var after=(await Stored())!;Assert.Equal(before.Snapshot.Cases[0],after.Snapshot.Cases[0]);
        Assert.Equal(before.Results[0].RowVersion,after.Results[0].RowVersion);
    }
    [Fact]
    public async Task NoEligibleCasesDoesNotCreateEmptyRun()
    {
        await Execute("DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ IN(100,102)");var r=await Commit(await Report());
        Assert.Null(r.RunId);Assert.Equal(0,r.Imported);Assert.Equal(2,r.Exceptions);Assert.Null(await Stored());
    }
    [Fact]
    public async Task ExistingImportSurvivesLaterMissingEvidenceWithoutOverwrite()
    {
        await Commit(await Report());var before=(await Stored())!;File.Delete(Path.Combine(setup.Fixture.Root,"prepared.json"));
        var r=await Commit(await Report());var after=(await Stored())!;
        Assert.Equal(2,r.Imported);Assert.Equal(0,r.Added);Assert.Equal(0,r.Exceptions);Assert.Equal(before.Snapshot.InputHash,after.Snapshot.InputHash);
    }
    [Fact]
    public async Task CancellationBeforeCommitDoesNotWrite()
    {
        var r=await Report();using var cancel=new CancellationTokenSource();cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Commit(r,ct:cancel.Token));Assert.Null(await Stored());
    }
    [Theory]
    [InlineData(ReviewCommitFault.BeforeRequest)]
    [InlineData(ReviewCommitFault.AfterResponse)]
    [InlineData(ReviewCommitFault.AfterResponseAndReconnectUnavailable)]
    public async Task RealCommitDisconnectResolvesByManifestWithoutDuplicates(ReviewCommitFault fault)
    {
        var report=await Report();
        await using var proxy=await ReviewCommitFaultProxy.StartAsync(setup.Connection,fault);
        var error=await Assert.ThrowsAsync<ReviewCommitOutcomeUnknownException>(()=>new SqlLegacyPythonImportCommitter(setup.Fixture.Root,proxy.ConnectionString)
            .CommitAsync(setup.Manifest.Path,setup.Manifest.Sha256,report.ReportHash,"test"));
        Assert.Equal(Key,error.RunKey);proxy.AssertInjected();Assert.IsAssignableFrom<SqlException>(error.InnerException);
        var existing=await Stored();Assert.Equal(fault!=ReviewCommitFault.BeforeRequest,existing is not null);
        if(fault==ReviewCommitFault.AfterResponseAndReconnectUnavailable)
        {
            await using var unavailable=new SqlConnection(proxy.ConnectionString);
            await Assert.ThrowsAsync<SqlException>(()=>unavailable.OpenAsync());
        }
        var receipt=await Commit(report);Assert.Equal(2,receipt.Imported);Assert.Equal(existing is null?2:0,receipt.Added);
        if(existing is not null)Assert.Equal(existing.RunId,receipt.RunId);
        Assert.Equal(2,(await Stored())!.Results.Count);
        output.WriteLine("commit-fault-evidence:"+JsonSerializer.Serialize(new{Fault=fault.ToString(),proxy.FaultInjected,proxy.CommitRequests,
            proxy.CommitForwarded,proxy.DroppedResponseBytes,proxy.AcceptedConnections}));
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ResultInsertFailureRollsBackTheWholeImport(bool repair)
    {
        StoredLegacyPythonImport? before=null;
        if(repair)
        {
            var path=Path.Combine(setup.Fixture.Root,"openai/case_00002.response.json");var bytes=await File.ReadAllBytesAsync(path);File.Delete(path);
            await Commit(await Report());before=await Stored();await File.WriteAllBytesAsync(path,bytes);
        }
        var r=await Report();
        await Execute("""
            CREATE TRIGGER dbo.__LegacyImportFail ON dbo.QC_EXPERTISE_AI_RESULT AFTER INSERT AS
            BEGIN
                IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=i.RUN_ID WHERE JSON_VALUE(n.SCOPE_JSON,'$.origin')='LegacyPython')
                    THROW 51180,'SyntheticLegacyImportFailure',1;
            END
            """);
        try
        {
            var error=await Assert.ThrowsAsync<SqlException>(()=>Commit(r));Assert.Equal(51180,error.Number);
            var after=await Stored();
            if(before is null)Assert.Null(after);
            else {Assert.Equal(before.Snapshot.InputHash,after!.Snapshot.InputHash);Assert.Equal(before.Results[0].RowVersion,after.Results[0].RowVersion);}
        }
        finally{await Execute("DROP TRIGGER dbo.__LegacyImportFail");}
        Assert.Equal(repair?1:2,(await Commit(r)).Added);
    }
    [Theory]
    [InlineData("")][InlineData(" actor")][InlineData("actor-too-long")]
    public async Task InvalidActorCannotWrite(string actor)
    {var r=await Report();await Assert.ThrowsAsync<ArgumentException>(()=>Commit(r,actor));Assert.Null(await Stored());}
    [Fact]
    public async Task ChangedCaseTargetCannotMoveAnAlreadyImportedResult()
    {
        await Commit(await Report());var before=(await Stored())!;
        await Execute("UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='renamed' WHERE RPT_SEQ=100; UPDATE dbo.QC_TEACHER_EXPERTISE SET QC_TEACHER_KEY='qc1',TEACHER_KEY='teacher1' WHERE RPT_SEQ=101");
        var error=await Assert.ThrowsAsync<InvalidDataException>(async()=>await Commit(await Report()));
        Assert.Equal("ExpertiseReview.LegacyImportConflict",error.Message);
        var after=(await Stored())!;Assert.Equal(before.Snapshot.InputHash,after.Snapshot.InputHash);
        Assert.Equal(before.Results[0].ResultId,after.Results[0].ResultId);Assert.Equal(before.Results[0].RowVersion,after.Results[0].RowVersion);
    }
}
