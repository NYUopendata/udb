using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrepareWriteStageTests
{
    [Fact]
    public void Execute_creates_deterministic_dry_run_write_plan()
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

        var plan = stage.Execute(new ShapedCashFlowsBatch(new CashFlowsBatch([row]), "Passthrough"));

        Assert.True(plan.DryRun);
        Assert.Equal("ACCOUNTING_CASH_FLOWS_STATEMENT", plan.TableName);
        Assert.Equal("DRYRUN-CASH-FLOWS-000001", plan.Rows[0].TemporaryCashFlowsKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
    }
}
