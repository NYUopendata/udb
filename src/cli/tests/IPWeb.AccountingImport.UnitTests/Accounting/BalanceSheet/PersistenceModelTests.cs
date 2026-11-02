using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed partial class PersistenceModelTests
{

    [Fact]
    public void Balance_sheet_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(BalanceSheetDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "BALANCE_SHEET_KEY",
            "BALANCE_SHEET_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "LIABILITIES",
            "ASSETS",
            "BALANCE_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Balance_sheet_data_table_uses_database_column_shape()
    {
        var row = new BalanceSheetDataModel(
            RPT_SEQ: 0,
            BALANCE_SHEET_KEY: "1",
            BALANCE_SHEET_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            LIABILITIES: 10,
            ASSETS: 20,
            BALANCE_PERCENT: 50,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/23 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = BalanceSheetDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_BALANCE_SHEET", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "BALANCE_SHEET_KEY",
            "BALANCE_SHEET_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "LIABILITIES",
            "ASSETS",
            "BALANCE_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
    }

    [Fact]
    public void Sql_balance_sheet_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlBalanceSheetPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 23, 12, 0, 0));
        var plan = new BalanceSheetWritePlan(
            "ACCOUNTING_BALANCE_SHEET",
            DryRun: false,
            "Legacy",
            [
                new BalanceSheetWritePlanRow(
                    RptSeq: 0,
                    TemporaryBalanceSheetKey: "DRYRUN-BALANCE-SHEET-000001",
                    BalanceSheetSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    Liabilities: 10,
                    Assets: 20,
                    BalancePercent: 50,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-3",
            DryRun: false,
            OutputFormat: "json",
            SourceManifestPath: null,
            Target: ReportPersistenceTarget.Mssql,
            OutputPath: null);

        var result = persistence.Commit(plan, request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.NotNull(context.LastBulkTable);
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["BALANCE_SHEET_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("2026/04/23 12:00:00", context.LastBulkTable.Rows[0]["TRX_DATE"]);
    }
}
