using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCurrentExpenditureRoleFunctionalTests
{
    /// <summary>T03：公開 trace 如實呈現 Rules 來源粒度與 Shape 十列展開。</summary>
    [Fact]
    public void Public_trace_counts_locate_expansion_in_shape()
    {
        var result = Import(new Persistence(), "2");
        Assert.True(result.Success);
        Assert.Equal(new[] { new StageTrace("ApplyBusinessRules",2,2), new StageTrace("ShapeTarget",2,20) },
            result.StageTraces.Where(t => t.Stage is "ApplyBusinessRules" or "ShapeTarget"));
        Assert.Equal(20, result.PreparedRowCount);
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

    private static PrivateCurrentExpenditureImportOutcome Import(Persistence persistence, string amount)
    {
        var path = TestWorkbookFactory.CreateWorkbook("private-current-expenditure-role.xlsx", "財2-7", [
            ["學年度", "學校代碼", "人事費支出(含退休撫卹+超額年金)金額", "人事費支出(含退休撫卹+超額年金)%", "業務費(不含折舊及攤銷)金額", "業務費(不含折舊及攤銷)%", "折舊及攤銷金額", "折舊及攤銷%", "獎學金支出金額", "獎學金支出%", "補助弱勢清寒學生之助學性支出金額", "補助弱勢清寒學生之助學性支出%", "建築物及設備之維護費用金額", "建築物及設備之維護費用%", "利息費用金額", "利息費用%", "各項投資、基金及附屬機構損失金額", "各項投資、基金及附屬機構損失%", "其他校務支出金額", "其他校務支出%", "合計金額", "合計%"],
            ["113", "1", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20"],
            ["114", "2", amount, "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20"]]);
        return PrivateCurrentExpenditureImporter.CreateDefault(persistence, new Resolver()).Import(new(path,"財2-7",true,"json",null));
    }
    private sealed class Resolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => "KEY-" + id;
    }
    private sealed class Persistence : IPrivateCurrentExpenditurePersistence
    {
        public int Calls { get; private set; }
        public PrivateCurrentExpenditurePersistenceResult Commit(PrivateCurrentExpenditureWritePlan plan, ImportRequest request)
        {
            Calls++;
            return new("json", plan.TableName, plan.Rows.Count, plan.Rows.Count, null, false);
        }
    }
}
