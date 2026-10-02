using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCapitalExpenditureRoleFunctionalTests
{
    /// <summary>T03：公開 trace 如實呈現 Rules 來源粒度與 Shape 七列展開。</summary>
    [Fact]
    public void Public_trace_counts_locate_expansion_in_shape()
    {
        var result = Import(new Persistence(), "2");
        Assert.True(result.Success);
        Assert.Equal(new[] { new StageTrace("ApplyBusinessRules",2,2), new StageTrace("ShapeTarget",2,14) },
            result.StageTraces.Where(t => t.Stage is "ApplyBusinessRules" or "ShapeTarget"));
        Assert.Equal(14, result.PreparedRowCount);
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

    private static PrivateCapitalExpenditureImportOutcome Import(Persistence persistence, string amount)
    {
        var path = TestWorkbookFactory.CreateWorkbook("private-capital-expenditure-role.xlsx", "財2-8", [
            ["學年度", "學校代碼", "機械儀器及設備", "圖書及博物", "無形資產", "土地及土地改良物", "房屋及建築", "其他動產及不動產", "合計"],
            ["113", "1", "1", "2", "3", "4", "5", "6", "7"],
            ["114", "2", amount, "2", "3", "4", "5", "6", "7"]]);
        return PrivateCapitalExpenditureImporter.CreateDefault(persistence, new Resolver()).Import(new(path,"財2-8",true,"json",null));
    }
    private sealed class Resolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => "KEY-" + id;
    }
    private sealed class Persistence : IPrivateCapitalExpenditurePersistence
    {
        public int Calls { get; private set; }
        public PrivateCapitalExpenditurePersistenceResult Commit(PrivateCapitalExpenditureWritePlan plan, ImportRequest request)
        {
            Calls++;
            return new("json", plan.TableName, plan.Rows.Count, plan.Rows.Count, null, false);
        }
    }
}
