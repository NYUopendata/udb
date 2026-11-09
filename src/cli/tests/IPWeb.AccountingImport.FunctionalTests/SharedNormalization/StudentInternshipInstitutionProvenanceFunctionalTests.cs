using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed partial class StudentInternshipInstitutionDetailFunctionalTests
{
    [Fact]
    public void Provenance_accepts_original_23_columns_starting_row_five_and_preserves_original_diagnostic()
    {
        var request = OriginalFixture();
        var outcome = Import(request, new Persistence());
        Assert.True(outcome.Success, string.Join(";", outcome.Issues.Select(issue => issue.Message)));
        Assert.Equal(1, outcome.DiagnosticCount);
        using var artifact = JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        var warning = Assert.Single(artifact.RootElement.GetProperty("rows").EnumerateArray());
        Assert.Equal(5, warning.GetProperty("originalSourceRowNumber").GetInt32());
        Assert.Equal(23, warning.GetProperty("originalSourceCells").GetArrayLength());
        Assert.Equal("原未選欄", warning.GetProperty("originalSourceCells")[22].GetString());
    }

    [Fact]
    public void Provenance_rejects_tampered_bound_report_instead_of_legacy_fallback()
    {
        var request = Fixture([Row("0", "1")]);
        var manifest = JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        var report = request.FilePath + ".report.json";
        File.WriteAllText(report, "{}");
        manifest["validationReportPath"] = report;
        manifest["validationReportSha256"] = new string('0',64);
        File.WriteAllText(request.SourceManifestPath!,manifest.ToJsonString());
        var outcome = Import(request, new Persistence());
        Assert.False(outcome.Success);
    }

    [Fact]
    public void Provenance_current_teacher_reads_projected_original_through_shared_boundary()
    {
        var request = OriginalFixture();
        RebindDomain(request, "teacher", "test");
        var book = IPWeb.ReportImport.Cli.CommandLine.CurrentTeacherImportCommand.ReadVerified(
            request.FilePath, request.SourceManifestPath!, request.ConfigPath!, Headers);
        Assert.Single(book.Rows);
        Assert.Equal(" 系所 ", book.Rows[0].Cells[3]);
    }

    [Fact]
    public void Provenance_current_research_reaches_validate_after_projected_original_read()
    {
        var request = OriginalFixture();
        RebindDomain(request, "research", "spin-out-current");
        var importer = new IPWeb.ReportImport.Cli.Research.SpinOutImporter(new EmptySpinOutSchools(), new IPWeb.ReportImport.Cli.Infrastructure.Persistence.JsonSpinOutPersistence());
        var outcome = importer.Import(new(request.FilePath, "標準", true, "json", request.SourceManifestPath,
            IPWeb.AccountingImport.Contracts.Accounting.ReportPersistenceTarget.Json, request.FilePath + ".preview.json"));
        Assert.Contains(outcome.StageTraces, trace => trace.Stage == "ReadSource");
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidHeaders"); // fixture deliberately uses student headers; business profile remains strict
    }

    private sealed class EmptySpinOutSchools : IPWeb.ReportImport.Cli.Queries.ISpinOutUniversityQueryService
    {
        public System.Collections.Immutable.ImmutableArray<IPWeb.AccountingImport.Contracts.Research.SpinOutUniversity> LoadSnapshot() => [];
    }

    private static void RebindDomain(StudentInternshipInstitutionImportRequest request, string domain, string id)
    {
        var c=JsonNode.Parse(File.ReadAllText(request.ConfigPath!))!;
        c["schema"]=$"ipweb.{domain}.normalization-config.v1";c["mappings"]![0]!["id"]=id;
        File.WriteAllText(request.ConfigPath!,c.ToJsonString());
        var m=JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        m["schema"]=$"ipweb.{domain}.normalized-sheet.v1";m["configId"]=id;
        m["configPath"]=request.ConfigPath;m["configSha256"]=Hash(request.ConfigPath!);
        var report=m["validationReportPath"]!.GetValue<string>();
        var r=JsonNode.Parse(File.ReadAllText(report))!;
        r["schema"]=$"ipweb.{domain}.normalization-validation.v1";r["configSha256"]=Hash(request.ConfigPath!);
        File.WriteAllText(report,r.ToJsonString());m["validationReportSha256"]=Hash(report);
        File.WriteAllText(request.SourceManifestPath!,m.ToJsonString());
    }

    [Theory]
    [InlineData("valid")]
    [InlineData("convertedHash")]
    [InlineData("conversionBinding")]
    public void Provenance_bound_xls_conversion_uses_verified_converted_workbook_and_original_source_identity(string scenario)
    {
        var request = OriginalFixture();
        var m=JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        var source=m["sourcePath"]!.GetValue<string>();
        var converted=source+".converted.xlsx";File.Copy(source,converted);
        var xls=source+".xls";File.WriteAllText(xls,"original legacy binary fixture; converted contents supplied by declared conversion artifact");
        var conversion=new{kind="libreoffice_xls_to_xlsx",toolVersion="LibreOffice fixture",convertedPath=converted,convertedSha256=Hash(converted)};
        m["sourcePath"]=xls;m["sourceSha256"]=Hash(xls);m["sourceConversion"]=JsonSerializer.SerializeToNode(conversion);
        var report=m["validationReportPath"]!.GetValue<string>();var r=JsonNode.Parse(File.ReadAllText(report))!;
        r["sourcePath"]=xls;r["sourceSha256"]=Hash(xls);r["sourceConversion"]=JsonSerializer.SerializeToNode(conversion);
        File.WriteAllText(report,r.ToJsonString());m["validationReportSha256"]=Hash(report);
        if (scenario == "convertedHash") File.AppendAllText(converted,"tamper");
        if (scenario == "conversionBinding")
        {
            r["sourceConversion"]!["toolVersion"]="different";File.WriteAllText(report,r.ToJsonString());m["validationReportSha256"]=Hash(report);
        }
        File.WriteAllText(request.SourceManifestPath!,m.ToJsonString());
        var outcome=Import(request,new Persistence());
        if (scenario != "valid") { Assert.False(outcome.Success); return; }
        Assert.True(outcome.Success,string.Join(";",outcome.Issues.Select(issue=>issue.Message)));
        using var diagnostics=JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        Assert.Equal(xls,diagnostics.RootElement.GetProperty("rows")[0].GetProperty("originalSourcePath").GetString());
    }

    [Theory]
    [InlineData("originalCell")]
    [InlineData("outputCell")]
    [InlineData("sourceCoordinate")]
    [InlineData("columnDeclaration")]
    public void Provenance_rejects_inconsistent_ledger_even_when_report_hash_is_rebound(string change)
    {
        var request=OriginalFixture();var m=JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        var path=m["validationReportPath"]!.GetValue<string>();var report=JsonNode.Parse(File.ReadAllText(path))!;
        if(change=="originalCell")report["sourceDataRows"]![0]!["sourceValues"]![22]="捏造值";
        if(change=="outputCell")report["normalizedDataRows"]![0]!["outputValues"]![7]="999";
        if(change=="sourceCoordinate")report["normalizedDataRows"]![0]!["sourceRows"]![0]=6;
        if(change=="columnDeclaration")report["columnMappings"]![0]!["sourceColumn"]=2;
        File.WriteAllText(path,report.ToJsonString());m["validationReportSha256"]=Hash(path);
        File.WriteAllText(request.SourceManifestPath!,m.ToJsonString());
        var outcome=Import(request,new Persistence());Assert.False(outcome.Success);
    }

    [Theory]
    [InlineData("formula")]
    [InlineData("numeric")]
    [InlineData("merge")]
    [InlineData("configMapping")]
    public void Provenance_rejects_nonstandard_output_representation_or_unbound_mapping(string change)
    {
        var request=OriginalFixture();var m=JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        if(change=="configMapping")
        {
            var config=JsonNode.Parse(File.ReadAllText(request.ConfigPath!))!;
            m["configMapping"]=config["mappings"]![0]!.DeepClone();m["configMapping"]!["id"]="wrong";
        }
        else
        {
            using(var doc=DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(request.FilePath,true))
            {
                var sheet=doc.WorkbookPart!.WorksheetParts.Single().Worksheet;
                var cell=sheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Cell>().Single(item=>item.CellReference!.Value=="A2");
                if(change=="merge")sheet.Append(new DocumentFormat.OpenXml.Spreadsheet.MergeCells(new DocumentFormat.OpenXml.Spreadsheet.MergeCell{Reference="A1:B1"}));
                else
                {
                    cell.InlineString=null;cell.CellValue=new("114");cell.DataType=DocumentFormat.OpenXml.Spreadsheet.CellValues.Number;
                    if(change=="formula")cell.CellFormula=new("114");
                }
                sheet.Save();
            }
            m["outputSha256"]=Hash(request.FilePath);
            var report=m["validationReportPath"]!.GetValue<string>();var r=JsonNode.Parse(File.ReadAllText(report))!;
            r["outputSha256"]=Hash(request.FilePath);File.WriteAllText(report,r.ToJsonString());m["validationReportSha256"]=Hash(report);
        }
        File.WriteAllText(request.SourceManifestPath!,m.ToJsonString());
        Assert.False(Import(request,new Persistence()).Success);
    }

    private static StudentInternshipInstitutionImportRequest OriginalFixture()
    {
        var flat = Row("", "1");
        var request = Fixture([flat]);
        int?[] mapping = [1,2,4,5,7,10,null,15,16,17,18,19,20,21,22];
        var original = Enumerable.Repeat("",23).ToArray();
        for(var i=0;i<mapping.Length;i++) if(mapping[i] is {} column) original[column-1]=flat[i];
        original[22]="原未選欄";
        var originalHeaders=Enumerable.Range(1,23).Select(i=>$"原欄{i}").ToArray();
        var source=TestWorkbookFactory.CreateWorkbook("original23.xlsx","原件",[["說明1"],["說明2"],["說明3"],originalHeaders,original]);
        var config = new { schema="ipweb.student.normalization-config.v1",mappings=new[]{new{id="test",fileNamePattern=".*",sheetName="原件",headers=Headers,sourceHeaders=new[]{originalHeaders},columnMapping=mapping,missingColumns=new[]{new{outputColumn=7,reason="來源缺欄"}}}}};
        File.WriteAllText(request.ConfigPath!,JsonSerializer.Serialize(config));
        var m=JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;
        m["sourcePath"]=source;m["sourceSha256"]=Hash(source);m["sourceSheet"]="原件";
        m["sourceHeaderRows"]=new JsonArray(4);m["sourceDataStartRow"]=5;m["sourceDataEndRow"]=5;
        m["sourceRowMapping"]!["sourceStartRow"]=5;m["configSha256"]=Hash(request.ConfigPath!);
        m["columnMapping"]=JsonSerializer.SerializeToNode(mapping);
        var report=request.FilePath+".report.json";
        var columnMappings=mapping.Select((column,index)=>new{outputColumn=index+1,outputHeader=Headers[index],sourceColumn=column,sourceHeader=column is {} c?originalHeaders[c-1]:"",reason=column is null?"來源缺欄":null});
        File.WriteAllText(report,JsonSerializer.Serialize(new{schema="ipweb.student.normalization-validation.v1",success=true,normalizationSuccess=true,
            manifestPath=request.SourceManifestPath,sourcePath=source,sourceSha256=Hash(source),sourceSheet="原件",configSha256=Hash(request.ConfigPath!),outputPath=request.FilePath,outputSha256=Hash(request.FilePath),
            sourceRowMapping=new{kind="contiguous",sourceStartRow=5,outputStartRow=2,count=1},columnMappings,
            sourceDataRows=new[]{new{sourceRowNumber=5,sourceValues=original}},
            normalizedDataRows=new[]{new{outputRowNumber=2,sourceRows=new[]{5},outputValues=flat}},
            valueTransformations=Array.Empty<object>(),checks=new[]{new{name="verified",passed=true}}}));
        m["validationReportPath"]=report;m["validationReportSha256"]=Hash(report);
        File.WriteAllText(request.SourceManifestPath!,m.ToJsonString());
        return request;
    }
}
