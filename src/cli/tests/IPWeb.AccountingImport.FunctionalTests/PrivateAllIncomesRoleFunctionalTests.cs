using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateAllIncomesRoleFunctionalTests
{
    /// <summary>T03：公開 trace 如實呈現 Rules 來源粒度與 Shape 八列展開。</summary>
    [Fact]
    public void Public_trace_counts_locate_expansion_in_shape()
    {
        var result = Import(new Persistence(), "2");
        Assert.True(result.Success);
        Assert.Equal(new[] { new StageTrace("ApplyBusinessRules",2,2), new StageTrace("ShapeTarget",2,16) },
            result.StageTraces.Where(t => t.Stage is "ApplyBusinessRules" or "ShapeTarget"));
        Assert.Equal(16, result.PreparedRowCount);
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

    private static PrivateAllIncomesImportOutcome Import(Persistence persistence, string amount)
    {
        var path = TestWorkbookFactory.CreateWorkbook("private-all-incomes-role.xlsx", "財2-6", [
            ["學年度", "學校代碼", "學雜費收入金額", "學雜費收入%", "推廣及產學收入金額", "推廣及產學收入%", "補助收入金額", "補助收入%", "受贈收入金額", "受贈收入%", "利息收入金額", "利息收入%", "投資、基金及附屬機構收益金額", "投資、基金及附屬機構收益%", "其他收入金額", "其他收入%", "合計金額", "合計%"],
            ["113", "1", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16"],
            ["114", "2", amount, "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16"]]);
        return PrivateAllIncomesImporter.CreateDefault(persistence, new Resolver()).Import(new(path,"財2-6",true,"json",null));
    }
    private sealed class Resolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => "KEY-" + id;
    }
    private sealed class Persistence : IPrivateAllIncomesPersistence
    {
        public int Calls { get; private set; }
        public PrivateAllIncomesPersistenceResult Commit(PrivateAllIncomesWritePlan plan, ImportRequest request)
        {
            Calls++;
            return new("json", plan.TableName, plan.Rows.Count, plan.Rows.Count, null, false);
        }
    }
}
