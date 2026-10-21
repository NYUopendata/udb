using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Research;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using NSubstitute;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class IndustryResearchSourceTests
{
    private static readonly string[] Headers = ["年度", "學校代碼", "學校名稱", "代表單位", "全校總經費",
        "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫",
        "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫",
        "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫", "其他單位資助委訓計畫"];
    private static ImportRequest Request(string path)
    {
        var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        File.WriteAllText(path+".manifest.json",System.Text.Json.JsonSerializer.Serialize(new {sourcePath=path,sourceSha256=hash,outputSha256=hash}));
        return new(path,"研1",true,"json",path+".manifest.json");
    }

    [Fact]
    public void Missing_manifest_fails_before_lookup()
    {
        var path=TestWorkbookFactory.CreateWorkbook("unknown.xlsx","研1",[Headers,Row()]);
        try
        {
            var query=Substitute.For<IUniversityQueryService>();
            var ex=Assert.Throws<AccountingImportException>(()=>new IndustryResearchReadSourceStage(query).Execute(new(path,"研1",true,"json",null)));
            Assert.Contains(ex.Issues,x=>x.Code=="InvalidSourceManifest");
            query.DidNotReceiveWithAnyArgs().GetUniversityKey(default!);
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData("sourceSha256")]
    [InlineData("outputSha256")]
    [InlineData("sourcePath")]
    public void Invalid_provenance_fails_before_lookup(string field)
    {
        var path=TestWorkbookFactory.CreateWorkbook("unknown.xlsx","研1",[Headers,Row()]);
        try
        {
            var request=Request(path);
            var data=System.Text.Json.JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(request.SourceManifestPath!))!;
            data[field]=field=="sourcePath"?path+".missing":new string('0',64);
            File.WriteAllText(request.SourceManifestPath!,System.Text.Json.JsonSerializer.Serialize(data));
            var query=Substitute.For<IUniversityQueryService>();
            var ex=Assert.Throws<AccountingImportException>(()=>new IndustryResearchReadSourceStage(query).Execute(request));
            Assert.Contains(ex.Issues,x=>x.Code=="InvalidSourceManifest");
            query.DidNotReceiveWithAnyArgs().GetUniversityKey(default!);
        }
        finally { File.Delete(path); File.Delete(path+".manifest.json"); }
    }

    private static string[] Row(string id = "0001") => new[] { "113", id, "學校", " 本校 " }.Concat(Enumerable.Repeat("1", 12)).ToArray();

    [Fact]
    public void Full_pipeline_projects_all_stages_and_fifteen_columns_to_json()
    {
        var path=TestWorkbookFactory.CreateWorkbook("高教.xlsx","研1",[Headers,Row()]);
        var artifact=path+".output.json";
        try
        {
            var outcome=new IndustryResearchImporter(Substitute.For<IUniversityQueryService>(),new JsonIndustryResearchPersistence(),()=>new DateTime(2026,1,2,3,4,5))
                .Import(Request(path) with {OutputPath=artifact});
            Assert.True(outcome.Success,string.Join(";",outcome.Issues.Select(x=>x.Message)));
            Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},outcome.StageTraces.Select(x=>x.Stage));
            using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText(artifact));
            var rows=json.RootElement.GetProperty("writePlan").GetProperty("Rows");
            Assert.Equal(12,rows.GetArrayLength());
            Assert.Equal(15,rows[0].EnumerateObject().Count());
            Assert.Equal("HEDB",rows[0].GetProperty("DATA_SOURCE").GetString());
            Assert.Equal("2026/01/02 03:04:05",rows[0].GetProperty("TRX_DATE").GetString());
            Assert.False(outcome.Persistence!.HasDatabaseSideEffects);
            Assert.Equal(12,outcome.Persistence.PreparedRowCount);
            Assert.Equal(0,outcome.Persistence.CommittedRowCount);
            Assert.All(rows.EnumerateArray(), row=>Assert.Equal(0,row.GetProperty("RPT_SEQ").GetInt32()));
        }
        finally{File.Delete(path);File.Delete(path+".manifest.json");File.Delete(artifact);}
    }

    /// <summary>提交失敗仍保留PrepareWrite的12筆收據，並保留原錯誤且不宣稱已提交。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Commit_failure_preserves_prepared_count_and_failure_receipt(bool existingJson)
    {
        var path=TestWorkbookFactory.CreateWorkbook("高教.xlsx","研1",[Headers,Row()]);
        var artifact=path+".output.json";
        try
        {
            var query=Substitute.For<IUniversityQueryService>();
            IIndustryResearchPersistence persistence;
            if(existingJson)
            {
                // Create the artifact after the initial output-path guard to exercise the Commit-time race.
                query.GetUniversityKey("0001").Returns(_=>
                {
                    File.WriteAllText(artifact,"preserve");
                    return new UniversityKeyDto("UNI","學校");
                });
                persistence=new JsonIndustryResearchPersistence();
            }
            else
            {
                persistence=Substitute.For<IIndustryResearchPersistence>();
                persistence.Commit(Arg.Any<IndustryResearchWritePlan>(),Arg.Any<ImportRequest>())
                    .Returns(_=>throw new AccountingImportException([new("CommitRejected","SQL constraint failure",null,null)]));
            }
            var outcome=new IndustryResearchImporter(query,persistence)
                .Import(Request(path) with {OutputPath=artifact});
            Assert.False(outcome.Success);
            Assert.Equal(1,outcome.SourceRowCount);
            Assert.Equal(12,outcome.PreparedRowCount);
            Assert.Equal(12,Assert.Single(outcome.StageTraces,t=>t.Stage=="PrepareWrite").OutputCount);
            Assert.Equal("PrepareWrite",outcome.StageTraces.Last().Stage);
            Assert.NotEmpty(outcome.Issues);
            Assert.Null(outcome.Persistence);
            if(existingJson) Assert.Equal("preserve",File.ReadAllText(artifact));
            else Assert.Contains(outcome.Issues,x=>x.Code=="CommitRejected");
        }
        finally {File.Delete(path);File.Delete(path+".manifest.json");File.Delete(artifact);}
    }

    [Fact]
    public void Invalid_metric_halts_before_persistence()
    {
        var row=Row(); row[4]="invalid";
        var path=TestWorkbookFactory.CreateWorkbook("高教.xlsx","研1",[Headers,row]);
        try
        {
            var persistence=Substitute.For<IIndustryResearchPersistence>();
            var outcome=new IndustryResearchImporter(Substitute.For<IUniversityQueryService>(),persistence).Import(Request(path));
            Assert.False(outcome.Success);
            Assert.Equal(0,outcome.PreparedRowCount);
            Assert.Contains(outcome.Issues,x=>x.Code=="InvalidAmount");
            persistence.DidNotReceiveWithAnyArgs().Commit(default!,default!);
        }
        finally{File.Delete(path);File.Delete(path+".manifest.json");}
    }

    [Fact]
    public void Dry_run_mssql_is_rejected_before_missing_source_is_read()
    {
        using var output=new StringWriter(); using var error=new StringWriter();
        Assert.Equal(2,IndustryResearchCommand.Run(["research-industry-cooperative-research-project","import","--file","does-not-exist.xlsx","--target","mssql","--dry-run"],output,error));
        Assert.Contains("DryRunTargetConflict",output.ToString());
    }

    [Theory]
    [InlineData("source")]
    [InlineData("normalized")]
    [InlineData("manifest")]
    [InlineData("symlink")]
    public void Output_cannot_overwrite_any_input(string collision)
    {
        var path=TestWorkbookFactory.CreateWorkbook("unknown.xlsx","研1",[Headers,Row()]);
        var original=path+".original.xlsx";
        File.Copy(path,original);
        var link=path+".link";
        try
        {
            var request=Request(path);
            var data=System.Text.Json.JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(request.SourceManifestPath!))!;
            data["sourcePath"]=original;
            File.WriteAllText(request.SourceManifestPath!,System.Text.Json.JsonSerializer.Serialize(data));
            if(collision=="symlink") File.CreateSymbolicLink(link,original);
            var output=collision switch {"source"=>original,"normalized"=>path,"manifest"=>request.SourceManifestPath!,_=>link};
            var query=Substitute.For<IUniversityQueryService>();
            var ex=Assert.Throws<AccountingImportException>(()=>new IndustryResearchReadSourceStage(query).Execute(request with {OutputPath=output}));
            Assert.Contains(ex.Issues,x=>x.Code=="OutputInputCollision");
            query.DidNotReceiveWithAnyArgs().GetUniversityKey(default!);
        }
        finally {File.Delete(path);File.Delete(original);File.Delete(path+".manifest.json");File.Delete(link);}
    }

    [Fact]
    public void Physical_blank_row_terminates_before_later_school()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "研1", [Headers, Row(), [], Row("0002")]);
        try
        {
            var query = Substitute.For<IUniversityQueryService>();
            var source = new IndustryResearchReadSourceStage(query).Execute(Request(path));
            Assert.Single(source.Rows);
            query.DidNotReceive().GetUniversityKey("0002");
        }
        finally { File.Delete(path); File.Delete(path + ".manifest.json"); }
    }

    [Fact]
    public void Whitespace_text_is_not_a_physical_blank_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "研1", [Headers, Enumerable.Repeat(" ",16).ToArray()]);
        try
        {
            var source = new IndustryResearchReadSourceStage(Substitute.For<IUniversityQueryService>()).Execute(Request(path));
            Assert.Single(source.Rows);
            Assert.Throws<AccountingImportException>(() => new IndustryResearchApplyBusinessRulesStage().Execute(new IndustryResearchValidateStage().Execute(source)));
        }
        finally { File.Delete(path); File.Delete(path + ".manifest.json"); }
    }

    [Fact]
    public void Bad_header_does_not_query_references()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "研1", [Headers.Where(x => x != "代表單位").ToArray(), Row()]);
        try
        {
            var query = Substitute.For<IUniversityQueryService>();
            Assert.Throws<AccountingImportException>(() => new IndustryResearchReadSourceStage(query).Execute(Request(path)));
            query.DidNotReceiveWithAnyArgs().GetUniversityKey(default!);
        }
        finally { File.Delete(path); File.Delete(path + ".manifest.json"); }
    }

    [Fact]
    public void Ambiguous_school_is_structured_read_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "研1", [Headers, Row()]);
        try
        {
            var query = Substitute.For<IUniversityQueryService>();
            query.GetUniversityKey("0001").Returns(_ => throw new InvalidOperationException("multiple"));
            var ex = Assert.Throws<AccountingImportException>(() => new IndustryResearchReadSourceStage(query).Execute(Request(path)));
            Assert.Contains(ex.Issues, x => x.Code == "UniversityLookupUnavailable");
        }
        finally { File.Delete(path); File.Delete(path + ".manifest.json"); }
    }

    [Fact]
    public void Read_source_materializes_snapshot_without_institutional_evaluation_api()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教.xlsx", "研1", [Headers, Row(), Row()]);
        try
        {
            var query = Substitute.For<IUniversityQueryService>();
            query.GetUniversityKey("0001").Returns(new UniversityKeyDto("KNOWN", "School"));
            var source = new IndustryResearchReadSourceStage(query).Execute(Request(path));
            Assert.Equal("KNOWN", source.UniversityKeys["0001"]);
            query.Received(1).GetUniversityKey("0001");
            query.DidNotReceiveWithAnyArgs().GetUniversityKeyByNormalizedId(default!);
        }
        finally { File.Delete(path); File.Delete(path + ".manifest.json"); }
    }
}
