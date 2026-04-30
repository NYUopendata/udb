using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PersistenceModelTests
{
    [Fact]
    public void Related_ratio_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(RelatedRatioDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "RELATED_RATIO_KEY",
            "RELATED_RATIO_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "RATIO_TYPE",
            "ACCOUNTING_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Related_ratio_data_table_uses_database_column_shape()
    {
        var row = new RelatedRatioDataModel(
            RPT_SEQ: 0,
            RELATED_RATIO_KEY: "1",
            RELATED_RATIO_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "N/A",
            UNIVERSITY_KEY: "UT-0001",
            RATIO_TYPE: "TotalIncome",
            ACCOUNTING_PERCENT: 25,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/24 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = RelatedRatioDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_RELATED_RATIO", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "RELATED_RATIO_KEY",
            "RELATED_RATIO_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "RATIO_TYPE",
            "ACCOUNTING_PERCENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
    }

    [Fact]
    public void Sql_related_ratio_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlRelatedRatioPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = new RelatedRatioWritePlan(
            "ACCOUNTING_RELATED_RATIO",
            DryRun: false,
            "Legacy",
            [
                new RelatedRatioWritePlanRow(
                    RptSeq: 0,
                    TemporaryRelatedRatioKey: "DRYRUN-RELATED-RATIO-000001",
                    RelatedRatioSerialKey: 1,
                    Year: 113,
                    DataSource: "N/A",
                    UniversityKey: "UT-0001",
                    RatioType: "TotalIncome",
                    AccountingPercent: 25,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財1-5",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["RELATED_RATIO_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("2026/04/24 12:00:00", context.LastBulkTable.Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Web_address_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(WebAddressDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "WEB_ADDRESS_KEY",
            "WEB_ADDRESS_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "WEB_ADDRESS",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Web_address_data_table_uses_database_column_shape()
    {
        var row = new WebAddressDataModel(
            RPT_SEQ: 0,
            WEB_ADDRESS_KEY: "1",
            WEB_ADDRESS_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "N/A",
            UNIVERSITY_KEY: "UT-0001",
            WEB_ADDRESS: "https://public.example.edu",
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/23 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = WebAddressDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_WEB_ADDRESS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "WEB_ADDRESS_KEY",
            "WEB_ADDRESS_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "WEB_ADDRESS",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<System.Data.DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(113, table.Rows[0]["YEAR"]);
    }

    [Fact]
    public void Sql_web_address_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlWebAddressPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 23, 12, 0, 0));
        var plan = new WebAddressWritePlan(
            "ACCOUNTING_WEB_ADDRESS",
            DryRun: false,
            "Legacy",
            [
                new WebAddressWritePlanRow(
                    RptSeq: 0,
                    TemporaryWebAddressKey: "DRYRUN-WEB-ADDRESS-000001",
                    WebAddressSerialKey: 1,
                    Year: 113,
                    DataSource: "N/A",
                    UniversityKey: "UT-0001",
                    WebAddress: "https://public.example.edu",
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財1-4",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["WEB_ADDRESS_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("2026/04/23 12:00:00", context.LastBulkTable.Rows[0]["TRX_DATE"]);
    }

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

    [Fact]
    public void Cash_flows_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(CashFlowsStatementDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "CASH_FLOWS_KEY",
            "CASH_FLOWS_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AVAILABLE_FUNDS",
            "BUSINESS",
            "INVESTMENT",
            "FINANCING",
            "REMITTANCE_SPREAD",
            "TOTAL",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Cash_flows_data_table_uses_database_column_shape()
    {
        var row = new CashFlowsStatementDataModel(
            RPT_SEQ: 0,
            CASH_FLOWS_KEY: "1",
            CASH_FLOWS_SERIAL_KEY: 1,
            YEAR: 113,
            YEAR_TYPE: "SY",
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            AVAILABLE_FUNDS: 10,
            BUSINESS: 20,
            INVESTMENT: 30,
            FINANCING: 40,
            REMITTANCE_SPREAD: 50,
            TOTAL: 150,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/23 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = CashFlowsStatementDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_CASH_FLOWS_STATEMENT", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "CASH_FLOWS_KEY",
            "CASH_FLOWS_SERIAL_KEY",
            "YEAR",
            "YEAR_TYPE",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AVAILABLE_FUNDS",
            "BUSINESS",
            "INVESTMENT",
            "FINANCING",
            "REMITTANCE_SPREAD",
            "TOTAL",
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
    public void Commit_stage_delegates_to_persistence_port()
    {
        var persistence = new RecordingPersistence();
        var stage = new CommitStage(persistence);
        var plan = new CashFlowsWritePlan(
            "ACCOUNTING_CASH_FLOWS_STATEMENT",
            DryRun: true,
            "Passthrough",
            []);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-1",
            DryRun: true,
            OutputFormat: "json",
            SourceManifestPath: null,
            Target: ReportPersistenceTarget.Json,
            OutputPath: "out.json");

        var result = stage.Execute(new CashFlowsCommitInput(plan, request));

        Assert.Same(plan, persistence.LastWritePlan);
        Assert.Same(request, persistence.LastRequest);
        Assert.Equal("test", result.Persistence.Provider);
    }

    [Fact]
    public void Sql_persistence_allocates_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlCashFlowsPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 23, 12, 0, 0));
        var plan = new CashFlowsWritePlan(
            "ACCOUNTING_CASH_FLOWS_STATEMENT",
            DryRun: true,
            "Passthrough",
            [
                new CashFlowsWritePlanRow(
                    RptSeq: 0,
                    TemporaryCashFlowsKey: "DRYRUN-CASH-FLOWS-000001",
                    CashFlowsSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    AvailableFunds: 10,
                    Business: 20,
                    Investment: 30,
                    Financing: 40,
                    RemittanceSpread: 50,
                    Total: 150,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);
        var request = new ImportRequest(
            "input.xlsx",
            "財2-1",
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
        Assert.Equal("000000000001", context.LastBulkTable!.Rows[0]["CASH_FLOWS_KEY"]);
        Assert.Equal(0, context.LastBulkTable.Rows[0]["RPT_SEQ"]);
        Assert.Equal("2026/04/23 12:00:00", context.LastBulkTable.Rows[0]["TRX_DATE"]);
    }

    [Fact]
    public void Sql_persistence_does_not_commit_when_bulk_insert_fails()
    {
        var context = new RecordingDbContext { ThrowOnBulkInsert = true };
        var persistence = new SqlCashFlowsPersistence(
            new RecordingDbContextFactory(context),
            new StaticSysSequenceService(["000000000001"]),
            () => new DateTime(2026, 4, 23, 12, 0, 0));
        var plan = CreateSingleRowWritePlan();
        var request = new ImportRequest(
            "input.xlsx",
            "財2-1",
            DryRun: false,
            OutputFormat: "json",
            SourceManifestPath: null,
            Target: ReportPersistenceTarget.Mssql,
            OutputPath: null);

        Assert.Throws<InvalidOperationException>(() => persistence.Commit(plan, request));
        Assert.False(context.Committed);
        Assert.True(context.Disposed);
    }

    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"cash-flows-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonCashFlowsPersistence();
        var plan = CreateSingleRowWritePlan();
        var request = new ImportRequest(
            "input.xlsx",
            "財2-1",
            DryRun: true,
            OutputFormat: "json",
            SourceManifestPath: null,
            Target: ReportPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(plan, request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.Equal(1, result.PreparedRowCount);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.accounting.cash-flows.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("ACCOUNTING_CASH_FLOWS_STATEMENT", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("UT-0001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("universityKey").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    [Fact]
    public void Legacy_sys_sequence_key_formatter_matches_import_excel_hex_key_shape()
    {
        Assert.Equal("000000000001", LegacySysSequenceKey.Format(1));
        Assert.Equal("00000000000A", LegacySysSequenceKey.Format(10));
    }

    private static CashFlowsWritePlan CreateSingleRowWritePlan()
        => new(
            "ACCOUNTING_CASH_FLOWS_STATEMENT",
            DryRun: false,
            "Legacy",
            [
                new CashFlowsWritePlanRow(
                    RptSeq: 0,
                    TemporaryCashFlowsKey: "DRYRUN-CASH-FLOWS-000001",
                    CashFlowsSerialKey: 1,
                    Year: 113,
                    YearType: "SY",
                    DataSource: "ACCOUNTING",
                    UniversityKey: "UT-0001",
                    AvailableFunds: 10,
                    Business: 20,
                    Investment: 30,
                    Financing: 40,
                    RemittanceSpread: 50,
                    Total: 150,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1),
            ]);

    private sealed class RecordingPersistence : ICashFlowsPersistence
    {
        public CashFlowsWritePlan? LastWritePlan { get; private set; }

        public ImportRequest? LastRequest { get; private set; }

        public CashFlowsPersistenceResult Commit(CashFlowsWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            LastRequest = request;
            return new CashFlowsPersistenceResult("test", writePlan.TableName, 0, 0, null, false);
        }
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

        public bool Disposed { get; private set; }

        public bool ThrowOnBulkInsert { get; init; }

        public void BulkInsert(System.Data.DataTable table)
        {
            LastBulkTable = table;
            if (ThrowOnBulkInsert)
            {
                throw new InvalidOperationException("bulk insert failed");
            }
        }

        public void Commit()
        {
            Committed = true;
        }

        public void Dispose()
        {
            Disposed = true;
        }
    }

    private sealed class StaticSysSequenceService(IReadOnlyList<string> keys) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count) => keys.ToArray();
    }
}
