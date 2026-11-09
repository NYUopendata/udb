using System.Security.Cryptography;
using System.Text.Json;

namespace IPWeb.AccountingImport.FunctionalTests;

internal sealed record PlainProvenanceFixture(string Output,string Manifest,string Config,string Original)
{
    public static PlainProvenanceFixture Create(string domain,string[] headers,string[][] rows,string dataSource="HEDB")
    {
        var rawHeaders=headers.Concat(new[]{"保留原件欄"}).ToArray();
        var rawRows=rows.Select((r,i)=>r.Concat(new[]{$"原列額外值{i}"}).ToArray()).ToArray();
        var original=TestWorkbookFactory.CreateWorkbook("original.xlsx","原件",new[]{new[]{"說明"},new[]{"說明2"},rawHeaders}.Concat(rawRows).ToArray());
        var output=TestWorkbookFactory.CreateWorkbook("standard.xlsx","標準",new[]{headers}.Concat(rows).ToArray());
        var config=output+".config.json";var manifest=output+".manifest.json";var report=output+".report.json";
        var mapping=new{id="standard-profile",fileNamePattern=".*",sheetName="原件",sourceHeaders=new[]{rawHeaders},headers,columnMapping=Enumerable.Range(1,headers.Length).ToArray(),target=new{dataSource}};
        File.WriteAllText(config,JsonSerializer.Serialize(new{schema=$"ipweb.{domain}.normalization-config.v1",mappings=new[]{mapping}}));
        var coordinates=new{kind="contiguous",sourceStartRow=4,outputStartRow=2,count=rows.Length};
        File.WriteAllText(report,JsonSerializer.Serialize(new{schema=$"ipweb.{domain}.normalization-validation.v1",success=true,manifestPath=manifest,
            sourcePath=original,sourceSha256=Hash(original),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),configSha256=Hash(config),sourceRowMapping=coordinates,
            columnMappings=headers.Select((header,index)=>new{outputColumn=index+1,outputHeader=header,sourceColumn=index+1,sourceHeader=rawHeaders[index]}),
            sourceDataRows=rawRows.Select((r,i)=>new{sourceRowNumber=i+4,sourceValues=r}),normalizedDataRows=rows.Select((r,i)=>new{outputRowNumber=i+2,sourceRows=new[]{i+4},outputValues=r}),checks=new[]{new{name="verified",passed=true}}}));
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema=$"ipweb.{domain}.normalized-sheet.v1",normalizationSuccess=true,configId=mapping.id,configPath=config,configSha256=Hash(config),configMapping=mapping,
            sourcePath=original,sourceSha256=Hash(original),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),outputSheet="標準",headers,dataRowCount=rows.Length,sourceRowMapping=coordinates,
            validationReportPath=report,validationReportSha256=Hash(report)}));
        return new(output,manifest,config,original);
    }
    private static string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
}
