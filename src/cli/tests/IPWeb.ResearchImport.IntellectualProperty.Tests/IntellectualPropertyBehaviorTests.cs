using System.Collections.Immutable;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ResearchImport.IntellectualProperty.Tests;

public sealed class IntellectualPropertyBehaviorTests
{
    private static readonly string[] Headers = ["年度", "學校代碼", "學校名稱", "代表單位", "方式", "科技部", "經濟部", "農委會", "內政部", "衛生福利部", "原子能委員會", "勞動部", "中研院", "故宮博物院", "其他部會", "不須繳交科發基金之金額"];
    private static readonly string[] Organizations = ["A", "B", "C", "D", "E", "H", "I", "J", "K", "L", "M"];
    private static AccountingSeedPipelineContext Context() => new(new ImportRequest("fixture.xlsx", null, true, "json", null));

    private static ImmutableArray<IntellectualPropertySourceRow> Group(int year = 113, string unit = "學校",
        string cash = "1.25", string shares = "0", string price = "0", string other = "0", string comment = "-", int start = 2)
    {
        var kinds = new[] { "現金金額", "股票股數", "股票股價", "其他項目說明", "其他合計金額" };
        var values = new[] { cash, shares, price, comment, other };
        return kinds.Select((k,i) => new IntellectualPropertySourceRow(start+i,
            new[] { year.ToString(), "0001", "測試大學", unit, k }.Concat(Enumerable.Repeat(values[i],11)).ToImmutableArray())).ToImmutableArray();
    }

    private static IntellectualPropertySource Source(ImmutableArray<IntellectualPropertySourceRow> rows)
        => new("/fixtures/高教-111-研4.xlsx", [.. Headers], rows,
            ImmutableDictionary<string,string?>.Empty.Add("0001", "U0001"));

    private static IntellectualPropertyRuled Rules(ImmutableArray<IntellectualPropertySourceRow> rows)
        => Success(new IntellectualPropertyApplyBusinessRulesStage(Context(),new()).Execute(new(Source(rows))));
    private static T Success<T>(ErrorCollection<T> result)
    {
        Assert.False(result.IsError, string.Join(";",result.Errors.Select(e=>e.Code+":"+e.Description)));
        return result.Value;
    }

    [Fact, Trait("BDD", "B01")]
    public void GivenCompleteGroup_WhenShaped_ThenFortyFourOrderedFactsPreserveValues()
    {
        var group = new IntellectualPropertyGroup(113,"0001","U0001","學校",
            Organizations.Select((o,i)=>new IntellectualPropertyOrganization(o,i+1,2,3.25m,4,"說明",[2,3,4,5,6])).ToImmutableArray());
        var result = Success(new IntellectualPropertyShapeTargetStage(Context()).Execute(new("HEDB",[group],[])));
        Assert.Equal(44,result.Rows.Length);
        for(var k=0;k<4;k++) for(var o=0;o<11;o++)
        {
            var row=result.Rows[k*11+o];
            Assert.Equal(new[]{"Cash","Shares","Price of shares","Other"}[k],row.Kind);
            Assert.Equal(Organizations[o],row.Organization);
            Assert.Equal(new[]{o+1m,2m,3.25m,4m}[k],row.Amount);
            Assert.Equal(k==3?"說明":"-",row.Comment);
        }
    }

    [Fact, Trait("BDD", "B02")]
    public void GivenTwoUnits_WhenGrouped_ThenNeitherOverwritesTheOther()
    {
        var groups=Rules(Group().AddRange(Group(unit:"學院",cash:"9",start:7))).Groups;
        Assert.Equal(2,groups.Length);
        Assert.Equal(1.25m,groups[0].Organizations[0].Cash);
        Assert.Equal(9m,groups[1].Organizations[0].Cash);
    }

