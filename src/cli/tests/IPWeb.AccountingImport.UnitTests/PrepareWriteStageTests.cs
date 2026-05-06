using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrepareWriteStageTests
{
    [Fact]
    public void Execute_creates_deterministic_write_plan_for_selected_commit_mode()
    {
        var stage = new PrepareWriteStage();
        var row = new CashFlowsRow(
            SourceRowNumber: 2,
            Year: 113,
            YearType: "SY",
            DataSource: "ACCOUNTING",
            UniversityId: "0001",
            UniversityKey: "0001",
            UniversityName: "測試大學",
            AvailableFunds: 10,
            Business: 20,
            Investment: 30,
            Financing: 40,
            RemittanceSpread: 50,
            Total: 140);

        var plan = stage.Execute(new PrepareWriteInput(
            new ShapedCashFlowsBatch(new CashFlowsBatch([row]), "Legacy"),
            DryRun: false));

        Assert.False(plan.DryRun);
        Assert.Equal("ACCOUNTING_CASH_FLOWS_STATEMENT", plan.TableName);
        Assert.Equal("Legacy", plan.UniversityResolutionMode);
        Assert.Equal("DRYRUN-CASH-FLOWS-000001", plan.Rows[0].TemporaryCashFlowsKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
    }
}
