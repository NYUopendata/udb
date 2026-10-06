using System.Reflection;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.School;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class TeacherTeachingRatioExcludedLedgerTests
{
    [Theory]
    [InlineData("excluded-value")]
    [InlineData("physical-value")]
    public void Excluded_original_values_must_bind_complete_physical_cells(string mode)
    {
        using var f=new TeacherTeachingRatioNormalizedTests.Fixture();
        var data=(JsonObject)typeof(TeacherTeachingRatioNormalizedTests.Fixture).GetField("data",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(f)!;
        if(mode=="excluded-value")data["excludedRows"]![0]!["sourceValues"]![5]="tampered";
        else data["sourceWorksheetLedger"]!["physicalRows"]![4]!["cells"]![5]!["rawValue"]="tampered";
        typeof(TeacherTeachingRatioNormalizedTests.Fixture).GetMethod("Write",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(f,null);
        var error=Assert.Throws<SchoolImportException>(()=>new TeacherTeachingRatioWorksheetReader().Read(f.Request()));
        Assert.Contains(error.Issues,i=>i.Code=="InvalidSourceManifest");
    }
}