    [Fact, Trait("BDD", "B03")]
    public void GivenTwoYears_WhenGrouped_ThenAmountsAndCommentsRemainSeparate()
    {
        var groups=Rules(Group(year:112,other:"1",comment:"前年度").AddRange(Group(other:"2",comment:"本年度",start:7))).Groups;
        Assert.Equal(new[]{112,113},groups.Select(g=>g.Year));
        Assert.Equal(new[]{"前年度","本年度"},groups.Select(g=>g.Organizations[0].OtherComment));
    }

    [Fact, Trait("BDD", "B04")]
    public void GivenOtherRowsBeforeCash_WhenGrouped_ThenNoAmountsDisappear()
    {
        var rows=Group(cash:"7",shares:"2",price:"3",other:"9",comment:"授權");
        var g=Assert.Single(Rules([rows[4],rows[3],rows[2],rows[0],rows[1]]).Groups);
        Assert.All(g.Organizations,o=>Assert.Equal((7m,2m,3m,9m,"授權"),(o.Cash,o.Shares,o.SharePrice,o.OtherAmount,o.OtherComment)));
    }

    [Theory, Trait("BDD", "B05")]
    [InlineData("")]
    [InlineData("-")]
    public void GivenOtherAmountWithoutComment_WhenChecked_ThenWarningDoesNotChangeValue(string comment)
    {
        var result=Rules(Group(other:"100",comment:comment));
        Assert.Equal(11,result.Warnings.Length);
        Assert.All(result.Warnings,w=>Assert.Equal("OtherDescriptionMissing",w.Code));
        Assert.All(result.Warnings,w=>Assert.Equal(new[]{5,6},w.SourceRows.ToArray()));
        Assert.All(result.Groups[0].Organizations,o=>Assert.Equal(100m,o.OtherAmount));
    }

    [Theory, Trait("BDD", "B06"), Trait("BDD", "B07")]
    [InlineData("10","0","SharesWithoutPrice")]
    [InlineData("0","2.5","PriceWithoutShares")]
    public void GivenStockMismatch_WhenChecked_ThenWarningsLocateSameGroup(string shares,string price,string code)
    {
        var result=Rules(Group(shares:shares,price:price));
        Assert.Equal(11,result.Warnings.Length);
        Assert.All(result.Warnings,w=>{
            Assert.Equal(code,w.Code); Assert.Equal((113,"0001","學校"),(w.Year,w.UniversityCode,w.RepresentativeUnit));
            Assert.Equal(new[]{3,4},w.SourceRows.ToArray());
        });
    }

    [Fact, Trait("BDD", "B08")]
    public void GivenZeroAmounts_WhenChecked_ThenNoWarningOrDroppedValues()
    {
        var result=Rules(Group(cash:"0"));
        Assert.Empty(result.Warnings); Assert.Equal(11,result.Groups[0].Organizations.Length);
    }

    [Fact, Trait("BDD", "B09")]
    public void GivenTextZeroComment_WhenChecked_ThenItIsNotMissing()
    {
        var result=Rules(Group(other:"100",comment:"0"));
        Assert.Empty(result.Warnings); Assert.Equal("0",result.Groups[0].Organizations[0].OtherComment);
    }

    [Theory, Trait("BDD", "B12")]
    [InlineData("missing","MissingMeasure")]
    [InlineData("duplicate","DuplicateMeasure")]
    [InlineData("unknown","UnknownKind")]
    public void GivenAmbiguousGroup_WhenChecked_ThenRejectWithoutSilentDefaults(string mutation,string expected)
    {
        var rows=Group();
        rows=mutation switch {
            "missing"=>rows.RemoveAt(2),
            "duplicate"=>rows.Add(rows[0] with { RowNumber=7 }),
            _=>rows.SetItem(0,rows[0] with { Cells=rows[0].Cells.SetItem(4,"未知方式") })
        };
        var result=new IntellectualPropertyApplyBusinessRulesStage(Context(),new()).Execute(new(Source(rows)));
        Assert.True(result.IsError); Assert.Contains(result.Errors,e=>e.Code==expected);
    }

