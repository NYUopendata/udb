using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using IPWeb.Ulist.TestFixtures;
using DocumentFormat.OpenXml.Packaging;
namespace IPWeb.Ulist.UnitTests;
public sealed class LegacyPythonPresentationTests : IDisposable
{
    private readonly LegacyPythonReportFixture fixture=new();
    public void Dispose()=>fixture.Dispose();
    private async Task<StoredLegacyPythonImport> Run(bool noRemarks=false,bool stale=false)
    {
        var e=await fixture.EvidenceAsync();
        if(noRemarks)e=e with{RemarkSettings=null,Cases=e.Cases.Select(c=>c with{Remarks=[],Aggregate=null,NativeRemarks=[]}).ToArray()};
        var targets=new LegacyPythonTargetSnapshot(e.Source!.Cases.Select((c,i)=>
        {
            var s=c.Mapping!;return new LegacyPythonTargetObservation(s.QcKey,i+1,new(i+1,s.QcKey,s.TeacherKey,s.Year,s.UniversityCode,s.DataSource!,"p115",
                s.PreviousText,stale?"現況":s.CurrentText,"Y","N",s.Provider,s.BatchId),null,new('a',64));
        }).ToArray(),new('b',64));
        var snapshot=LegacyPythonImportSnapshots.Freeze(e,targets,LegacyPythonImportReports.Build(e,targets).ReportHash);
        return new(Guid.NewGuid(),snapshot,snapshot.Cases.Select((c,i)=>new StoredReviewCase(i+1,c.QcRptSeq,c.DecisionStatus,c.RemarkStatus,new byte[8])).ToArray());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task SummaryPreservesUnknownHistoricalAttemptsAndSettings(bool noRemarks)
    {
        var run=await Run(noRemarks);var summary=LegacyPythonReviewPresentation.Summary(run);
        Assert.Equal(2,summary.Cases);Assert.Equal(2,summary.ManifestCases);Assert.Null(summary.Attempts);Assert.Null(summary.EstimatedCost);
        Assert.Empty(summary.KnownCosts);Assert.Equal(2,summary.UnknownCostCases);Assert.Equal("Incomplete",summary.CostStatus);
        Assert.Equal(noRemarks?0:2,summary.CompletedCases);Assert.Equal(noRemarks?(int?)null:3,summary.RemarkJobs);
        Assert.Equal(noRemarks?2:5,summary.SuccessfulJobs);Assert.Equal(noRemarks,summary.Settings.Remarks is null);
        var text=JsonSerializer.Serialize(summary);Assert.DoesNotContain("teacher1",text);Assert.DoesNotContain("量子",text);
    }
    [Fact]
    public async Task LegacyWorkbookUsesNativeNamesAndPreservesLongRemark()
    {
        var run=await Run();using var stream=new MemoryStream();new ReviewWorkbook().Build(stream,run);
        stream.Position=0;using var workbook=SpreadsheetDocument.Open(stream,false);
        var parts=workbook.WorkbookPart!.WorksheetParts.ToArray();Assert.Equal(4,parts.Length);
        var text=string.Join("",parts.Select(p=>p.Worksheet!.InnerText));Assert.Contains("合成姓名",text);Assert.Contains("量子",text);
        Assert.Contains(LegacyPythonImportSnapshots.Decode(run.Snapshot).Models[0].Evidence.Remarks[0].Result!.Note,text);
        Assert.Contains("Incomplete",text);Assert.Contains("歷史",text);
        Assert.All(parts,p=>Assert.Empty(p.Worksheet!.Descendants<DocumentFormat.OpenXml.Spreadsheet.CellFormula>()));
    }
    [Fact]
    public async Task StalePresentationPreservesOriginalTextAndMarksReview()
    {
        var run=await Run(stale:true);var data=LegacyPythonReviewPresentation.Workbook(run);
        Assert.All(data.Cases,c=>{Assert.True(c.Row.NeedsReview);Assert.Contains("過期",c.Row.Values[18]);Assert.DoesNotContain("現況",c.Row.Values[7]);});
    }
}
