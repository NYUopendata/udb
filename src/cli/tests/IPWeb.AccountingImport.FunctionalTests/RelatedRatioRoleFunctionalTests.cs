using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class RelatedRatioRoleFunctionalTests
{
    /// <summary>T03：公開 trace 如實呈現 Rules 來源粒度與 Shape 四列展開。</summary>
    [Fact]
    public void Public_trace_counts_locate_expansion_in_shape()
    {
        var result = Import(new Persistence(), "2");
        Assert.True(result.Success);
        Assert.Equal(new[] { new StageTrace("ApplyBusinessRules",2,2), new StageTrace("ShapeTarget",2,8) },
            result.StageTraces.Where(t => t.Stage is "ApplyBusinessRules" or "ShapeTarget"));
        Assert.Equal(8, result.PreparedRowCount);
    }

    /// <summary>T08：前列合法後列非法，仍禁止提交任何部分資料。</summary>
    [Fact]
    public void Later_invalid_row_prevents_committing_earlier_valid_row()
    {
        var persistence = new Persistence();
        var result = Import(persistence, "bad");
        Assert.False(result.Success);
        Assert.Equal(0, persistence.Calls);
        Assert.Equal(new[] { "ReadSource", "Validate" }, result.StageTraces.Select(t => t.Stage));
    }

    private static RelatedRatioImportOutcome Import(Persistence persistence, string amount)
    {
        var path = TestWorkbookFactory.CreateWorkbook("related-ratio-role.xlsx", "財1-5", [
            ["年度", "學校代碼", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)", "營運活動淨現金流量占流動負債比率(%)"],
            ["113", "1", "1", "2", "3", "4"], ["114", "2", amount, "2", "3", "4"]]);
        return RelatedRatioImporter.CreateDefault(persistence, new Resolver()).Import(new(path,"財1-5",true,"json",null));
    }
    private sealed class Resolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => "KEY-" + id;
    }
    private sealed class Persistence : IRelatedRatioPersistence
    {
        public int Calls { get; private set; }
        public RelatedRatioPersistenceResult Commit(RelatedRatioWritePlan plan, ImportRequest request)
        {
            Calls++;
            return new("json", plan.TableName, plan.Rows.Count, plan.Rows.Count, null, false);
        }
    }
}
