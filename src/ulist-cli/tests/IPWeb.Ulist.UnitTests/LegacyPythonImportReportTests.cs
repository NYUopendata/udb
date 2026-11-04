using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using IPWeb.Ulist.TestFixtures;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonImportReportTests : IDisposable
{
    private readonly LegacyPythonReportFixture fixture=new();
    public void Dispose()=>fixture.Dispose();
    private static LegacyPythonTargetSnapshot Targets(LegacyPythonEvidenceReport evidence)
    {
        var rows=evidence.Source!.Cases.Select((c,i)=>
        {
            var s=c.Mapping!;var target=new LegacyPythonTarget(i+1,s.QcKey,s.TeacherKey,s.Year,s.UniversityCode,s.DataSource!,"p115",s.PreviousText,s.CurrentText,"Y","N",s.Provider,s.BatchId);
            return new LegacyPythonTargetObservation(s.QcKey,i+1,target,null,new('a',64));
        }).ToArray();return new(rows,new('b',64));
    }
    [Fact]
    public async Task ReadyReportConservesCountsAndDoesNotExposeOriginalText()
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var r=LegacyPythonImportReports.Build(e,t);
        Assert.Equal(2,r.Eligible);Assert.Equal(0,r.Exceptions);Assert.Equal(2,r.CompletedCases);Assert.Equal(2,r.IncompleteCostCases);
        Assert.Equal(r.Total,r.Eligible+r.Exceptions);Assert.All(r.Rows,x=>Assert.Equal("Ready",x.MappingStatus));
        var json=JsonSerializer.Serialize(r);Assert.DoesNotContain("teacher1",json);Assert.DoesNotContain("量子",json);Assert.DoesNotContain("原研究",json);
        Assert.Equal(r.ReportHash,LegacyPythonImportReports.Build(e,t with{Rows=t.Rows.Reverse().ToArray()}).ReportHash);
    }
    [Theory]
    [InlineData("Stale")][InlineData("MissingQc")][InlineData("IdentityMismatch")][InlineData("UnverifiableSource")]
    public async Task MappingStateAndEligibilityArePreserved(string state)
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var first=t.Rows[0];
        t=t with{Rows=state=="MissingQc"?t.Rows.Skip(1).ToArray():[first with{Target=state switch
        {"Stale"=>first.Target! with{Active="N"},"IdentityMismatch"=>first.Target! with{TeacherKey="other"},_=>first.Target! with{Provider=null}}},t.Rows[1]]};
        var r=LegacyPythonImportReports.Build(e,t);Assert.Equal(state,r.Rows[0].MappingStatus);
        Assert.Equal(state=="Stale"?2:1,r.Eligible);Assert.Equal(state=="Stale"?1:0,r.Stale);
    }
    [Theory]
    [InlineData("TargetSourceIncomplete")][InlineData("TargetSourceAmbiguous")]
    public async Task BrokenCandidateCannotDisappearBeforeAmbiguityCheck(string error)
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var broken=new LegacyPythonTargetObservation("qc1",99,null,error,new('c',64));
        var r=LegacyPythonImportReports.Build(e,t with{Rows=t.Rows.Append(broken).ToArray()});
        Assert.Equal("AmbiguousQc",r.Rows[0].MappingStatus);Assert.Null(r.Rows[0].QcRptSeq);Assert.Equal(1,r.Eligible);
        r=LegacyPythonImportReports.Build(e,t with{Rows=[broken,t.Rows[1]]});Assert.Equal(error,r.Rows[0].MappingStatus);Assert.Equal(99,r.Rows[0].QcRptSeq);
    }
    [Fact]
    public async Task EvidenceFailureDoesNotHideDuplicateTarget()
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var source=e.Source!;
        e=e with{Source=source with{Cases=Array.AsReadOnly(new[]{source.Cases[0],source.Cases[1] with{Mapping=source.Cases[1].Mapping! with{QcKey="qc1"}}})},
            Cases=[e.Cases[0],e.Cases[1] with{Error="MissingDecisionResult"}]};
        var r=LegacyPythonImportReports.Build(e,t);Assert.Equal(0,r.Eligible);Assert.All(r.Rows,x=>Assert.Equal("DuplicateTarget",x.MappingStatus));
    }
    [Fact]
    public async Task SourceIncompleteStillReservesItsKnownQcKey()
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var source=e.Source!;
        var p=System.Text.Json.Nodes.JsonNode.Parse(source.Prepared.GetRawText())!;p["samples"]![1]!["qc_key"]="qc1";
        using var doc=JsonDocument.Parse(p.ToJsonString());
        e=e with{Source=source with{Prepared=doc.RootElement.Clone(),Cases=Array.AsReadOnly(new[]{source.Cases[0],source.Cases[1] with{Mapping=null,Error="SourceIncomplete"}})},
            Cases=[e.Cases[0],e.Cases[1] with{Error="DecisionSourceIncomplete"}]};
        var r=LegacyPythonImportReports.Build(e,t);Assert.Equal(0,r.Eligible);Assert.All(r.Rows,x=>Assert.Equal("DuplicateTarget",x.MappingStatus));
        Assert.Equal(new[]{"qc1"},LegacyPythonImportReports.Keys(e));
    }
    [Theory]
    [InlineData("artifact")][InlineData("candidate")][InlineData("source")]
    public async Task EveryEvidenceSurfaceChangesReportHash(string variant)
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);var before=LegacyPythonImportReports.Build(e,t);
        if(variant=="artifact")e=e with{EvidenceHash=new('c',64)};
        else if(variant=="candidate")t=t with{Rows=[t.Rows[0] with{EvidenceHash=new('d',64)},t.Rows[1]]};
        else {var source=e.Source!;e=e with{Source=source with{Cases=Array.AsReadOnly(new[]{source.Cases[0] with{Mapping=source.Cases[0].Mapping! with{CurrentText="changed"}},source.Cases[1]})}};}
        Assert.NotEqual(before.ReportHash,LegacyPythonImportReports.Build(e,t).ReportHash);
    }
    [Fact]
    public async Task GlobalEvidenceFailureDoesNotRequireDatabaseConnection()
    {
        var file=await fixture.CreateAsync();File.Delete(Path.Combine(fixture.Root,"prepared.json"));
        var r=await new SqlLegacyPythonImportReporter(fixture.Root,"invalid connection").ReportAsync(file.Path,file.Sha256);
        Assert.Equal(2,r.Exceptions);Assert.Equal(0,r.Eligible);Assert.Equal(1,r.MissingFiles);
    }
    [Fact]
    public async Task PendingAndRefusedEvidenceAreNotCountedAsCompleted()
    {
        var e=await fixture.EvidenceAsync();var t=Targets(e);
        e=e with{Cases=[e.Cases[0] with{Aggregate=e.Cases[0].Aggregate! with{Status="pending"}},e.Cases[1] with{Aggregate=e.Cases[1].Aggregate! with{Status="refusal"}}]};
        var r=LegacyPythonImportReports.Build(e,t);Assert.Equal(2,r.Eligible);Assert.Equal(0,r.CompletedCases);
    }
}
