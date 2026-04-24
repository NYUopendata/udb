using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCapitalExpenditurePersistenceTests
{
    [Fact]
    public void Private_capital_expenditure_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(PrivateCapitalExpenditureDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "CAPITAL_EXPENDITURE_KEY",
            "CAPITAL_EXPENDITURE_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "CAPITAL_EXPENDITURE_TYPE",
            "NT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Private_capital_expenditure_data_table_uses_database_column_shape()
    {
        var row = new PrivateCapitalExpenditureDataModel(
            RPT_SEQ: 0,
            CAPITAL_EXPENDITURE_KEY: "1",
            CAPITAL_EXPENDITURE_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            CAPITAL_EXPENDITURE_TYPE: "LIBEARY",
            NT: 900m,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: new DateTime(2026, 4, 24, 12, 0, 0),
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = PrivateCapitalExpenditureDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "CAPITAL_EXPENDITURE_KEY",
            "CAPITAL_EXPENDITURE_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "CAPITAL_EXPENDITURE_TYPE",
            "NT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal("LIBEARY", table.Rows[0]["CAPITAL_EXPENDITURE_TYPE"]);
    }

    [Fact]
    public void Sql_private_capital_expenditure_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlPrivateCapitalExpenditurePersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new PrivateCapitalExpenditureWritePlan(
            "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",
            DryRun: false,
            "Legacy",
            [
                new PrivateCapitalExpenditureWritePlanRow(
                    RptSeq: 0,
                    TemporaryCapitalExpenditureKey: "DRYRUN-PRIVATE-CAPITAL-EXPENDITURE-000001",
                    CapitalExpenditureSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    CapitalExpenditureType: "EQUIPMENT",
                    Nt: 1000m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-8",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["CAPITAL_EXPENDITURE_KEY"]);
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
