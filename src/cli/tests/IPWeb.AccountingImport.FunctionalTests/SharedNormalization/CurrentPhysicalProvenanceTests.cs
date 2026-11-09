using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.School;
using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class CurrentPhysicalProvenanceTests
{
    [Fact]
    public void Physical_header_ledger_allows_only_omitted_empty_tail()
    {
        var (stage,request,method,_)=Fixture("credits",shortHeaderTail:true);
        Assert.Null(Record.Exception(()=>method.Invoke(stage,new[]{request})));
    }
    [Theory]
    [InlineData("numberFormatId")]
    [InlineData("numberFormatCode")]
    public void Physical_style_metadata_is_verified_against_original_after_report_rebinding(string field)
    {
        var (stage,request,method,manifest)=Fixture("credits");
        var m=JsonNode.Parse(File.ReadAllText(manifest))!;var report=m["validationReportPath"]!.GetValue<string>();
        var r=JsonNode.Parse(File.ReadAllText(report))!;
        m["sourceRowLedger"]![0]!["sourceCells"]![0]![field]=field=="numberFormatId"?JsonValue.Create(99):JsonValue.Create("changed");
        r["sourceRowLedger"]=m["sourceRowLedger"]!.DeepClone();File.WriteAllText(report,r.ToJsonString());
        m["validationReportSha256"]=Hash(report);File.WriteAllText(manifest,m.ToJsonString());
        Assert.Throws<TargetInvocationException>(()=>method.Invoke(stage,new[]{request}));
    }
    [Theory]
    [InlineData("raw-value")] [InlineData("physical-order")] [InlineData("presence-output")]
    [InlineData("derived-value")] [InlineData("absent-reason")] [InlineData("excluded-coverage")]
    public void Physical_ledger_tampering_rejects_even_with_rebound_report_hash(string mutation)
    {
        var (stage, request, method, manifest)=Fixture("assistance");
        var m=JsonNode.Parse(File.ReadAllText(manifest))!;
        var report=m["validationReportPath"]!.GetValue<string>();var r=JsonNode.Parse(File.ReadAllText(report))!;
        var e=m["sourceRowLedger"]![0]!;
        switch(mutation)
        {
            case "raw-value":e["sourceCells"]![0]!["rawValue"]="tampered";break;
            case "physical-order":e["sourceCells"]=new JsonArray(e["sourceCells"]!.AsArray().Reverse().Select(x=>x!.DeepClone()).ToArray());break;
            case "presence-output":e["outputs"]!.AsArray().RemoveAt(0);break;
            case "derived-value":e["derivedColumns"]![0]!["value"]="2";break;
            case "absent-reason":e["missingColumns"]!.AsArray().Add(new JsonObject{["targetHeader"]="學年度",["reason"]="source-column-absent"});break;
            case "excluded-coverage":m["excludedRows"]!.AsArray().Add(new JsonObject{["sourceRow"]=99,["reason"]="after-first-physical-blank-row"});break;
        }
        r["sourceRowLedger"]=m["sourceRowLedger"]!.DeepClone();r["excludedRows"]=m["excludedRows"]!.DeepClone();
        File.WriteAllText(report,r.ToJsonString());m["validationReportSha256"]=Hash(report);File.WriteAllText(manifest,m.ToJsonString());
        var failure=Assert.Throws<TargetInvocationException>(()=>method.Invoke(stage,new object?[]{request,0}));
        Assert.IsType<InvalidDataException>(failure.InnerException);
    }
    [Theory]
    [InlineData("credits")]
    [InlineData("graduate")]
    [InlineData("director")]
    [InlineData("website")]
    [InlineData("foreign")]
    [InlineData("assistance")]
    public void Current_physical_reader_accepts_bound_multiline_original_and_preserves_source_row(string family)
    {
        var (stage, request, method, _) = Fixture(family);
        var args = family == "assistance" ? new object?[] { request, 0 } : new[] { request };
        var error = Record.Exception(() => method.Invoke(stage, args));
        Assert.Null(error);
        var result = method.Invoke(stage, args)!;
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result));
        Assert.Equal(4, json.RootElement.GetProperty("Rows")[0].GetProperty("RowNumber").GetInt32());
        if (family == "graduate") Assert.Equal(0, json.RootElement.GetProperty("Rows")[0].GetProperty("AreaOrdinal").GetInt32());
        if (family == "assistance") Assert.Equal("1", json.RootElement.GetProperty("Rows")[0].GetProperty("Cells")[1].GetString());
    }

    internal static (object Stage, object Request, MethodInfo Method, string Manifest) Fixture(string family,bool shortHeaderTail=false)
    {
        var type = family switch {
            "credits" => typeof(CompulsoryCourseCreditsReadSourceStage), "graduate" => typeof(GraduateCreditStructureReadSourceStage),
            "director" => typeof(SirdDirectorAndSupervisorListReadSourceStage), "website" => typeof(SirdOpenDataWebsiteListReadSourceStage),
            "foreign" => typeof(ForeignLanguageTeacherAndStudentReadSourceStage), _ => typeof(SirdAssistancesForStudentReadSourceStage) };
        var id = family switch { "credits" => "school-compulsory-course-credits-hedb", "graduate" => "school-graduate-credit-structure-hedb",
            "director" => "school-sird-director-and-supervisor-list-hedb-114", "website" => "school-sird-opendata-website-list-hedb-114",
            "foreign" => "school-foreign-language-teacher-and-student-hedb-113", _ => "school-sird-assistances-higher-non-a-113-1" };
        var fields = (string[])type.GetField("Fields", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var headers = (string[])type.GetField("FlatHeaders", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var ordinal = family != "credits";
        var physical = fields.Where(h => family != "assistance" || h != "學期").Reverse().ToArray();
        var sourceHeaders = physical.Concat(new[] { "未選欄位" }).ToArray();
        var values = sourceHeaders.Select(h => h == "學年度" ? "114" : h == "學校代碼" ? "0001" : "1").ToArray();
        var firstHeader=shortHeaderTail?sourceHeaders.Take(sourceHeaders.Length-1).ToArray():sourceHeaders;
        var firstDeclaredHeader=shortHeaderTail?firstHeader.Concat(new[]{""}).ToArray():sourceHeaders;
        var source = TestWorkbookFactory.CreateWorkbook("高教-physical-original.xlsx", "原件", [firstHeader, sourceHeaders, sourceHeaders, values]);
        var flatValues = fields.Select(h => h == "學期" && family == "assistance" ? "1" : values[Array.IndexOf(sourceHeaders, h)]).ToArray();
        string[] flat = ordinal ? ["4", "0", ..flatValues, JsonSerializer.Serialize(physical)] : ["4", ..flatValues, JsonSerializer.Serialize(physical)];
        var output = TestWorkbookFactory.CreateWorkbook("physical-standard.xlsx", "標準", [headers, flat]);
        var config = output + ".config.json"; var manifest = output + ".manifest.json"; var report = output + ".report.json";
        var constants = family == "assistance" ? new[] { new { targetHeader = "學期", value = "1", reason = "profile-metadata" } } : [];
        var policy = new JsonObject { ["columns"] = JsonSerializer.SerializeToNode(physical.Select((h,i) => new { sourceColumn=i+1,targetHeader=h })),
            ["sourceRowHeader"]="原始列號", ["presenceHeader"]="存在欄位順序", ["formulaPolicy"]="reject", ["mergedPolicy"]="declared-header-only",
            ["headerRows"]=new JsonArray(1,2,3), ["headerMergedRanges"]=new JsonArray(), ["numericFormats"]=new JsonObject(),
            ["constantColumns"]=JsonSerializer.SerializeToNode(constants), ["absentColumns"]=new JsonArray(),
            ["blankRowPolicy"]="stop-and-report-remainder", ["blankTailPolicy"]="stop-when-blank-column-index-exceeds-physical-cell-count" };
        if (ordinal) { policy["rowInventoryPolicy"]="physical-rows"; policy["sourceRowOrdinalHeader"]="原始列序"; }
        var mapping = new { id, fileNamePattern=".*", sheetName="原件", sourceHeaders=new[]{firstDeclaredHeader,sourceHeaders,sourceHeaders},headers,physicalProjection=policy };
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema="ipweb.school.normalization-config.v1", mappings=new[]{mapping} }));
        object[] Cells(int row, string[] raw) => raw.Select((v,i) => (object)new {coordinate=$"{Column(i)}{row}",column=i+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var entry = new JsonObject { ["sourceRow"]=4, ["sourceValues"]=JsonSerializer.SerializeToNode(values), ["sourceCells"]=JsonSerializer.SerializeToNode(Cells(4,values)),
            ["outputs"]=JsonSerializer.SerializeToNode(physical.Select((h,i)=>new{outputRow=2,targetHeader=h,sourceCoordinate=$"{Column(i)}4",value=values[i]})),
            ["omittedCells"]=JsonSerializer.SerializeToNode(new[]{new{coordinate=$"{Column(values.Length-1)}4",reason="not-selected-column"}}),
            ["derivedColumns"]=JsonSerializer.SerializeToNode(constants.Select(c=>new{outputRow=2,c.targetHeader,c.value,c.reason})),["missingColumns"]=new JsonArray() };
        if (ordinal) entry["sourceRowOrdinal"]=0;
        var ledger = new JsonArray(entry); var headerLedger = Enumerable.Range(1,3).Select(n=>new{sourceRow=n,sourceValues=n==1?firstHeader:sourceHeaders,sourceCells=Cells(n,n==1?firstHeader:sourceHeaders)}).ToArray();
        var coords = new { kind="contiguous",sourceStartRow=4,outputStartRow=2,count=1 };
        var r = new { schema="ipweb.school.normalization-validation.v1",success=true,manifestPath=manifest,sourcePath=source,sourceSha256=Hash(source),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),configSha256=Hash(config),sourceRowMapping=coords,
            sourceRowLedger=ledger,sourceHeaderLedger=headerLedger,sourceHeaderMergedRanges=Array.Empty<string>(),excludedRows=Array.Empty<object>(),
            sourceDataRows=new[]{new{sourceRowNumber=4,sourceValues=values}},normalizedDataRows=new[]{new{outputRowNumber=2,sourceRows=new[]{4},outputValues=flat}},checks=new[]{new{name="verified",passed=true}} };
        File.WriteAllText(report,JsonSerializer.Serialize(r));
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationSuccess=true,normalizationMode="physicalProjection",configId=id,configPath=config,configSha256=Hash(config),configMapping=mapping,
            sourcePath=source,sourceSha256=Hash(source),sourceSheet="原件",outputPath=output,outputSha256=Hash(output),outputSheet="標準",headers,dataRowCount=1,sourceRowCount=1,sourceRowMapping=coords,
            sourceDataStartRow=4,sourceDataEndRow=4,sourceHeaderRows=new[]{1,2,3},sourceHeaderLedger=headerLedger,sourceHeaderMergedRanges=Array.Empty<string>(),sourcePhysicalRowNumbers=new[]{1,2,3,4},sourceLastRowNumber=4,
            sourceRowLedger=ledger,excludedRows=Array.Empty<object>(),validationReportPath=report,validationReportSha256=Hash(report)}));
        var request = new ImportRequest(output,"標準",true,"json",manifest);
        var context = new AccountingSeedPipelineContext(request);
        var constructor=type.GetConstructors().Single();
        var stage=constructor.Invoke(constructor.GetParameters().Select(p=>p.ParameterType==typeof(AccountingSeedPipelineContext)?(object)context:null).ToArray());
        object input=family=="assistance"?new SirdAssistancesForStudentImportRequest(output,"標準","HEDB",SourceProfile:"higher-non-a",SourceManifestPath:manifest):request;
        return(stage,input,type.GetMethod("ReadNormalized",BindingFlags.NonPublic|BindingFlags.Instance)!,manifest);
    }
    internal static string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    internal static string Column(int index) { var result=""; for(var n=index+1;n>0;n/=26){n--;result=(char)('A'+n%26)+result;}return result; }
}
