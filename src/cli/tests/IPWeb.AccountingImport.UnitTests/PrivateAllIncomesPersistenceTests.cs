using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateAllIncomesPersistenceTests
{
    [Fact]
    public void Private_all_incomes_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(PrivateAllIncomesDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "PRIVATE_ALL_INCOMES_KEY",
            "PRIVATE_ALL_INCOMES_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "INCOMES_TYPE",
            "NT",
            "INCOMES_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Private_all_incomes_data_table_uses_database_column_shape()
    {
        var row = new PrivateAllIncomesDataModel(
            RPT_SEQ: 0,
            PRIVATE_ALL_INCOMES_KEY: "1",
            PRIVATE_ALL_INCOMES_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            INCOMES_TYPE: "TUITION",
            NT: 1000m,
            INCOMES_PERCENT: 16.69m,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: new DateTime(2026, 4, 24, 12, 0, 0),
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = PrivateAllIncomesDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_PRIVATE_ALL_INCOMES", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "PRIVATE_ALL_INCOMES_KEY",
            "PRIVATE_ALL_INCOMES_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "INCOMES_TYPE",
            "NT",
            "INCOMES_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal("N", table.Rows[0]["ACTIVE"]);
    }

    [Fact]
    public void Sql_private_all_incomes_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlPrivateAllIncomesPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new PrivateAllIncomesWritePlan(
            "ACCOUNTING_PRIVATE_ALL_INCOMES",
            DryRun: false,
            "Legacy",
            [
                new PrivateAllIncomesWritePlanRow(
                    RptSeq: 0,
                    TemporaryPrivateAllIncomesKey: "DRYRUN-PRIVATE-ALL-INCOMES-000001",
                    PrivateAllIncomesSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    IncomesType: "TUITION",
                    Nt: 1000m,
                    IncomesPercent: 16.69m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-6",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["PRIVATE_ALL_INCOMES_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("N", context.LastBulkTable.Rows[0]["ACTIVE"]);
        Assert.Equal(new DateTime(2026, 4, 24, 12, 0, 0), context.LastBulkTable.Rows[0]["TRX_DATE"]);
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
