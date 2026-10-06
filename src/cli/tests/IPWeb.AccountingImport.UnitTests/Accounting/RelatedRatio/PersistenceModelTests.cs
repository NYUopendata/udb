using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed partial class PersistenceModelTests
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
}
