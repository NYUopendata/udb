using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class SirdAssistancesForStudentCorrectionManifestTests
{
 [Theory]
 [InlineData("source_hash")][InlineData("output_hash")][InlineData("output_path")][InlineData("source_missing")][InlineData("profile")][InlineData("sector")][InlineData("period")][InlineData("source_symlink")][InlineData("output_symlink")][InlineData("manifest_symlink")][InlineData("source_output_same")][InlineData("source_manifest_same")][InlineData("schema")]
 public void Historical_v2_variants_are_rejected_by_fixed_protocol(string change)
 {using var f=new Fixture();f.Alter(change);var ex=Record.Exception(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(f.Request));Assert.IsType<AccountingImportException>(ex);Assert.Contains(((AccountingImportException)ex!).Issues,x=>x.Code=="InvalidNormalizedInput");}
 [Fact] public void Historically_valid_v2_manifest_is_rejected()
 {using var f=new Fixture();var ex=Assert.Throws<AccountingImportException>(()=>new SirdAssistancesForStudentReadSourceStage(new OpenXmlWorksheetReader()).Execute(f.Request));Assert.Contains(ex.Issues,x=>x.Code=="InvalidNormalizedInput");}
 sealed class Fixture:IDisposable
 {
 readonly string dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());string source,output,manifest;readonly Dictionary<string,object> data;
 public SirdAssistancesForStudentImportRequest Request=>new(output,null,"HEDB",SourceProfile:"higher-non-a",SourceManifestPath:manifest);
 public Fixture(){Directory.CreateDirectory(dir);source=Path.Combine(dir,"source.xlsx");output=Path.Combine(dir,"normalized.xlsx");manifest=Path.Combine(dir,"manifest.json");var temp=TestWorkbookFactory.CreateWorkbook("fixture.xlsx","工作表1",[new[]{"學年度","學期","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"},new[]{"113","1","0001","校","B","2","3","4","5","0","0"}]);File.Move(temp,source);Directory.Delete(Path.GetDirectoryName(temp)!);File.Copy(source,output);data=new(){["schema"]="ipweb.school.assistances.source-manifest.v2",["profile"]="higher-non-a",["dataSource"]="HEDB",["sourcePath"]=source,["sourceSha256"]=Hash(source),["outputPath"]=output,["outputSha256"]=Hash(output),["period"]=new{year="113",semester="1"}};Save();}
 static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();void Save()=>File.WriteAllText(manifest,JsonSerializer.Serialize(data));
 public void Alter(string c){switch(c){case "source_hash":data["sourceSha256"]=new string('0',64);break;case "output_hash":data["outputSha256"]=new string('0',64);break;case "output_path":data["outputPath"]=source;break;case "source_missing":data["sourcePath"]=Path.Combine(dir,"missing.xlsx");break;case "profile":data["profile"]="technical-a";break;case "sector":data["dataSource"]="TVEDB";break;case "period":data["period"]=new{year="114",semester="1"};break;case "source_symlink":var link=Path.Combine(dir,"slink.xlsx");File.CreateSymbolicLink(link,source);data["sourcePath"]=link;break;case "output_symlink":var olink=Path.Combine(dir,"olink.xlsx");File.CreateSymbolicLink(olink,output);output=olink;data["outputPath"]=olink;break;case "manifest_symlink":var mlink=Path.Combine(dir,"mlink.json");File.CreateSymbolicLink(mlink,manifest);Save();manifest=mlink;return;case "source_output_same":data["sourcePath"]=output;break;case "source_manifest_same":data["sourcePath"]=manifest;break;case "schema":data["schema"]="legacy";break;}Save();}
 public void Dispose()=>Directory.Delete(dir,true);
 }
}
