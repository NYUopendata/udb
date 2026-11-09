using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed partial class StudentInternshipInstitutionDetailFunctionalTests
{
    [Fact]
    public void Teacher_current_counselor_warning_artifact_preserves_full_original_and_zero_creates_no_artifact()
    {
        var fixture=TeacherProjectedFixture(TeacherEmploymentCounselorContractBoundary.Headers,
            ["114","1","0001","學校","Full","Y","--","1"],"test");
        var book=CurrentTeacherImportCommand.ReadVerified(fixture.File,fixture.Manifest,fixture.Config,TeacherEmploymentCounselorContractBoundary.Headers);
        Assert.Null(CurrentTeacherDirectHours.ExportDiagnostics(fixture.File,book.SheetName,[]));
        var processed=new TeacherEmploymentCounselorContractBoundary().ProcessRows(book.Rows.Select(CurrentTeacherDirectHours.CounselorSource).ToArray(),true);
        var diagnostics=new List<CurrentTeacherRowDiagnostic>();
        CurrentTeacherDirectHours.CollectCounselorDiagnostics(processed,book.Rows.ToDictionary(r=>r.RowNumber),diagnostics);
        var path=CurrentTeacherDirectHours.ExportDiagnostics(fixture.File,book.SheetName,diagnostics)!;
        using var json=JsonDocument.Parse(File.ReadAllText(path));var original=json.RootElement.GetProperty("rows")[0];
        Assert.Equal(10,original.GetProperty("OriginalSourceCells").GetArrayLength());
        Assert.Equal(5,original.GetProperty("OriginalSourceRowNumber").GetInt32());
        Assert.Equal("--",original.GetProperty("OriginalSourceCells")[6].GetString());
        Assert.False(string.IsNullOrEmpty(original.GetProperty("OriginalSourceSha256").GetString()));
        Assert.Equal(0,processed[0].Target!.Counselor);
    }
    [Fact]
    public void Teacher_current_class_hour_reads_multiline_original_through_shared_provenance()
    {
        var headers=Enumerable.Range(1,21).Select(i=>$"標準欄{i}").ToArray();
        var row=Enumerable.Repeat("1",21).ToArray();
        var fixture=TeacherProjectedFixture(headers,row,"teacher-class-hour-hedb-current");
        var book=new TeacherClassHourWorksheetReader().Read(fixture.File,"標準");
        var result=new TeacherClassHourReadSourceStage().Execute(book,fixture.Manifest);
        Assert.Equal(new[]{5},result.OriginalRowNumbers);
        Assert.Equal(21,Assert.Single(result.Workbook.Rows).Cells.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Teacher_current_direct_groups_keep_full_original_cells_beside_canonical_cells(bool is20)
    {
        var headers=is20?TeacherActualMoreThanBasicHoursContractBoundary.MoeHeaders:TeacherReducingTeachingHoursContractBoundary.Headers;
        var row=new[]{"114","1","0001","測試學校","D1","系所","教授"}.Concat(Enumerable.Repeat(is20?"是":"1",headers.Length-7)).ToArray();
        var fixture=TeacherProjectedFixture(headers,row,"test");
        var book=CurrentTeacherImportCommand.ReadVerified(fixture.File,fixture.Manifest,fixture.Config,headers);
        var diagnostics=new List<CurrentTeacherRowDiagnostic>();
        object original=is20
            ?CurrentTeacherDirectHours.Prepare20(book.Rows,_=>"000000000001",new Dictionary<string,string>{{"0001","000000000001"}},diagnostics)[0].Originals[0]
            :CurrentTeacherDirectHours.Prepare21(book.Rows,_=>"000000000001",new Dictionary<string,string>{{"0001","000000000001"}},diagnostics)[0].Original;
        using var json=JsonDocument.Parse(JsonSerializer.Serialize(original));
        Assert.True(json.RootElement.TryGetProperty("OriginalSourceCells",out var cells));
        Assert.Equal(headers.Length+2,cells.GetArrayLength());
        Assert.Equal("被選欄省略姓名",cells[headers.Length].GetString());
        Assert.Equal(headers.Length,json.RootElement.GetProperty("OriginalCells").GetArrayLength());
    }

    [Fact]
    public void Teacher_current_exclusion_diagnostic_retains_full_original_location()
    {
        var headers=TeacherActualMoreThanBasicHoursContractBoundary.MoeHeaders;
        var row=new[]{"114","1","0001","測試學校","D1","系所","NULL","1","1","1","1"};
        var fixture=TeacherProjectedFixture(headers,row,"test");
        var book=CurrentTeacherImportCommand.ReadVerified(fixture.File,fixture.Manifest,fixture.Config,headers);
        var diagnostics=new List<CurrentTeacherRowDiagnostic>();CurrentTeacherDirectHours.CollectDiagnostics(book.Rows,true,diagnostics);
        using var json=JsonDocument.Parse(JsonSerializer.Serialize(Assert.Single(diagnostics)));
        Assert.True(json.RootElement.TryGetProperty("OriginalSourceCells",out var cells));
        Assert.Equal(13,cells.GetArrayLength());Assert.Equal(5,json.RootElement.GetProperty("OriginalSourceRowNumber").GetInt32());
    }

    private static (string File,string Manifest,string Config) TeacherProjectedFixture(string[] headers,string[] row,string id)
    {
        var originalHeaders=Enumerable.Range(1,headers.Length+2).Select(i=>$"原欄{i}").ToArray();
        var original=row.Concat(new[]{"被選欄省略姓名","原單位類別"}).ToArray();
        var source=TestWorkbookFactory.CreateWorkbook("teacher-original.xlsx","原件",[["說明1"],["說明2"],["說明3"],originalHeaders,original]);
        var output=TestWorkbookFactory.CreateWorkbook("teacher-standard.xlsx","標準",[headers,row]);
        var config=output+".config.json";var manifest=output+".manifest.json";var report=output+".report.json";
        var mapping=new{id,fileNamePattern=".*",sheetName="原件",sourceHeaders=new[]{originalHeaders},headers,columnMapping=Enumerable.Range(1,headers.Length).ToArray()};
        File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.teacher.normalization-config.v1",mappings=new[]{mapping}}));
        var coordinates=new{kind="contiguous",sourceStartRow=5,outputStartRow=2,count=1};
        File.WriteAllText(report,JsonSerializer.Serialize(new{schema="ipweb.teacher.normalization-validation.v1",success=true,manifestPath=manifest,
            sourcePath=source,sourceSha256=Hash(source),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),configSha256=Hash(config),sourceRowMapping=coordinates,
            columnMappings=headers.Select((header,index)=>new{outputColumn=index+1,outputHeader=header,sourceColumn=index+1,sourceHeader=originalHeaders[index]}),
            sourceDataRows=new[]{new{sourceRowNumber=5,sourceValues=original}},normalizedDataRows=new[]{new{outputRowNumber=2,sourceRows=new[]{5},outputValues=row}},checks=new[]{new{name="verified",passed=true}}}));
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.teacher.normalized-sheet.v1",normalizationSuccess=true,configId=id,configPath=config,configSha256=Hash(config),configMapping=mapping,
            sourcePath=source,sourceSha256=Hash(source),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),outputSheet="標準",headers,dataRowCount=1,sourceRowMapping=coordinates,
            validationReportPath=report,validationReportSha256=Hash(report)}));
        return(output,manifest,config);
    }
}
