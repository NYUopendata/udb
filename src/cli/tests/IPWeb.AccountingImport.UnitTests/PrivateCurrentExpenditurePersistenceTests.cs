using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCurrentExpenditurePersistenceTests
{
    [Fact]
    public void Private_current_expenditure_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(PrivateCurrentExpenditureDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "CURRENT_EXPENDITURE_KEY",
            "CURRENT_EXPENDITURE_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "CURRENT_EXPENDITURE_TYPE",
            "NT",
            "EXPENDITURE_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Private_current_expenditure_data_table_uses_database_column_shape()
    {
        var row = new PrivateCurrentExpenditureDataModel(
            RPT_SEQ: 0,
            CURRENT_EXPENDITURE_KEY: "1",
            CURRENT_EXPENDITURE_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            CURRENT_EXPENDITURE_TYPE: "PERSONNEL",
            NT: 1000m,
            EXPENDITURE_PERCENT: 58.33m,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: new DateTime(2026, 4, 24, 12, 0, 0),
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = PrivateCurrentExpenditureDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "CURRENT_EXPENDITURE_KEY",
            "CURRENT_EXPENDITURE_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "CURRENT_EXPENDITURE_TYPE",
            "NT",
            "EXPENDITURE_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal("N", table.Rows[0]["ACTIVE"]);
    }

    [Fact]
    public void Sql_private_current_expenditure_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlPrivateCurrentExpenditurePersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new PrivateCurrentExpenditureWritePlan(
            "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE",
            DryRun: false,
            "Legacy",
            [
                new PrivateCurrentExpenditureWritePlanRow(
                    RptSeq: 0,
                    TemporaryCurrentExpenditureKey: "DRYRUN-PRIVATE-CURRENT-EXPENDITURE-000001",
                    CurrentExpenditureSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    CurrentExpenditureType: "PERSONNEL",
                    Nt: 1000m,
                    ExpenditurePercent: 58.33m,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-7",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["CURRENT_EXPENDITURE_KEY"]);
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
