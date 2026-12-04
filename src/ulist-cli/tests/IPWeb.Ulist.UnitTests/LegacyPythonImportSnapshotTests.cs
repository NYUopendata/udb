using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using IPWeb.Ulist.TestFixtures;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonImportSnapshotTests : IDisposable
{
    private readonly LegacyPythonReportFixture fixture=new();
    public void Dispose()=>fixture.Dispose();
    private async Task<(LegacyPythonEvidenceReport E,LegacyPythonTargetSnapshot T)> Inputs()
    {
        var e=await fixture.EvidenceAsync();var rows=e.Source!.Cases.Select((c,i)=>
        {
            var s=c.Mapping!;var t=new LegacyPythonTarget(i+100,s.QcKey,s.TeacherKey,s.Year,s.UniversityCode,s.DataSource!,"p115",s.PreviousText,s.CurrentText,"Y","N",s.Provider,s.BatchId);
            return new LegacyPythonTargetObservation(s.QcKey,i+100,t,null,new('a',64));
        }).ToArray();return (e,new(rows,new('b',64)));
    }
    private static LegacyPythonImportSnapshot Freeze(LegacyPythonEvidenceReport e,LegacyPythonTargetSnapshot t)
        =>LegacyPythonImportSnapshots.Freeze(e,t,LegacyPythonImportReports.Build(e,t).ReportHash);
    [Fact]
    public async Task RoundTripPreservesNativeEvidenceAndHistoricalRemarkWithoutFakeAttempts()
    {
        var (e,t)=await Inputs();var s=Freeze(e,t);var decoded=LegacyPythonImportSnapshots.Decode(s);
        Assert.Equal("Completed",s.Status);Assert.Equal(2,s.Cases.Count);
        Assert.Equal(e.Source!.Run.GetProperty("signature").GetString(),decoded.Scope.Run.GetProperty("signature").GetString());
        Assert.Equal(76,decoded.Models[0].Evidence.Remarks[0].Result!.Note.EnumerateRunes().Count());
        Assert.Equal(LegacyPythonJson.Canonical(e.Cases[0].NativeDecision!.Value),LegacyPythonJson.Canonical(decoded.Models[0].Evidence.NativeDecision!.Value));
        Assert.Equal("LegacyPython",decoded.Settings.Origin);Assert.All(decoded.Models,m=>Assert.Equal("Incomplete",m.CostStatus));
        Assert.DoesNotContain("attempts",string.Join("",s.Cases.Select(c=>c.ModelJson)));
        Assert.Equal(s.InputHash,Freeze(e,t).InputHash);
    }
    [Fact]
    public async Task StaleStoresOldTextSeparatelyFromCurrentTargetAndRequiresReview()
    {
        var (e,t)=await Inputs();t=t with{Rows=[t.Rows[0] with{Target=t.Rows[0].Target! with{CurrentText="現在的新文"}},t.Rows[1]]};
        var s=Freeze(e,t);var decoded=LegacyPythonImportSnapshots.Decode(s);Assert.True(decoded.Sources[0].Stale);
        Assert.Equal(e.Source!.Cases[0].Mapping!.CurrentText,s.Cases[0].CurrentText);
        Assert.Equal("現在的新文",decoded.Sources[0].TargetAtImport.CurrentText);Assert.True(s.Cases[0].NeedsReview);
    }
    [Fact]
    public async Task ReportMismatchCannotProduceACommitSnapshot()
    {var (e,t)=await Inputs();Assert.Throws<InvalidDataException>(()=>LegacyPythonImportSnapshots.Freeze(e,t,new('c',64)));}
    [Fact]
    public async Task OnlyEligibleCasesAreFrozenAndExceptionsRemainInScope()
    {
        var (e,t)=await Inputs();e=e with{Cases=[e.Cases[0],e.Cases[1] with{Error="MissingDecisionResult"}]};
        var s=Freeze(e,t);Assert.Single(s.Cases);Assert.Equal("Partial",s.Status);
        var report=Assert.Single(LegacyPythonImportSnapshots.Decode(s).Scope.Reports);Assert.Equal(2,report.Total);Assert.Equal(1,report.Exceptions);
    }
    [Fact]
    public async Task NoEligibleCaseDoesNotCreateEmptyRun()
    {var (e,t)=await Inputs();Assert.Throws<InvalidDataException>(()=>Freeze(e,t with{Rows=[]}));}
    [Fact]
    public async Task DecisionsOnlyRetainsNullRemarkSettingsAndPendingState()
    {
        var (e,t)=await Inputs();e=e with{RemarkSettings=null,Cases=e.Cases.Select(c=>c with{Remarks=[],Aggregate=null,NativeRemarks=[]}).ToArray()};
        var s=Freeze(e,t);Assert.Equal("Partial",s.Status);Assert.All(s.Cases,c=>Assert.Equal("pending",c.RemarkStatus));
        Assert.Null(LegacyPythonImportSnapshots.Decode(s).Settings.Remarks);
    }
    [Theory]
    [InlineData("input")][InlineData("rules")][InlineData("scope")][InlineData("settings")][InlineData("status")][InlineData("run-key")]
    [InlineData("local")][InlineData("model")][InlineData("text")][InlineData("codes")][InlineData("remarks")][InlineData("needs-review")]
    [InlineData("qc")][InlineData("case-id")][InlineData("case-input")][InlineData("decision-status")][InlineData("remark-status")]
    public async Task ChangedPersistedFieldRejectsReadback(string field)
    {
        var (e,t)=await Inputs();var s=Freeze(e,t);var c=s.Cases[0];
        s=field switch
        {
            "input"=>s with{InputHash=new('c',64)},"rules"=>s with{RulesJson="{}"},"scope"=>s with{ScopeJson="{}"},
            "settings"=>s with{SettingsJson="{}"},"status"=>s with{Status="Running"},"run-key"=>s with{RunKey=new('c',64)},
            _=>s with{Cases=[field switch
            {
                "local"=>c with{LocalJson="{}"},"model"=>c with{ModelJson="{}"},"text"=>c with{CurrentText="改寫"},
                "codes"=>c with{FinalCodesJson="[]"},"remarks"=>c with{OptionRemarksJson="[]"},"needs-review"=>c with{NeedsReview=!c.NeedsReview},
                "qc"=>c with{QcRptSeq=999},"case-id"=>c with{CaseId="case_99999"},"case-input"=>c with{InputHash=new('c',64)},
                "decision-status"=>c with{DecisionStatus="pending"},_=>c with{RemarkStatus="pending"}
            },s.Cases[1]]}
        };
        Assert.Throws<InvalidDataException>(()=>LegacyPythonImportSnapshots.Decode(s));
    }
    [Fact]
    public async Task ManifestIdentityIsIndependentOfCurrentTargetState()
    {
        var (e,t)=await Inputs();var before=Freeze(e,t);t=t with{Rows=[t.Rows[0] with{Target=t.Rows[0].Target! with{Active="N"}},t.Rows[1]]};
        var after=Freeze(e,t);Assert.Equal(before.RunKey,after.RunKey);Assert.NotEqual(before.InputHash,after.InputHash);
    }
}
