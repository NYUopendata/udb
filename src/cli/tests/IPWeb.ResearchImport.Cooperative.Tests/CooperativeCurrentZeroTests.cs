using IPWeb.ReportImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Research;
using static IPWeb.ResearchImport.Cooperative.Tests.CooperativeBehaviorTests;
namespace IPWeb.ResearchImport.Cooperative.Tests;
public class CooperativeCurrentZeroTests
{
 [Theory][InlineData("")][InlineData("NULL")][InlineData("bad")][InlineData("999999999999999999999999999999999999")]
 public void Current_hedb_invalid_money_is_zero_with_location(string raw) {
 var source=Cell(4,raw) with {SupplementMissingUniversities=false};var result=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(source));
 Assert.False(result.IsError);Assert.Equal(0,result.Value.Companies[0].FeedbackFund);var warning=Assert.Single(result.Value.Warnings);Assert.Equal("InvalidMoneyZeroed",warning.Code);Assert.Equal(2,warning.SourceRow);Assert.Equal(raw,warning.RawValue);Assert.Equal(Headers[4],warning.Field);
 }
 [Theory][InlineData(false)][InlineData(true)]
 public void Current_reference_uses_unique_non_old_key(bool ambiguous) {
 var schools=new List<SpinOutUniversity>{School(old:true,key:"OLD"),School(key:"NEW")};if(ambiguous)schools.Add(School(key:"OTHER"));
 var result=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Source() with {SupplementMissingUniversities=false,Universities=[..schools]}));
 if(ambiguous){Assert.True(result.IsError);Assert.Contains(result.Errors,x=>x.Code=="UniversityLookupNotUnique");}else{Assert.False(result.IsError);Assert.Equal("NEW",Assert.Single(result.Value.Companies).UniversityKey);}
 }
 [Theory][InlineData("0")][InlineData("7.25")]
 public void Valid_money_control_is_unchanged_and_without_warning(string raw) {
 var result=Rules(Cell(4,raw) with {SupplementMissingUniversities=false});Assert.Equal(decimal.Parse(raw,System.Globalization.CultureInfo.InvariantCulture),result.Companies[0].FeedbackFund);Assert.Empty(result.Warnings);
 }
 [Theory][InlineData("0.001")][InlineData("10000000000000")]
 public void Current_money_precision_rejects_successfully_parsed_out_of_schema_values(string raw) {
 var result=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Cell(4,raw) with {SupplementMissingUniversities=false}));Assert.True(result.IsError);Assert.Contains(result.Errors,x=>x.Code=="MoneyPrecisionExceeded"); }
 [Fact] public void Current_negative_money_is_retained_and_warned() {
 var result=Rules(Cell(4,"-2") with {SupplementMissingUniversities=false});Assert.Equal(-2,result.Companies[0].FeedbackFund);Assert.Equal("NegativeMoney",Assert.Single(result.Warnings).Code); }
 [Theory][InlineData(true)][InlineData(false)] public void Other_profiles_still_reject_invalid_money(bool history) {
 var source=Cell(4,"NULL") with {SupplementMissingUniversities=history,OriginalPath=history?"/高教/history.xlsx":"/技專/current.xlsx"};var result=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(source));Assert.True(result.IsError);Assert.Contains(result.Errors,x=>x.Code=="InvalidMoney"); }
 [Fact] public void Current_without_nonold_school_rejects() {
 var result=new CooperativeApplyBusinessRulesStage(Context(),new()).Execute(new(Source() with {SupplementMissingUniversities=false,Universities=[School(old:true)]}));Assert.True(result.IsError);Assert.Contains(result.Errors,x=>x.Code=="UniversityNotFound"); }
 [Theory][InlineData(false)][InlineData(true)]
 public void Current_zero_warning_survives_commit_failure_and_is_isolated(bool fail) {
 using var first=new CooperativePipelineTests.Fixture();using var second=new CooperativePipelineTests.Fixture();first.Change("E2","NULL");SetCurrent(first);SetCurrent(second);
 var port=new CooperativePipelineTests.Port{Fail=fail};var importer=new CooperativeImporter(new CooperativePipelineTests.Query(),port);
 var outcome=importer.Import(first.Request());Assert.Equal(!fail,outcome.Success);Assert.Equal("InvalidMoneyZeroed",Assert.Single(outcome.Warnings).Code);Assert.Equal("NULL",Assert.Single(port.Plan!.Warnings).RawValue);Assert.Equal(0,port.Plan.Main[0].feedback_fund);
 port.Fail=false;var clean=importer.Import(second.Request());Assert.True(clean.Success);Assert.Empty(clean.Warnings); }
 [Fact] public void Current_json_contains_all_six_zero_warnings_and_no_database_side_effect() {
 using var fixture=new CooperativePipelineTests.Fixture();foreach(var cell in new[]{"D2","E2","F2","G2","H2","I2"})fixture.Change(cell,"NULL");SetCurrent(fixture);
 var outcome=new CooperativeImporter(new CooperativePipelineTests.Query(),new IPWeb.ReportImport.Cli.Infrastructure.Persistence.JsonSpinOutPersistence()).Import(fixture.Request());Assert.True(outcome.Success);Assert.Equal(6,outcome.Warnings.Length);Assert.False(outcome.Persistence!.HasDatabaseSideEffects);
 using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText(fixture.Output));var plan=json.RootElement.GetProperty("writePlan");Assert.Equal(6,plan.GetProperty("Warnings").GetArrayLength());Assert.Equal(0,plan.GetProperty("Main")[0].GetProperty("feedback_fund").GetDecimal()); }
 [Fact] public void Current_warning_survives_later_rules_failure() {
 var source=Cell(3,"NULL");source=source with {SupplementMissingUniversities=false,Rows=[source.Rows[0] with {Cells=source.Rows[0].Cells.SetItem(4,"0.001")}]};var state=new SpinOutWarningState();var result=new CooperativeApplyBusinessRulesStage(Context(),state).Execute(new(source));Assert.True(result.IsError);Assert.Equal("InvalidCountZeroed",Assert.Single(state.Warnings).Code); }
 static void SetCurrent(CooperativePipelineTests.Fixture fixture) {
 var json=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(fixture.Manifest))!;json["configId"]="cooperative-current";File.WriteAllText(fixture.Manifest,json.ToJsonString()); }
}
