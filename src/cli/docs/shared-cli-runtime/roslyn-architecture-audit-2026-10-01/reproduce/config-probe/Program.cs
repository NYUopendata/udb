using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;
var oldDirectory=Directory.GetCurrentDirectory();
var oldEnvironment=Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT");
var oldConnection=Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING");
var directory=Path.Combine(Path.GetTempPath(),"ipweb-config-audit",Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(directory);
try {
 File.WriteAllText(Path.Combine(directory,"appsettings.local.json"),"""{"EnvironmentName":"Test","Persistence":{"AllowedTargets":["json","mssql"]}}""");
 Directory.SetCurrentDirectory(directory);
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT","Debug");
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING","Server=sentinel-override");
 var settings=CliSettings.LoadDefault();
 Console.WriteLine(JsonSerializer.Serialize(new { environment=settings.EnvironmentName,mssqlAllowed=settings.IsTargetAllowed(ReportPersistenceTarget.Mssql),connectionEnvironmentOverrideRespected=settings.GetConnectionString("Opendata")=="Server=sentinel-override"}));
} finally {
 Directory.SetCurrentDirectory(oldDirectory);
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT",oldEnvironment);
 Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING",oldConnection);
 Directory.Delete(directory,true);
}
