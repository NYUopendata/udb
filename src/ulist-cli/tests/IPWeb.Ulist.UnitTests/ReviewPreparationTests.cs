using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;

namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewPreparationTests
{
    private const string SettingsJson = """
        {"schemaVersion":1,"decision":{"method":"choice","model":"fixture-classifier"},
        "remarks":{"method":"per-option","model":"fixture-remarks"}}
        """;
    private static ReviewScope Scope => new(115,"first","all",new[]{"b2","b1","b1"},2);
    private static ReviewRules Rules => new(1,"凍結合成準則",new Dictionary<string,string>{{"A","無誤"},{"D","錯字"},{"K","超長"}},
        new Dictionary<string,string>{{"A","無錯誤"},{"D","錯字規則"},{"K","字數規則"},{"REVIEW","需人工確認"}});
    private static ReviewCase[] Cases => [new(2,"b2","TVEDB","SYS_B_TEACHER_WRONG",115,"first","p115","u2","t2","私名","私ID","私校","私名 私ID 私校 舊研究","新研究😀","Y","N"),
        new(1,"b1","HEDB","SYS_B_TEACHER",115,"first","p115","u1","t1",null,null,null,"舊研究","研究 ","Y","N")];

    [Fact]
    public void ValidSettingsResolveDefaultsWithoutPerRunMethodArguments()
    {
        var s=ReviewPreparation.ParseSettings(SettingsJson);
        Assert.Equal("choice",s.Decision.Method); Assert.Equal("fixture-classifier",s.Decision.Model);
        Assert.Equal(new ReviewExecutionSettings(45,3,8),s.Execution);
    }
    [Theory]
    [InlineData("{}")]
    [InlineData("{\"schemaVersion\":1,\"schemaVersion\":1}")]
    [InlineData("{not-json")]
    public void MissingDuplicateOrMalformedSettingsRejected(string json)
        => Assert.Throws<ArgumentException>(()=>ReviewPreparation.ParseSettings(json));

    [Theory]
    [InlineData("version")]
    [InlineData("model-empty")]
    [InlineData("model-space")]
    [InlineData("model-placeholder")]
    [InlineData("unknown-method")]
    [InlineData("choice-threshold")]
    [InlineData("predicate-single")]
    [InlineData("predicate-low")]
    [InlineData("predicate-bool")]
    [InlineData("workers")]
    [InlineData("timeout")]
    [InlineData("attempts")]
    [InlineData("unknown-field")]
    [InlineData("unknown-nested")]
    public void InvalidSettingsNeverFallback(string variant)
    {
        var j=JsonNode.Parse(SettingsJson)!;
        switch(variant)
        {
            case "version":j["schemaVersion"]=2;break;
            case "model-empty":j["decision"]!["model"]="";break;
            case "model-space":j["decision"]!["model"]=" model ";break;
            case "model-placeholder":j["decision"]!["model"]="<模型>";break;
            case "unknown-method":j["decision"]!["method"]="auto";break;
            case "choice-threshold":j["decision"]!["threshold"]=0.8;break;
            case "predicate-single":j["decision"]!["method"]="predicate";j["decision"]!["threshold"]=0.8;j["remarks"]!["method"]="single";break;
            case "predicate-low":j["decision"]!["method"]="predicate";j["decision"]!["threshold"]=0.5;break;
            case "predicate-bool":j["decision"]!["method"]="predicate";j["decision"]!["threshold"]=true;break;
            case "workers":j["execution"]=new JsonObject{{"responsesWorkers",33}};break;
            case "timeout":j["execution"]=new JsonObject{{"timeoutSeconds",0}};break;
            case "attempts":j["execution"]=new JsonObject{{"maxAttempts",0}};break;
            case "unknown-field":j["secret"]="sensitive-marker";break;
            case "unknown-nested":j["decision"]!["secret"]="sensitive-marker";break;
        }
        var error=Assert.Throws<ArgumentException>(()=>ReviewPreparation.ParseSettings(j.ToJsonString()));
        Assert.DoesNotContain("sensitive-marker",error.Message);
    }

    [Fact]
    public void ImmutableSnapshotAndIdentityIgnoreInputOrderingButPreserveRawText()
    {
        var s=ReviewPreparation.ParseSettings(SettingsJson); var rows=Cases; var batches=new List<string>(Scope.BatchIds);
        var prepared=ReviewPreparation.Prepare(Scope with {BatchIds=batches},rows,s,Rules);
        var reordered=ReviewPreparation.Prepare(Scope,rows.Reverse(),s,Rules);
        Assert.Equal(prepared.RunKey,reordered.RunKey); Assert.Equal(64,prepared.RunKey.Length);
        Assert.Equal("研究 ",prepared.Cases[0].Source.CurrentText);
        Assert.Equal("[已隱去] [已隱去] [已隱去] 舊研究",prepared.Cases[1].ApiInput.PreviousExpertise);
        Assert.NotEqual(prepared.Cases[1].InputHash,prepared.Cases[1].ApiInputHash);
        rows[0]=rows[0] with {CurrentText="mutated"}; batches.Clear();
        Assert.Equal("新研究😀",prepared.Cases[1].Source.CurrentText); Assert.Contains("b1",prepared.ScopeJson);
        Assert.Throws<NotSupportedException>(()=>((IList<FrozenReviewCase>)prepared.Cases).Clear());
        var api=System.Text.Json.JsonSerializer.Serialize(prepared.Cases[1].ApiInput);
        Assert.DoesNotContain("t2",api); Assert.DoesNotContain("私名",api); Assert.DoesNotContain("Teacher",api);
    }

    [Theory]
    [InlineData("text")]
    [InlineData("rule")]
    [InlineData("model")]
    [InlineData("method")]
    public void SemanticChangesCreateDifferentRunKeys(string variant)
    {
        var s=ReviewPreparation.ParseSettings(SettingsJson); var rules=Rules; var rows=Cases;
        var original=ReviewPreparation.Prepare(Scope,rows,s,rules);
        if(variant=="text") rows[0]=rows[0] with {CurrentText="changed"};
        if(variant=="rule") rules=rules with {Context="changed"};
        if(variant=="model") s=s with {Decision=s.Decision with {Model="other-model"}};
        if(variant=="method") s=s with {Decision=new("predicate",s.Decision.Model,0.8)};
        Assert.NotEqual(original.RunKey,ReviewPreparation.Prepare(Scope,rows,s,rules).RunKey);
    }

    [Theory]
    [InlineData("count")]
    [InlineData("duplicate")]
    [InlineData("year")]
    [InlineData("section")]
    [InlineData("batch")]
    [InlineData("provider")]
    [InlineData("data-source")]
    [InlineData("period")]
    [InlineData("active")]
    [InlineData("checked")]
    public void InvalidCasesCannotBeSilentlyFiltered(string variant)
    {
        var rows=Cases;
        rows[0]=variant switch
        {
            "duplicate"=>rows[0] with {QcRptSeq=1}, "year"=>rows[0] with {Year=114},
            "section"=>rows[0] with {Section="third"}, "batch"=>rows[0] with {BatchId="outside"},
            "provider"=>rows[0] with {Provider="UNKNOWN"}, "data-source"=>rows[0] with {DataSource="UNKNOWN"},
            "period"=>rows[0] with {PeriodKey="another"}, "active"=>rows[0] with {Active="N"},
            "checked"=>rows[0] with {CheckStatus="Y"}, _=>rows[0]
        };
        Assert.Throws<ArgumentException>(()=>ReviewPreparation.Prepare(variant=="count"?Scope with {ExpectedCount=1}:Scope,rows,ReviewPreparation.ParseSettings(SettingsJson),Rules));
    }

    [Fact]
    public void FrozenSettingsRoundTripWithoutDeploymentFile()
    {
        var original=ReviewPreparation.ParseSettings(SettingsJson);
        var prepared=ReviewPreparation.Prepare(Scope,Cases,original,Rules);
        Assert.Equal(original,ReviewPreparation.ParseSettings(prepared.SettingsJson));
    }

    [Theory]
    [InlineData("year")]
    [InlineData("section")]
    [InlineData("source")]
    [InlineData("empty-batches")]
    [InlineData("blank-batch")]
    [InlineData("negative-count")]
    public void InvalidScopeRejected(string variant)
    {
        var scope=variant switch
        {
            "year"=>Scope with {Year=0}, "section"=>Scope with {Section="semester1"},
            "source"=>Scope with {Source="unknown"}, "empty-batches"=>Scope with {BatchIds=[]},
            "blank-batch"=>Scope with {BatchIds=[" "]}, _=>Scope with {ExpectedCount=-1}
        };
        Assert.Throws<ArgumentException>(()=>ReviewPreparation.Prepare(scope,Cases,ReviewPreparation.ParseSettings(SettingsJson),Rules));
    }

    [Fact]
    public void DeploymentFileIsRequiredAndChangesDoNotMutatePreparedSettings()
    {
        var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")); Directory.CreateDirectory(Path.Combine(path,"config"));
        try
        {
            Assert.Throws<ArgumentException>(()=>ReviewSettingsFile.Load(path));
            var file=Path.Combine(path,"config","expertise-review.json"); File.WriteAllText(file,SettingsJson);
            var prepared=ReviewPreparation.Prepare(Scope,Cases,ReviewSettingsFile.Load(path),Rules);
            File.WriteAllText(file,SettingsJson.Replace("fixture-classifier","new-model",StringComparison.Ordinal));
            Assert.Equal("new-model",ReviewSettingsFile.Load(path).Decision.Model);
            Assert.Contains("fixture-classifier",prepared.SettingsJson); Assert.DoesNotContain("new-model",prepared.SettingsJson);
        }
        finally {Directory.Delete(path,true);}
    }
    [Fact]
    public void DisplayMetadataIsFrozenAndExcludedFromApiInputWhileLegacyNullsKeepCanonicalShape()
    {
        var rows=Cases;var settings=ReviewPreparation.ParseSettings(SettingsJson);
        var original=ReviewPreparation.Prepare(Scope,rows,settings,Rules);
        var legacy=ReviewPreparation.CanonicalJson(rows[0]);
        Assert.DoesNotContain("unitName",legacy);Assert.DoesNotContain("universityCode",legacy);
        rows[0]=rows[0] with{UnitName="frozen-unit",UniversityCode="001"};
        var changed=ReviewPreparation.Prepare(Scope,rows,settings,Rules);
        Assert.NotEqual(original.RunKey,changed.RunKey);
        Assert.Equal(original.Cases[1].ApiInputHash,changed.Cases[1].ApiInputHash);
        Assert.Equal("frozen-unit",changed.Cases[1].Source.UnitName);
        var roundtrip=System.Text.Json.JsonSerializer.Deserialize<ReviewCase>(legacy,new System.Text.Json.JsonSerializerOptions{PropertyNamingPolicy=System.Text.Json.JsonNamingPolicy.CamelCase})!;
        Assert.Equal(legacy,ReviewPreparation.CanonicalJson(roundtrip));
    }

}
