using System.Diagnostics;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.FunctionalTests;

internal static class TeacherTeachingRatioTestNormalizer
{
    public static TeacherTeachingRatioImportRequest Normalize(string source,string sheet,bool course)
    {
        var root=new DirectoryInfo(AppContext.BaseDirectory);while(root is not null&&!File.Exists(Path.Combine(root.FullName,"src/cli/tools/excel/normalize_excel.py")))root=root.Parent;
        Assert.NotNull(root);
        using var doc=SpreadsheetDocument.Open(source,false);var rows=doc.WorkbookPart!.WorksheetParts.Single().Worksheet.Descendants<Row>().Select(r=>r.Elements<Cell>().Select(c=>c.InlineString?.InnerText??c.CellValue?.InnerText??"").ToArray()).ToArray();
        var width=course?12:9;var headers=course?rows.Skip(1).Take(3).ToArray():rows.Take(1).ToArray();
        var directory=Path.Combine(Path.GetTempPath(),"s17-python-fixture-"+Guid.NewGuid());Directory.CreateDirectory(directory);var config=Path.Combine(directory,"config.json");
        File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{new{id=course?"school17-technical-raw":"school17-higher-113-2",fileNamePattern=".*",sheetName=sheet,sourceHeaders=headers,headers=TeacherTeachingRatioHeaderMapBuilder.LegacyHeaders,stopBefore=Array.Empty<string>(),target=new{table="SIRD_REGULAR_ADJUNCT_TEACHER_RATIO"},projection=new{ledgerPolicy="all-physical-cells-v1",sourceColumns=Enumerable.Range(1,width).ToArray(),outputColumns=course?new[]{1,2,5,7,8,9,10,11,12}:Enumerable.Range(1,9).ToArray(),requiredNumericColumns=Enumerable.Range(course?7:4,6).ToArray(),expectedPeriods=new[]{new[]{rows[^1][0],rows[^1][1]}},formulaPolicy="cached-value-required",ratioChecks=Array.Empty<object>(),rowExclusions=Array.Empty<object>()}}}}));
        var start=new ProcessStartInfo("python3"){RedirectStandardOutput=true,RedirectStandardError=true};foreach(var arg in new[]{Path.Combine(root!.FullName,"src/cli/tools/excel/normalize_excel.py"),"--source",source,"--config",config,"--out",directory})start.ArgumentList.Add(arg);
        using var process=Process.Start(start)!;var output=process.StandardOutput.ReadToEnd();var error=process.StandardError.ReadToEnd();process.WaitForExit();Assert.True(process.ExitCode==0,output+error);using var batch=JsonDocument.Parse(output);var manifest=batch.RootElement.GetProperty("succeeded")[0].GetProperty("manifestPath").GetString()!;using var m=JsonDocument.Parse(File.ReadAllText(manifest));
        return new(m.RootElement.GetProperty("outputPath").GetString()!,null,true,"json",SourceManifestPath:manifest);
    }
}
