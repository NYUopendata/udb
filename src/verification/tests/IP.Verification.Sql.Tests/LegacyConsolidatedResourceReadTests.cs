using System.Data;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedResourceReadTests
{
    [Fact]
    public void Encoded_legacy_key_preserves_case_and_unicode_without_aliasing()
    {
        var codec = new LegacyResourceIdentifier();
        var upper = codec.Encode("Ab校1");
        var lower = codec.Encode("ab校1");
        var decoded = codec.TryDecode(upper, out var original);
        Assert.True(decoded);
        Assert.Equal("Ab校1", original);
        Assert.NotEqual(upper, lower);
    }

    [Fact]
    public async Task Canonical_resource_reads_form_and_catalog_without_binding_tables()
    {
        await using var fixture = await CreateFixture();
        var id = new LegacyResourceIdentifier().Encode(fixture.Key);
        var periodId = new LegacyResourceIdentifier().Encode(fixture.CatalogKey);
        var name = $"verificationPeriods/{periodId}/reportConfigs/{id}";
        var result = await new LegacyFormResourceReader().ReadAsync(fixture.Connection, fixture.Transaction, name);
        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(periodId, result.ReportId);
        Assert.Equal("first", result.Stage);
        Assert.Equal("OPEN", result.State);
        Assert.Null(result.CreateTime);
        Assert.Null(result.UpdateTime);
    }

    [Fact]
    public async Task Orphan_catalog_reference_is_not_exposed_as_a_valid_resource()
    {
        await using var fixture = await CreateFixture();
        using var remove = fixture.Command("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET FORM_KEY=@key WHERE QA_OPENDATA_STAT_KEY=@key");
        await remove.ExecuteNonQueryAsync();
        var id = new LegacyResourceIdentifier().Encode(fixture.Key);
        var periodId = new LegacyResourceIdentifier().Encode(fixture.CatalogKey);
        var reader = new LegacyFormResourceReader();
        await Assert.ThrowsAsync<InvalidOperationException>(() => reader.ReadAsync(fixture.Connection,
            fixture.Transaction, $"verificationPeriods/{periodId}/reportConfigs/{id}"));
    }

    private async Task<Fixture> CreateFixture()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var connection = await database.OpenAsync();
        var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var fixture = new Fixture(connection, transaction, Guid.NewGuid().ToString("N")[..12]);
        try
        {
            using var seed = fixture.Command("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                    PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESOURCE_ID,CREATED_AT_UTC,UPDATED_AT_UTC)
                OUTPUT INSERTED.ROW_VERSION
                VALUES(@key,1,@catalog,N'First',@catalog,N'Processing',N'Y',N'2026/11/19 00:00:00',N'WI06',1,@resource,NULL,NULL)
                """);
            seed.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = new LegacyResourceIdentifier().Encode(fixture.Key);
            seed.Parameters.Add("@catalog", SqlDbType.NVarChar, 12).Value = fixture.CatalogKey;
            fixture.Version = (byte[])(await seed.ExecuteScalarAsync())!;
            return fixture;
        }
        catch { await fixture.DisposeAsync(); throw; }
    }

    private sealed class Fixture(SqlConnection connection, SqlTransaction transaction, string key) : IAsyncDisposable
    {
        public SqlConnection Connection { get; } = connection;
        public SqlTransaction Transaction { get; } = transaction;
        public string Key { get; } = key;
        public string CatalogKey { get; } = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG")
            ?? throw new InvalidOperationException("Guarded catalog fixture required.");
        public byte[] Version { get; set; } = [];
        public SqlCommand Command(string sql)
        {
            var command = new SqlCommand(sql, Connection, Transaction);
            command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = Key;
            return command;
        }
        public async ValueTask DisposeAsync()
        {
            await Transaction.RollbackAsync();
            await Transaction.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }
}
