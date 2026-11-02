using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed partial class PersistenceModelTests
{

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
}
