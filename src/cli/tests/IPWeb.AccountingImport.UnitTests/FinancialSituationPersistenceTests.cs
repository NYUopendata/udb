using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class FinancialSituationPersistenceTests
{
    [Fact]
    public void Financial_situation_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(FinancialSituationDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Financial_situation_data_table_uses_database_column_shape()
    {
        var row = new FinancialSituationDataModel(
            RPT_SEQ: 0,
            FINANCIAL_SITUATION_KEY: "1",
            FINANCIAL_SITUATION_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            AUDIT_RANGE: "112、113",
            SITUATION: "TRACE",
            FACTOR: "已改善完畢",
            COUNT: 0,
            RESULT: null,
            COMMENT: null,
            HAVE_DATA: "Y",
            ACTIVE: "T",
            TRX_DATE: new DateTime(2026, 4, 24, 12, 0, 0),
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = FinancialSituationDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_FINANCIAL_SITUATION", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(DBNull.Value, table.Rows[0]["RESULT"]);
        Assert.Equal(DBNull.Value, table.Rows[0]["COMMENT"]);
        Assert.Equal("T", table.Rows[0]["ACTIVE"]);
    }

    [Fact]
    public void Sql_financial_situation_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlFinancialSituationPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new FinancialSituationWritePlan(
            "ACCOUNTING_FINANCIAL_SITUATION",
            DryRun: false,
            "Legacy",
            [
                new FinancialSituationWritePlanRow(
                    RptSeq: 0,
                    TemporaryFinancialSituationKey: "DRYRUN-FINANCIAL-SITUATION-000001",
                    FinancialSituationSerialKey: 1,
                    Year: 113,
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    AuditRange: "112、113",
                    Situation: "TRACE",
                    Factor: "已改善完畢",
                    Count: 0,
                    Result: null,
                    Comment: null,
                    HaveData: "Y",
                    Active: "T",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財1-6-113年度查核(已更新至115年3月)",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["FINANCIAL_SITUATION_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("T", context.LastBulkTable.Rows[0]["ACTIVE"]);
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