    [Fact, Trait("BDD", "B13")]
    public void GivenFilenameYearDiffers_WhenGrouped_ThenCellYearWins()
        => Assert.Equal(113,Assert.Single(Rules(Group()).Groups).Year);

    [Fact, Trait("BDD", "B14")]
    public void GivenTvedbAliases_WhenGrouped_ThenFourMeasuresArePreserved()
    {
        var aliases=new[]{"現金金額","股票-股數","股票-股價","其他-項目說明","其他-合計金額"};
        var rows=Group().Select((r,i)=>r with { Cells=r.Cells.SetItem(4,aliases[i]) }).ToImmutableArray();
        var source=Source(rows) with { OriginalPath="/fixtures/技專-113.xlsx" };
        var result=Success(new IntellectualPropertyApplyBusinessRulesStage(Context(),new()).Execute(new(source)));
        Assert.Equal("TVEDB",result.DataSource); Assert.Single(result.Groups);
    }

    [Fact, Trait("BDD", "B15")]
    public void GivenSignedDecimal_WhenGrouped_ThenNotRoundedOrMultiplied()
    {
        var o=Rules(Group(cash:"-1.25",shares:"10",price:"2.50")).Groups[0].Organizations[0];
        Assert.Equal((-1.25m,10m,2.5m),(o.Cash,o.Shares,o.SharePrice));
    }

    [Fact, Trait("BDD", "B16")]
    public void GivenMissingHeader_WhenValidated_ThenReject()
    {
        var result=new IntellectualPropertyValidateStage(Context()).Execute(Source(Group()) with { Headers=[..Headers.Where(h=>h!="代表單位")] });
        Assert.True(result.IsError); Assert.Contains(result.Errors,e=>e.Code=="InvalidHeaders");
    }

    [Fact]
    public void GivenReorderedHeaders_WhenValidated_ThenNamesNotPositionsDefineFields()
    {
        var s=Source(Group());
        s=s with { Headers=s.Headers.Reverse().ToImmutableArray(), Rows=s.Rows.Select(r=>r with { Cells=r.Cells.Reverse().ToImmutableArray() }).ToImmutableArray() };
        var validated=Success(new IntellectualPropertyValidateStage(Context()).Execute(s));
        Assert.Single(Success(new IntellectualPropertyApplyBusinessRulesStage(Context(),new()).Execute(validated)).Groups);
    }

    [Theory]
    [InlineData("1.001","AmountPrecisionExceeded")]
    [InlineData("1000000000000000000","AmountCapacityExceeded")]
    public void GivenUnrepresentableAmount_WhenShaped_ThenRejectWithoutRounding(string text,string code)
    {
        var amount=decimal.Parse(text,System.Globalization.CultureInfo.InvariantCulture);
        var organization=new IntellectualPropertyOrganization("A",amount,0,0,0,"-",[2,3,4,5,6]);
        var group=new IntellectualPropertyGroup(113,"0001","U0001","學校",[organization]);
        var result=new IntellectualPropertyShapeTargetStage(Context()).Execute(new("HEDB",[group],[]));
        Assert.True(result.IsError); Assert.Contains(result.Errors,e=>e.Code==code);
    }

    [Fact]
    public void GivenSuccessfulRules_WhenCaptured_ThenWarningStateMatchesImmutableOutput()
    {
        var state=new IntellectualPropertyWarningState();
        var result=Success(new IntellectualPropertyApplyBusinessRulesStage(Context(),state).Execute(new(Source(Group(other:"1")))));
        Assert.Equal(11,state.Warnings.Length); Assert.Equal(result.Warnings,state.Warnings);
    }

    [Fact]
    public void GivenNoChangesToKernel_WhenSkeletonLoaded_ThenStageInterfacesCompile()
    {
        Assert.True(typeof(Infrastructure.Seed.DataPipeline.IReadSourceStage<ImportRequest,IntellectualPropertySource>)
            .IsAssignableFrom(typeof(IntellectualPropertyReadSourceStage)));
    }
}
