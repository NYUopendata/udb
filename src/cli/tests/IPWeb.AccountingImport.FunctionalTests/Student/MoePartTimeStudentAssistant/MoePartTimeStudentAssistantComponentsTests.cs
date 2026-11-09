using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoePartTimeStudentAssistantComponentsTests
{
    internal static readonly string[] TechnicalHeaders = ["學年度", "學校代碼", "學校名稱", "研究獎助生人數", "附服務負擔助學生人數", "研究助理非身障人數", "研究助理身障人數", "研究助理勞保費", "研究助理健保費", "研究助理勞退費", "教學助理非身障人數", "教學助理身障人數", "教學助理勞保費", "教學助理健保費", "教學助理勞退費", "工讀生非身障人數", "工讀生身障人數", "工讀生勞保費", "工讀生健保費", "工讀生勞退費"];
    internal static readonly string[] HigherHeaders = ["期數", "學年度", "學校代碼", "學校名稱", "公立私立", "獎助生類型", "獎助生人數", "勞僱型類型", "非身障人數", "身障人數", "勞保費", "健保費", "勞退費", "補充說明"];

    [Fact]
    public void Technical_components_sum_only_eight_count_columns_and_preserve_source_rows()
    {
        var f = Create(false, Tech("114", "22", "2", "3"));
        var p = new Capture(); var o = Import(f.Request, p);
        Assert.True(o.Success, JsonSerializer.Serialize(o.Issues));
        Assert.Equal(new[] { ("AWARD", 5), ("LABOR", 21) }, p.Plan!.Rows.Select(x => (x.AssistantType, x.Count)));
        Assert.All(p.Plan.Rows, x => Assert.Equal("TVEDB", x.DataSource));
        Assert.Equal(new[] { 2 }, Assert.Single(p.Plan.GroupSources).SourceRows);
    }

    [Fact]
    public void Higher_components_zero_each_invalid_field_before_school_year_aggregation()
    {
        var f = Create(true, Higher("114", "1R03", "NULL", "2", "3"), Higher("114", "1R03", "7", "bad", "1"), Higher("115", "1R03", "8", "9", "1"));
        var p = new Capture(); var o = Import(f.Request, p);
        Assert.True(o.Success, JsonSerializer.Serialize(o.Issues));
        Assert.Equal(new[] { (114,"AWARD",7),(114,"LABOR",6),(115,"AWARD",8),(115,"LABOR",10) }, p.Plan!.Rows.Select(x => (x.Year,x.AssistantType,x.Count)));
        Assert.Equal(2, o.Warnings.Count); Assert.Equal(new[] {6,7},p.Plan.GroupSources[0].SourceRows);
        Assert.Equal(9,o.SourceRowCount);Assert.Equal(3,o.OriginalSourceRowCount);Assert.Equal(2,Assert.Single(o.StageTraces,x=>x.Stage=="ApplyBusinessRules").OutputCount);Assert.Equal(2,Assert.Single(o.StageTraces,x=>x.Stage=="ShapeTarget").InputCount);
        Assert.Equal(2,o.ErrorRowCount); Assert.True(File.Exists(o.ErrorRowsPath));
        var json=File.ReadAllText(o.ErrorRowsPath!); Assert.Contains("NULL",json); Assert.Contains("bad",json); Assert.Contains("199999",json);
    }

    [Fact]
    public void No_diagnostics_means_no_empty_error_file()
    {
        var f=Create(false,Tech("114","22","0","0"));var o=Import(f.Request,new Capture());
        Assert.True(o.Success); Assert.Equal(0,o.ErrorRowCount); Assert.Null(o.ErrorRowsPath); Assert.False(File.Exists(Path.ChangeExtension(f.Request.OutputPath,"errors.json")));
    }

    [Fact]
    public void Negative_component_cannot_cancel_positive_component_and_exports_full_row()
    {
        var f=Create(false,Tech("114","22","-2","3"));var p=new Capture();var o=Import(f.Request,p);
        Assert.False(o.Success); Assert.Contains(o.Issues,x=>x.Code=="InvalidCount" && x.SourceRowNumber==2); Assert.Null(p.Plan);
        Assert.Equal(1,o.ErrorRowCount); Assert.Contains("199999",File.ReadAllText(o.ErrorRowsPath!));
    }

    [Fact]
    public void Technical_invalid_number_is_not_silently_zeroed()
    {
        var f=Create(false,Tech("114","22","NULL","3"));var o=Import(f.Request,new Capture());
        Assert.Contains(o.Issues,x=>x.Code=="InvalidCount"); Assert.Empty(o.Warnings); Assert.Equal(1,o.ErrorRowCount);
    }

    [Fact]
    public void Aggregate_overflow_is_rejected_with_source_rows()
    {
        var f=Create(true,Higher("114","22","2147483647","0","0"),Higher("114","22","1","0","0"));var p=new Capture();var o=Import(f.Request,p);
        Assert.Contains(o.Issues,x=>x.Code=="AggregateCountOverflow"); Assert.Null(p.Plan); Assert.True(o.ErrorRowCount>0);
    }

    [Fact]
    public void Commit_failure_preserves_zero_warning_and_full_source_error_row()
    {
        var f=Create(true,Higher("114","22","NULL","2","3"));var o=Import(f.Request,new Capture(true));
        Assert.False(o.Success); Assert.Single(o.Warnings); Assert.Equal(1,o.ErrorRowCount); Assert.Contains("NULL",File.ReadAllText(o.ErrorRowsPath!));
        Assert.Contains(o.Issues,x=>x.Code=="UnexpectedImportError");
    }

    [Fact]
    public void Explicit_profile_source_mismatch_is_rejected()
    {
        var f=Create(false,Tech("114","22","2","3"));var o=Import(f.Request with {DataSource="HEDB"},new Capture());
        Assert.Contains(o.Issues,x=>x.Code=="SourceManifestDataSourceMismatch");
    }

    [Fact]
    public void Hash_updated_tampered_canonical_cell_is_still_rejected_against_original()
    {
        var f=Create(false,Tech("114","22","2","3"));
        var changed=CanonicalRows(false,[Tech("114","22","9","3")]);
        var altered=TestWorkbookFactory.CreateWorkbook("altered.xlsx","source",new List<IReadOnlyList<string>>{CanonicalHeaders}.Concat(changed).ToArray()); File.Copy(altered,f.Request.FilePath,true);
        var manifest=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;manifest["outputSha256"]=Hash(f.Request.FilePath);File.WriteAllText(f.Request.SourceManifestPath!,manifest.ToJsonString());
        var o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceCellMismatch");
    }

    [Fact]
    public void Unknown_school_exports_reference_error_without_writing()
    {
        var f=Create(true,Higher("114","9999","1","2","3"));var p=new Capture();var o=Import(f.Request,p);
        Assert.Contains(o.Issues,x=>x.Code=="UniversityLookupNotFound");Assert.Null(p.Plan);Assert.Equal(1,o.ErrorRowCount);
    }

    [Fact]
    public void Legacy_flat_totals_still_expand_without_new_profile()
    {
        var file=TestWorkbookFactory.CreateWorkbook("技專-flat.xlsx","source",[["學年度","學校代碼","獎助生人數","勞僱型學生兼任助理人數"],["114","22","2","3"]]);
        var p=new Capture();var o=Import(new(file,"source",true,"json",OutputPath:file+".json"),p);
        Assert.True(o.Success);Assert.Equal(new[] {2,3},p.Plan!.Rows.Select(x=>x.Count));
    }

    [Fact]
    public void Higher_negative_and_other_invalid_cells_preserve_all_reasons_and_raw_whitespace()
    {
        var row=Higher("114","22","-2","NULL","-3");row[13]="  完整原件文字  ";
        var f=Create(true,row);var p=new Capture();var o=Import(f.Request,p);
        Assert.False(o.Success);Assert.Equal(2,o.Issues.Count(x=>x.Code=="InvalidCount"));Assert.Single(o.Warnings);Assert.Equal(1,o.ErrorRowCount);Assert.Null(p.Plan);
        using var json=JsonDocument.Parse(File.ReadAllText(o.ErrorRowsPath!));var r=Assert.Single(json.RootElement.GetProperty("rows").EnumerateArray());
        Assert.Equal("  完整原件文字  ",r.GetProperty("originalValues")[13].GetString());Assert.Equal(2,r.GetProperty("issues").GetArrayLength());
    }

    [Fact]
    public void Warning_then_reference_failure_keeps_both_diagnostics()
    {
        var f=Create(true,Higher("114","9999","NULL","2","3"));var o=Import(f.Request,new Capture());
        Assert.False(o.Success);Assert.Single(o.Warnings);Assert.Contains(o.Issues,x=>x.Code=="UniversityLookupNotFound");Assert.Equal(1,o.ErrorRowCount);
    }

    [Fact]
    public void School_year_groups_remain_separate_and_retain_every_original_row()
    {
        var f=Create(false,Tech("114","22","2","3"),Tech("114","23","8","1"),Tech("115","22","4","0"),Tech("114","0022","5","6"));var p=new Capture();var o=Import(f.Request,p);
        Assert.True(o.Success);Assert.Equal(new[]{16,21+21,9,21,4,21},p.Plan!.Rows.Select(x=>x.Count));
        Assert.Equal(new[]{2,5},p.Plan.GroupSources[0].SourceRows);Assert.Equal(new[]{3},p.Plan.GroupSources[1].SourceRows);Assert.Equal(new[]{4},p.Plan.GroupSources[2].SourceRows);
        Assert.Equal(new[]{2,3,4,5},p.Plan.GroupSources.SelectMany(x=>x.SourceRows).Order());
    }

    [Theory]
    [InlineData("0","22","InvalidYear")]
    [InlineData("NULL","22","InvalidYear")]
    [InlineData("114","","MissingUniversityId")]
    public void Missing_or_invalid_identifiers_are_not_zeroed(string year,string code,string issue)
    {
        var f=Create(true,Higher(year,code,"1","2","3"));var o=Import(f.Request,new Capture());
        Assert.False(o.Success);Assert.Contains(o.Issues,x=>x.Code==issue);Assert.Empty(o.Warnings);Assert.Equal(1,o.ErrorRowCount);
    }

    [Fact]
    public void Profile_requires_manifest_and_valid_hash_and_complete_row_mapping()
    {
        var f=Create(false,Tech("114","22","2","3"));var o=Import(f.Request with{SourceManifestPath=null},new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceManifestRequired");
        var m=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;m["outputSha256"]="0000";File.WriteAllText(f.Request.SourceManifestPath!,m.ToJsonString());
        o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceManifestHashMismatch");
        m["outputSha256"]=Hash(f.Request.FilePath);m["sourceRowMapping"]!["rows"]![0]!["sourceRows"]![0]=999;File.WriteAllText(f.Request.SourceManifestPath!,m.ToJsonString());
        o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceManifestRowMappingMismatch");
    }

    [Fact]
    public void Reused_importer_does_not_leak_warnings_between_requests()
    {
        var importer=MoePartTimeStudentAssistantImporter.CreateDefault(new Capture(),new Resolver());
        var first=Create(true,Higher("114","22","NULL","2","3"));var second=Create(false,Tech("114","22","2","3"));
        Assert.Single(importer.Import(first.Request).Warnings);var outcome=importer.Import(second.Request);Assert.True(outcome.Success);Assert.Empty(outcome.Warnings);Assert.Equal(0,outcome.ErrorRowCount);
    }

    [Fact]
    public void Raw_title_block_is_rejected_instead_of_searching_for_headers()
    {
        var f=TestWorkbookFactory.CreateWorkbook("技專-title.xlsx","source",[["學17原始標題"],["學年度","學校代碼","獎助生人數","勞僱型學生兼任助理人數"],["114","22","2","3"]]);
        var o=Import(new(f,"source",true,"json",OutputPath:f+".json"),new Capture());
        Assert.False(o.Success);Assert.Contains(o.Issues,x=>x.Code=="StandardHeaderRequired");
    }

    [Theory]
    [InlineData("hedb-components-v1")]
    [InlineData("tvedb-components-v1")]
    public void Retired_source_layout_profiles_are_rejected(string profile)
    {
        var f=Create(false,Tech("114","22","2","3"));var o=Import(f.Request with {SourceProfile=profile},new Capture());
        Assert.Contains(o.Issues,x=>x.Code=="UnsupportedSourceProfile");
    }

    [Fact]
    public void Missing_and_duplicate_ledger_outputs_are_rejected()
    {
        var f=Create(false,Tech("114","22","2","3"));var m=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;
        var outputs=m["sourceRowLedger"]![0]!["outputs"]!.AsArray();outputs.RemoveAt(outputs.Count-1);File.WriteAllText(f.Request.SourceManifestPath!,m.ToJsonString());
        var o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceLedgerCoverageMismatch");
        outputs.Add(outputs[0]!.DeepClone());File.WriteAllText(f.Request.SourceManifestPath!,m.ToJsonString());
        o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceLedgerCoverageMismatch");
    }

    [Fact]
    public void Source_column_trace_tampering_is_rejected_even_with_updated_output_hash()
    {
        var f=Create(false,Tech("114","22","2","3"));var m=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;
        m["sourceRowLedger"]![0]!["outputs"]![0]!["sourceColumn"]=8;File.WriteAllText(f.Request.SourceManifestPath!,m.ToJsonString());
        var o=Import(f.Request,new Capture());Assert.Contains(o.Issues,x=>x.Code=="SourceLedgerCoverageMismatch");
    }

    [Fact]
    public void Canonical_empty_count_remains_an_explicit_warning_with_source_column()
    {
        var f=Create(true,Higher("114","22","","2","3"));var o=Import(f.Request,new Capture());Assert.True(o.Success);Assert.Single(o.Warnings);
        using var doc=JsonDocument.Parse(File.ReadAllText(o.ErrorRowsPath!));var row=Assert.Single(doc.RootElement.GetProperty("rows").EnumerateArray());
        Assert.Equal(7,row.GetProperty("cellDiagnostics")[0].GetProperty("sourceColumn").GetInt32());Assert.Equal("",row.GetProperty("originalValues")[6].GetString());
    }

    [Fact]
    public void Mutated_type_and_ledger_with_updated_hash_are_rejected()
    {
        var f=Create(true,Higher("114","22","1","2","3"));
        var rows=CanonicalRows(true,[Higher("114","22","1","2","3")]);rows[0][3]="LABOR";
        var replacement=TestWorkbookFactory.CreateWorkbook("changed.xlsx","source",new List<IReadOnlyList<string>>{CanonicalHeaders}.Concat(rows).ToArray());File.Copy(replacement,f.Request.FilePath,true);
        var node=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;node["outputSha256"]=Hash(f.Request.FilePath);node["sourceRowLedger"]![0]!["outputs"]![0]!["outputValues"]![3]="LABOR";File.WriteAllText(f.Request.SourceManifestPath!,node.ToJsonString());
        Assert.Contains(Import(f.Request,new Capture()).Issues,x=>x.Code=="SourceCellMismatch");
    }
    [Fact]
    public void Missing_identity_mapping_is_rejected_and_warning_headers_match_original_values()
    {
        var f=Create(true,Higher("114","22","NULL","2","3"));var result=Import(f.Request,new Capture());var warning=Assert.Single(result.Warnings);Assert.Equal(warning.OriginalValues.Count,warning.Headers.Count);
        var node=JsonNode.Parse(File.ReadAllText(f.Request.SourceManifestPath!))!;node["unpivotIdentityColumns"]!.AsArray().RemoveAt(0);File.WriteAllText(f.Request.SourceManifestPath!,node.ToJsonString());
        Assert.Contains(Import(f.Request,new Capture()).Issues,x=>x.Code=="SourceLedgerCoverageMismatch");
    }

    internal static string[] Tech(string year,string code,string a,string b)=>[year,code,"學校",a,b,"1","2","199999","199999","199999","3","4","199999","199999","199999","5","6","199999","199999","199999"];
    internal static string[] Higher(string year,string code,string a,string b,string c)=>["11510",year,code,"學校","公立","分類",a,"研究助理",b,c,"199999","199999","199999","完整說明"];
    internal static readonly string[] CanonicalHeaders=["學年度","學校代碼","學校名稱","助理類型","人數","來源列號","來源欄號"];
    internal static string[][] CanonicalRows(bool high,string[][] data)
    {
        int[] cols=high?[6,8,9]:[3,4,5,6,10,11,15,16];var rows=new List<string[]>();var start=high?6:2;
        for(var i=0;i<data.Length;i++)
            foreach(var col in cols) rows.Add([data[i][high?1:0],data[i][high?2:1],data[i][high?3:2],col==(high?6:3)||(!high&&col==4)?"AWARD":"LABOR",data[i][col],(start+i).ToString(),(col+1).ToString()]);
        return rows.ToArray();
    }
    internal static (MoePartTimeStudentAssistantImportRequest Request,string Original) Create(bool high,params string[][] data)
    {
        var rawHeaders=high?HigherHeaders:TechnicalHeaders;var start=high?6:2;var dataSource=high?"HEDB":"TVEDB";
        var originalRows=new List<IReadOnlyList<string>>();for(var i=1;i<start;i++)originalRows.Add(rawHeaders);originalRows.AddRange(data);
        var original=TestWorkbookFactory.CreateWorkbook("original.xlsx","source",originalRows);var canonical=CanonicalRows(high,data);
        var rows=new List<IReadOnlyList<string>>{CanonicalHeaders};rows.AddRange(canonical);
        var file=TestWorkbookFactory.CreateWorkbook("canonical.xlsx","source",rows);var manifest=file+".manifest.json";
        int[] cols=high?[7,9,10]:[4,5,6,7,11,12,16,17];
        var ledger=data.Select((raw,i)=>new{sourceRow=start+i,sourceValues=raw,outputs=canonical.Select((r,n)=>new{r,n}).Where(x=>x.r[5]==(start+i).ToString()).Select(x=>new{outputRow=x.n+2,sourceColumn=int.Parse(x.r[6]),outputValues=x.r})});
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.student.normalized-sheet.v1",configId="test-generic-long",normalizationMode="declared-column-unpivot-v1",canonicalSchema="student-assistant-components-long-v1",dataSource,sourcePath=original,sourceSha256=Hash(original),sourceSheet="source",sourceHeaderRows=Enumerable.Range(1,start-1),sourceHeaderValues=originalRows.Take(start-1),sourceDataStartRow=start,sourceDataEndRow=start+data.Length-1,sourceRowCount=data.Length,outputPath=file,outputSha256=Hash(file),outputSheet="source",headers=CanonicalHeaders,dataRowCount=canonical.Length,appliedDataRowTransforms=new[]{"unpivotDeclaredColumns"},sourceRowMapping=new{kind="explicit",rows=canonical.Select((r,i)=>new{outputRow=i+2,sourceRows=new[]{int.Parse(r[5])}})},sourceRowLedger=ledger,unpivotSourceColumns=cols,unpivotValueColumns=cols.Select(c=>new{sourceColumn=c,labels=new Dictionary<string,string>{{"助理類型", c==cols[0]||(!high&&c==cols[1])?"AWARD":"LABOR"}}}),unpivotIdentityColumns=new[]{new{sourceColumn=high?2:1,outputHeader="學年度"},new{sourceColumn=high?3:2,outputHeader="學校代碼"},new{sourceColumn=high?4:3,outputHeader="學校名稱"}},normalizationSuccess=true,inputContractStatus="passed",inputContract=new{requiredNonEmptyFields=new[]{"學年度","學校代碼","助理類型","來源列號","來源欄號"}},targetTable="MOE_PART_TIME_STUDENT_ASSISTANT"}));
        return(new(file,"source",true,"json",OutputPath:file+".json",SourceProfile:"components-long-v1",DataSource:dataSource,SourceManifestPath:manifest),original);
    }
    internal static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
    private static MoePartTimeStudentAssistantImportOutcome Import(MoePartTimeStudentAssistantImportRequest r,Capture p)=>MoePartTimeStudentAssistantImporter.CreateDefault(p,new Resolver()).Import(r);
    private sealed class Resolver:IUniversityKeyResolver {public string Mode=>"Test";public string Resolve(string id,int row)=>id=="9999"?"":"UNI-"+id;}
    private sealed class Capture(bool fail=false):IMoePartTimeStudentAssistantPersistence
    {
        public MoePartTimeStudentAssistantWritePlan? Plan{get;private set;}
        public MoePartTimeStudentAssistantPersistenceResult Commit(MoePartTimeStudentAssistantWritePlan p,MoePartTimeStudentAssistantImportRequest r){if(fail)throw new InvalidOperationException("simulated commit failure");Plan=p;return new("json",p.TableName,p.Rows.Count,p.Rows.Count,r.OutputPath,false);}
    }
}
