using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;
var results = new List<object>();
var path=IPWeb.AccountingImport.IntegrationTests.TestWorkbookFactory.CreateWorkbook(
 new IReadOnlyList<string>[] {
  new string[] {"學年度","學期","學校代碼","科系代碼","科系名稱","日夜別","等級別","男","女"},
  new string[] {"114","1","0001","01111001","教育學系","D","B","10","12"}
 }, "學1-1", "統計處學生類學1-1.xlsx");
try {
 var importer=StatStudentStatisticsImporter.CreateDefault(new RejectStudentPersistence(),new FailingUniversityResolver(),new FixedPeriodResolver());
 var outcome=importer.Import(new(path,"學1-1",true,"json"));
 results.Add(new {probe="student-university-error-mapping",success=outcome.Success,issues=outcome.Issues});
} finally {Directory.Delete(Path.GetDirectoryName(path)!,true);}

try {
 var importer=StatForeignStudentStatisticsImporter.CreateDefault(new RejectForeignPersistence(),new FixedUniversityResolver(),new FixedForeignMasterResolver());
 var outcome=importer.Import(new(Path.Combine(Path.GetTempPath(),$"ipweb-absent-{Guid.NewGuid():N}.xlsx"),null,true,"json"));
 results.Add(new {probe="foreign-missing-file", success=outcome.Success, exception=(string?)null});
} catch(Exception ex) { results.Add(new {probe="foreign-missing-file", exception=ex.GetType().Name, message=ex.Message}); }
var foreignPath=IPWeb.AccountingImport.IntegrationTests.TestWorkbookFactory.CreateWorkbook(
 new IReadOnlyList<string>[] {
  new string[] {"學年度","學校代碼","科系代碼","科系名稱","日夜別","等級別","國別代碼","合計","合計男","合計女","外國學生","外國學生男","外國學生女","僑生","僑生男","僑生女","港澳生","港澳生男","港澳生女","大陸地區來臺學位生","大陸地區來臺學位生男","大陸地區來臺學位生女"},
  new string[] {"114","0001","01111001","教育學系","D","B","392","10","4","6","4","1","3","2","1","1","1","1","0","3","1","2"}
 },"學3-5","統計處學生類學3-5.xlsx");
try {
 var importer=StatForeignStudentStatisticsImporter.CreateDefault(new RejectForeignPersistence(),new FixedUniversityResolver(),new FixedForeignMasterResolver());
 var outcome=importer.Import(new(foreignPath,"學3-5",true,"json"));
 results.Add(new {probe="foreign-persistence-failure",success=outcome.Success});
} catch(Exception ex) { results.Add(new {probe="foreign-persistence-failure",exception=ex.GetType().Name,message=ex.Message}); }
finally {Directory.Delete(Path.GetDirectoryName(foreignPath)!,true);}
var oldDirectory=Directory.GetCurrentDirectory();
var settingsDir=Path.Combine(Path.GetTempPath(),"ipweb-audit-settings",Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(settingsDir);
File.WriteAllText(Path.Combine(settingsDir,"appsettings.local.json"),"""{"EnvironmentName":"Test","Persistence":{"AllowedTargets":["json","mssql"]}}""");
Directory.SetCurrentDirectory(settingsDir);
var oldEnvironment=Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT");
var oldConnection=Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING");
try {
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT","Debug");
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING","Server=sentinel-override");
 var settings=CliSettings.LoadDefault();
 results.Add(new {probe="debug-write-policy", environment=settings.EnvironmentName, mssqlAllowed=settings.IsTargetAllowed(ReportPersistenceTarget.Mssql)});
 results.Add(new {probe="connection-env-override", respected=settings.GetConnectionString("Opendata")=="Server=sentinel-override"});
} finally {
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT",oldEnvironment);
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING",oldConnection);
 Directory.SetCurrentDirectory(oldDirectory);
 Directory.Delete(settingsDir,true);
}
Console.WriteLine(JsonSerializer.Serialize(results,new JsonSerializerOptions {WriteIndented=true}));

sealed class FailingUniversityResolver : IPWeb.AccountingImport.Cli.Accounting.IUniversityKeyResolver {
 public string Mode => "Legacy";
 public string Resolve(string universityId,int sourceRowNumber) => throw new IPWeb.AccountingImport.Cli.Accounting.AccountingImportException([new("UniversityLookupUnavailable","Sentinel lookup failure",sourceRowNumber,"UniversityId")]);
}

sealed class FixedPeriodResolver : IStatStudentStatisticsPeriodKeyResolver { public string Resolve(string year,string semester,int row) => "PERIOD"; }
sealed class RejectStudentPersistence : IStatStudentStatisticsPersistence { public StatStudentStatisticsPersistenceResult Commit(StatStudentStatisticsWritePlan plan,StatStudentStatisticsImportRequest request) => throw new InvalidOperationException("Unexpected persistence invocation"); }

sealed class FixedUniversityResolver : IPWeb.AccountingImport.Cli.Accounting.IUniversityKeyResolver { public string Mode => "Legacy"; public string Resolve(string id,int row) => "UNIVERSITY"; }
sealed class FixedForeignMasterResolver : IStatForeignStudentStatisticsRptMstKeyResolver { public string Resolve(string year,string semester,int row) => "MASTER"; }
sealed class RejectForeignPersistence : IStatForeignStudentStatisticsPersistence { public StatForeignStudentStatisticsPersistenceResult Commit(StatForeignStudentStatisticsWritePlan plan,StatForeignStudentStatisticsImportRequest request) => throw new IOException("Sentinel write failure"); }
