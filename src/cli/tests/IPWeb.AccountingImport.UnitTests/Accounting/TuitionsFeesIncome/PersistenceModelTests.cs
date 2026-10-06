using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed partial class PersistenceModelTests
{

    [Fact]
    public void Tuitions_fees_income_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(TuitionsFeesIncomeDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "INCOME_KEY",
            "INCOME_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "TUITION_INCOME",
            "TOTAL_INCOME",
            "INCOME_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Tuitions_fees_income_data_table_uses_database_column_shape()
    {
        var row = new TuitionsFeesIncomeDataModel(
            RPT_SEQ: 0,
            INCOME_KEY: "1",
            INCOME_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            TUITION_INCOME: 10,
            TOTAL_INCOME: 20,
            INCOME_PERCENT: 50,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/23 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = TuitionsFeesIncomeDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_TUITIONS_FEES_INCOME", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "INCOME_KEY",
            "INCOME_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "TUITION_INCOME",
            "TOTAL_INCOME",
            "INCOME_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Single(table.Rows);
        Assert.Equal("UT-0001", table.Rows[0]["UNIVERSITY_KEY"]);
    }

    [Fact]
    public void Sql_tuitions_fees_income_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlTuitionsFeesIncomePersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 23, 12, 0, 0));
        var plan = new TuitionsFeesIncomeWritePlan(
            "ACCOUNTING_TUITIONS_FEES_INCOME",
            DryRun: false,
            "Legacy",
            [
                new TuitionsFeesIncomeWritePlanRow(
                    RptSeq: 0,
                    TemporaryIncomeKey: "DRYRUN-INCOME-000001",
                    IncomeSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    TuitionIncome: 10,
                    TotalIncome: 20,
                    IncomePercent: 50,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-2",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["INCOME_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("2026/04/23 12:00:00", context.LastBulkTable.Rows[0]["TRX_DATE"]);
    }
}
