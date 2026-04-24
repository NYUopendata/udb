using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class BalanceOfPaymentsPersistenceTests
{
    [Fact]
    public void Balance_of_payments_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(BalanceOfPaymentsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "BALANCE_PAYMENTS_KEY",
            "BALANCE_PAYMENTS_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "INCOME",
            "EXPENDITURE",
            "SURPLUS_OR_DEFICIT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "ACCUMULATED_PROFIT_AND_LOSS",
        ], parameters);
    }

    [Fact]
    public void Balance_of_payments_data_table_uses_database_column_shape_without_year_type()
    {
        var row = new BalanceOfPaymentsDataModel(
            RPT_SEQ: 0,
            BALANCE_PAYMENTS_KEY: "1",
            BALANCE_PAYMENTS_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            INCOME: 1000m,
            EXPENDITURE: 900m,
            SURPLUS_OR_DEFICIT: 100m,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: new DateTime(2026, 4, 24, 12, 0, 0),
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1,
            ACCUMULATED_PROFIT_AND_LOSS: 500m);

        var table = BalanceOfPaymentsDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_BALANCE_OF_PAYMENTS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "BALANCE_PAYMENTS_KEY",
            "BALANCE_PAYMENTS_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "INCOME",
            "EXPENDITURE",
            "SURPLUS_OR_DEFICIT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "ACCUMULATED_PROFIT_AND_LOSS",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.DoesNotContain(table.Columns.Cast<System.Data.DataColumn>(), static column => column.ColumnName == "YEAR_TYPE");
    }

    [Fact]
    public void Sql_balance_of_payments_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlBalanceOfPaymentsPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new BalanceOfPaymentsWritePlan(
            "ACCOUNTING_BALANCE_OF_PAYMENTS",
            DryRun: false,
            "Legacy",
            [
                new BalanceOfPaymentsWritePlanRow(
                    RptSeq: 0,
                    TemporaryBalancePaymentsKey: "DRYRUN-BALANCE-OF-PAYMENTS-000001",
                    BalancePaymentsSerialKey: 1,
                    Year: 113,
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    Income: 1000m,
                    Expenditure: 900m,
                    SurplusOrDeficit: 100m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    AccumulatedProfitAndLoss: 500m),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-10",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["BALANCE_PAYMENTS_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal(500m, context.LastBulkTable.Rows[0]["ACCUMULATED_PROFIT_AND_LOSS"]);
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        public System.Data.IDbConnection Connection => throw new NotSupportedException();

        public System.Data.IDbTransaction Transaction => throw new NotSupportedException();

        public System.Data.DataTable? LastBulkTable { get; private set; }

        public bool Committed { get; private set; }

        public void BulkInsert(System.Data.DataTable table)
        {
            LastBulkTable = table;
        }

        public void Commit()
        {
            Committed = true;
        }

        public void Dispose()
        {
        }
    }

    private sealed class StaticSysSequenceService(IReadOnlyList<string> keys) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count) => keys.ToArray();
    }
}
