using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ReportImport.Cli.Research;

[Stage("Validate")]
public sealed class CooperativeValidateStage(AccountingSeedPipelineContext context) : IValidateStage<SpinOutSource,CooperativeValidated>
{
 public ErrorCollection<CooperativeValidated> Execute(SpinOutSource input)=>AccountingSeedStageExecution.Execute("Validate",Core,input,context,x=>x.Rows.Length,x=>x.Source.Rows.Length);
 private CooperativeValidated Core(SpinOutSource input)
 {
  string[] names=["年度","學校代碼","學校名稱","合作企業新事業部門總數","合作企業新事業部門回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"];
  if(input.Headers.Length!=9||input.Headers.Distinct(StringComparer.Ordinal).Count()!=9||!names.All(input.Headers.Contains))throw new AccountingImportException([new("InvalidHeaders","Nine unique declared headers required.",null,null)]);
  if(Path.GetFileName(input.OriginalPath).Contains("衍生企業",StringComparison.Ordinal))throw new AccountingImportException([new("UnsupportedCategory","研7原檔名不能含衍生企業，以免改變legacy補零類別。",null,null)]);
  foreach(var row in input.Rows)
  {
   if(row.Cells.Length!=9)throw new AccountingImportException([new("InvalidRowWidth","Expected nine cells.",row.RowNumber,null)]);
  }
  return new(input);
 }
}
[Stage("ApplyBusinessRules")]
public sealed class CooperativeApplyBusinessRulesStage(AccountingSeedPipelineContext context,SpinOutWarningState warnings) : IApplyBusinessRulesStage<CooperativeValidated,CooperativeRuled>
{
 public ErrorCollection<CooperativeRuled> Execute(CooperativeValidated input)=>AccountingSeedStageExecution.Execute("ApplyBusinessRules",Core,input,context,x=>x.Source.Rows.Length,x=>x.Companies.Length);
 private CooperativeRuled Core(CooperativeValidated input)
 {
  var source=input.Source;var positions=source.Headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i,StringComparer.Ordinal);
  var companies=ImmutableArray.CreateBuilder<CooperativeCompany>();var notes=ImmutableArray.CreateBuilder<SpinOutWarning>();
  var origin="MOE";
  foreach(var pair in new[]{("教.*育.*部","MOE"),("高.*教","HEDB"),("技.*專","TVEDB"),("統.*計.*處","STAT"),("會.*計.*處","ACCOUNTING")})
   if(Regex.IsMatch(source.OriginalPath,pair.Item1))origin=pair.Item2;
  foreach(var row in source.Rows)
  {
   string Cell(string name)=>row.Cells[positions[name]].Trim();
   var code=Cell("學校代碼").PadLeft(4,'0');
   if(!Regex.IsMatch(Cell("年度"),@"^\d+$")||!int.TryParse(Cell("年度"),NumberStyles.None,CultureInfo.InvariantCulture,out var year))throw new AccountingImportException([new("InvalidYear","年度必須為非負Int32數字。",row.RowNumber,"年度")]);
   var candidates=source.Universities.Where(x=>x.UniversityId==code);
   if(!source.SupplementMissingUniversities && origin=="HEDB")
   {
    candidates=candidates.Where(x=>!x.IsOld && !string.IsNullOrEmpty(x.UniversityKey)).GroupBy(x=>x.UniversityKey,StringComparer.Ordinal).Select(x=>x.First()).ToArray();
    if(candidates.Count()>1)throw new AccountingImportException([new("UniversityLookupNotUnique",$"學校 {code} 有多個非舊制有效key。",row.RowNumber,"學校代碼")]);
   }
   var school=candidates.FirstOrDefault();
   if(school is null||string.IsNullOrEmpty(school.UniversityKey))throw new AccountingImportException([new("UniversityNotFound",$"學校 {code} 找不到active來源key。",row.RowNumber,"學校代碼")]);
   void Warn(string type,string field,string raw)
   {notes.Add(new(type,"保留舊流程數值語意。",row.RowNumber,year,code,field,raw) { OriginalCells = row.Cells, OriginalSourcePath = source.OriginalPath, OriginalSourceSheet = row.OriginalSourceSheet, OriginalSourceRowNumber = row.RowNumber, OriginalSourceCells = row.OriginalSourceCells.IsEmpty ? row.Cells : row.OriginalSourceCells });warnings.Capture(notes.ToImmutable());}
   int Count(string field)
   {var raw=Cell(field);if(!int.TryParse(raw,NumberStyles.Integer,CultureInfo.InvariantCulture,out var value))Warn("InvalidCountZeroed",field,raw);else if(value<0)Warn("NegativeCount",field,raw);return value;}
   decimal Money(string field)
   {
    var raw=Cell(field);
    if(!decimal.TryParse(raw,NumberStyles.AllowParentheses|NumberStyles.AllowThousands|NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var value))
    {
     if(!source.SupplementMissingUniversities && (origin=="HEDB" || (origin=="TVEDB" && raw=="--"))) { Warn("InvalidMoneyZeroed",field,raw);return 0m; }
     throw new AccountingImportException([new("InvalidMoney","金額格式無法轉為decimal。",row.RowNumber,field)]);
    }
    if((source.SupplementMissingUniversities || origin!="HEDB") && !Regex.IsMatch(raw,@"^-?[0-9]+([.,][0-9]+)?$"))throw new AccountingImportException([new("InvalidMoney","金額格式無法轉為decimal。",row.RowNumber,field)]);
    if(value<0)Warn("NegativeMoney",field,raw);
    if(value>9999999999999.99m||value< -9999999999999.99m||decimal.Round(value,2)!=value)throw new AccountingImportException([new("MoneyPrecisionExceeded","金額無法精確表示為decimal(15,2)，不進行捨入。",row.RowNumber,field)]);
    return value;
   }
   var count=Count("合作企業新事業部門總數");var feedback=Money("合作企業新事業部門回饋學校之總金額");
   companies.Add(new(row.RowNumber,year,school.UniversityId,school.UniversityKey,count,feedback,[Count("專任教師兼職"),Count("專任教師借調"),Count("在學學生"),Count("畢業學生")],false));
  }
  foreach(var school in source.Universities.Where(_ => source.SupplementMissingUniversities))
  {
   var eligible=origin=="HEDB"?school.EducationSystem!="技專校院":school.EducationSystem=="技專校院";
   if(!eligible||companies.Any(x=>x.UniversityId==school.UniversityId))continue;
   // Legacy re-resolves the ID through Find(false), even if the cohort row was a later join match.
   var first=source.Universities.First(x=>x.UniversityId==school.UniversityId);
   if(string.IsNullOrEmpty(first.UniversityKey))throw new AccountingImportException([new("UniversityNotFound",$"補零學校 {school.UniversityId} 無來源key。",null,"學校代碼")]);
   companies.Add(new(0,113,first.UniversityId,first.UniversityKey,0,0m,[0,0,0,0],true));
  }
  return new(origin,companies.ToImmutable(),notes.ToImmutable(),source.OriginalPath);
 }
}
[Stage("ShapeTarget")]
public sealed class CooperativeShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<CooperativeRuled,CooperativeShaped>
{
 public ErrorCollection<CooperativeShaped> Execute(CooperativeRuled input)=>AccountingSeedStageExecution.Execute("ShapeTarget",Core,input,context,x=>x.Companies.Length,x=>x.Main.Length+x.Employees.Length);
 private CooperativeShaped Core(CooperativeRuled input)
 {
  var main=ImmutableArray.CreateBuilder<CooperativeMainRow>();var employees=ImmutableArray.CreateBuilder<SpinOutEmployeeRow>();string[] kinds=["part-time","secondment","undergraduate","graduate"];
  foreach(var c in input.Companies){var id=$"{c.Year}-MOE-r6-{c.UniversityId}-2";main.Add(new(id,c.Year,input.DataSource,c.UniversityKey,c.Count,c.FeedbackFund));for(var i=0;i<4;i++)employees.Add(new(id,kinds[i],c.EmployeeCounts[i]));}
  return new(main.ToImmutable(),employees.ToImmutable(),input.Warnings,input.OriginalPath);
 }
}
[Stage("PrepareWrite",StageBoundary.Effect)]
public sealed class CooperativePrepareWriteStage(AccountingSeedPipelineContext context,Func<DateTime> clock) : IPrepareWriteStage<CooperativeShaped,SpinOutWritePlan>
{
 public ErrorCollection<SpinOutWritePlan> Execute(CooperativeShaped input)=>AccountingSeedStageExecution.Execute("PrepareWrite",Core,input,context,x=>x.Main.Length+x.Employees.Length,x=>x.Main.Length+x.Employees.Length);
 private SpinOutWritePlan Core(CooperativeShaped input)
 {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  void Check(string value,int max,string field){try{if(encoding.GetByteCount(value)>max)throw new AccountingImportException([new("TextCapacityExceeded","Value exceeds SQL varchar capacity.",null,field)]);}catch(EncoderFallbackException){throw new AccountingImportException([new("UnrepresentableText","Value cannot be encoded in CP950.",null,field)]);}}
  var time=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);var main=ImmutableArray.CreateBuilder<SpinOutMainDataModel>();var employees=ImmutableArray.CreateBuilder<SpinOutEmployeeDataModel>();
  foreach(var r in input.Main){Check(r.Id,20,"id");Check(r.DataSource,12,"data_source");Check(r.UniversityKey,12,"university_key");foreach(var v in new[]{r.FeedbackFund})if(v>9999999999999.99m||v< -9999999999999.99m||decimal.Round(v,2)!=v)throw new AccountingImportException([new("MoneyPrecisionExceeded","Exact decimal(15,2) required.",null,null)]);main.Add(new(0,1,r.Year,r.Id,r.DataSource,r.UniversityKey,2,r.Count,0m,r.FeedbackFund,"N",time,"Robot",1));}
  foreach(var r in input.Employees){Check(r.InfoId,25,"info_id");Check(r.Employees,15,"employees");employees.Add(new(0,1,r.InfoId,r.Employees,r.Count,"N",time,"Robot",1));}
  return new(context.Request.Target==ReportPersistenceTarget.Json,main.ToImmutable(),employees.ToImmutable(),input.Warnings,input.OriginalPath);
 }
}
