using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonMappingTests
{
    private static readonly string Manifest=new('a',64),Rules=new('b',64);
    private static LegacyPythonCase Source(string id="case_00001",string key="qc1")
        =>new(id,key,"teacher1",115,"1001","舊專長","新專長","SYS_B_TEACHER",Provider:"HEDB",BatchId:"batch1");
    private static LegacyPythonTarget Target(int seq=1,string key="qc1")
        =>new(seq,key,"teacher1",115,"1001","SYS_B_TEACHER","period115","舊專長","新專長","Y","N","HEDB","batch1");
    private static LegacyPythonMappingReport Report(LegacyPythonCase source,params LegacyPythonTarget[] targets)
        =>LegacyPythonMapping.Report(Manifest,Rules,[source],targets);
    [Fact]
    public void UniqueQcMapsWithoutUsingTeacherAsCaseIdentity()
    {
        var report=Report(Source(),Target(),Target(2,"other-qc"));
        Assert.Equal(LegacyPythonMappingStatus.Ready,Assert.Single(report.Rows).Status);
        Assert.Equal(1,report.Rows[0].QcRptSeq);Assert.Equal(1,report.Eligible);Assert.Equal(0,report.Exceptions);
    }
    [Fact]
    public void SameTeacherNeverSubstitutesForMissingQc()
    {
        var row=Assert.Single(Report(Source(),Target(2,"different-qc")).Rows);
        Assert.Equal(LegacyPythonMappingStatus.MissingQc,row.Status);Assert.Null(row.QcRptSeq);
    }
    [Fact]
    public void AmbiguousQcCannotBeNarrowedByTeacherOrOriginalText()
    {
        var row=Assert.Single(Report(Source(),Target(),Target(2) with{TeacherKey="different",CurrentText="不同"}).Rows);
        Assert.Equal(LegacyPythonMappingStatus.AmbiguousQc,row.Status);Assert.Null(row.QcRptSeq);
    }
    [Theory]
    [InlineData("teacher")][InlineData("year")][InlineData("university")][InlineData("table")]
    [InlineData("period")][InlineData("provider")][InlineData("batch")][InlineData("row")]
    public void IdentityMismatchIsAnException(string field)
    {
        var source=Source() with{PeriodKey="period115",SourceRowId="row1"};var target=Target() with{SourceRowId="row1"};
        target=field switch{
            "teacher"=>target with{TeacherKey="other"},"year"=>target with{Year=114},
            "university"=>target with{UniversityCode="1002"},"table"=>target with{DataSource="SYS_B_TEACHER_WRONG"},
            "period"=>target with{PeriodKey="period114"},"provider"=>target with{Provider="TVEDB"},
            "batch"=>target with{BatchId="batch2"},_=>target with{SourceRowId="row2"}};
        var report=Report(source,target);Assert.Equal(LegacyPythonMappingStatus.IdentityMismatch,report.Rows[0].Status);
        Assert.Equal(0,report.Eligible);Assert.Equal(1,report.Exceptions);
    }
    [Theory]
    [InlineData("provider")][InlineData("batch")][InlineData("row")]
    public void KnownLegacySourceCannotBeGuessedWhenCurrentLinkIsNull(string field)
    {
        var source=Source() with{SourceRowId="row1"};var target=Target() with{SourceRowId="row1"};
        target=field switch{"provider"=>target with{Provider=null},"batch"=>target with{BatchId=null},_=>target with{SourceRowId=null}};
        Assert.Equal(LegacyPythonMappingStatus.UnverifiableSource,Report(source,target).Rows[0].Status);
    }
    [Fact]
    public void OperationSnapshotWithoutBatchCanUseItsUniqueQcAndPeriod()
    {
        var source=Source() with{Provider=null,BatchId=null,PeriodKey="period115",SourceRowId="row1"};
        Assert.Equal(LegacyPythonMappingStatus.Ready,Report(source,Target() with{SourceRowId="row1"}).Rows[0].Status);
    }
    [Theory]
    [InlineData("previous")][InlineData("current")][InlineData("active")][InlineData("checked")]
    public void ChangedTextOrManualStateIsRetainedAsStale(string field)
    {
        var target=field switch{"previous"=>Target() with{PreviousText="舊專長 "},"current"=>Target() with{CurrentText="新專長 "},
            "active"=>Target() with{Active="N"},_=>Target() with{CheckStatus="Y"}};
        var report=Report(Source(),target);Assert.Equal(LegacyPythonMappingStatus.Stale,report.Rows[0].Status);
        Assert.Equal(1,report.Eligible);Assert.Equal(1,report.Stale);Assert.Equal(0,report.Exceptions);
    }
    [Fact]
    public void TwoLegacyCasesCannotSilentlyOverwriteOneTarget()
    {
        var report=LegacyPythonMapping.Report(Manifest,Rules,[Source(),Source("case_00002")],[Target()]);
        Assert.All(report.Rows,row=>Assert.Equal(LegacyPythonMappingStatus.DuplicateTarget,row.Status));
        Assert.Equal(2,report.Exceptions);Assert.Equal(0,report.Eligible);
    }
    [Fact]
    public void DuplicateClaimRemainsAnExceptionEvenIfOneClaimHasWrongIdentity()
    {
        var report=LegacyPythonMapping.Report(Manifest,Rules,[Source(),Source("case_00002") with{TeacherKey="other"}],[Target()]);
        Assert.All(report.Rows,row=>Assert.Equal(LegacyPythonMappingStatus.DuplicateTarget,row.Status));
    }
    [Fact]
    public void MixedReportConservesTotalAndDoesNotExposeOriginalText()
    {
        var report=LegacyPythonMapping.Report(Manifest,Rules,[Source(),Source("case_00002","qc2"),Source("case_00003","missing")],
            [Target(),Target(2,"qc2") with{CurrentText="changed"}]);
        Assert.Equal(3,report.Total);Assert.Equal(2,report.Eligible);Assert.Equal(1,report.Stale);Assert.Equal(1,report.Exceptions);
        Assert.Equal(report.Total,report.Eligible+report.Exceptions);
        var json=ReviewPreparation.CanonicalJson(report);Assert.DoesNotContain("teacher1",json);Assert.DoesNotContain("舊專長",json);
    }
    [Fact]
    public void ReportHashBindsManifestRulesSourceAndCurrentTargetButNotEnumerationOrder()
    {
        var cases=new[]{Source(),Source("case_00002","qc2")};var targets=new[]{Target(),Target(2,"qc2")};
        var original=LegacyPythonMapping.Report(Manifest,Rules,cases,targets);
        Assert.Equal(original.ReportHash,LegacyPythonMapping.Report(Manifest,Rules,cases.Reverse(),targets.Reverse()).ReportHash);
        Assert.NotEqual(original.ReportHash,LegacyPythonMapping.Report(new string('c',64),Rules,cases,targets).ReportHash);
        Assert.NotEqual(original.ReportHash,LegacyPythonMapping.Report(Manifest,new string('c',64),cases,targets).ReportHash);
        Assert.NotEqual(original.ReportHash,LegacyPythonMapping.Report(Manifest,Rules,[cases[0] with{CurrentText="新專長 "},cases[1]],targets).ReportHash);
        Assert.NotEqual(original.ReportHash,LegacyPythonMapping.Report(Manifest,Rules,cases,[targets[0] with{CheckStatus="Y"},targets[1]]).ReportHash);
    }
    [Fact]
    public void AmbiguousCandidateChangeInvalidatesReportHash()
    {
        var report=Report(Source(),Target(),Target(2));
        Assert.NotEqual(report.ReportHash,Report(Source(),Target(),Target(2) with{CurrentText="changed"}).ReportHash);
    }
    [Fact]
    public void MissingLegacyMetadataStaysNullAndFullTextIsHashedWithoutTrimming()
    {
        var source=Source() with{Provider=null,BatchId=null,CurrentText=new string('文',201)};
        var report=Report(source,Target() with{CurrentText=source.CurrentText});
        Assert.Equal(LegacyPythonMappingStatus.Ready,report.Rows[0].Status);
        Assert.Equal(ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(source)),report.Rows[0].SourceHash);
        Assert.Null(source.BatchId);Assert.Equal(201,source.CurrentText.Length);
    }
    [Theory]
    [InlineData("hash")][InlineData("duplicate-case")][InlineData("duplicate-target")][InlineData("case-id")][InlineData("qc-key")][InlineData("source-table")]
    public void InvalidInputCannotProduceAnApprovalHash(string variant)
    {
        var source=Source();var target=Target();var manifest=Manifest;
        if(variant=="hash")manifest="invalid";
        if(variant=="case-id")source=source with{CaseId=""};
        if(variant=="qc-key")source=source with{QcKey=""};
        if(variant=="source-table")source=source with{DataSource="unexpected"};
        Assert.Throws<ArgumentException>(()=>LegacyPythonMapping.Report(manifest,Rules,
            variant=="duplicate-case"?[source,source]:[source],variant=="duplicate-target"?[target,target]:[target]));
    }
}
