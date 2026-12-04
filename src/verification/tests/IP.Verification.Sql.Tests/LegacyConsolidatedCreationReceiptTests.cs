using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedCreationReceiptTests
{
    [Fact]
    public async Task Replay_preserves_original_create_snapshot_after_current_form_changes()
    {
        await using var fixture = await Seed();
        using var query = fixture.Command("SELECT ROW_VERSION,CREATED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key");
        byte[] version;
        DateTime created;
        await using (var reader = await query.ExecuteReaderAsync())
        {
            await reader.ReadAsync();
            version = (byte[])reader[0];
            created = reader.GetDateTime(1);
        }
        using var change = fixture.Command("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET DISPLAY_ORDER=99,CHECK_STATUS=N'Finished',QA_OPENDATA_STAT_SERIAL_KEY=2,UPDATED_AT_UTC=DATEADD(minute,1,SYSUTCDATETIME()) WHERE QA_OPENDATA_STAT_KEY=@key");
        await change.ExecuteNonQueryAsync();
        var result = await Replay(fixture, fixture.Actor, fixture.Request);
        Assert.NotNull(result);
        Assert.Equal(ConfigCreateStatus.Replayed, result.Status);
        Assert.NotNull(result.Resource);
        Assert.Equal(fixture.Request.Name, result.Resource.Name);
        Assert.Equal(fixture.Request.ReportId, result.Resource.ReportId);
        Assert.Equal("first", result.Resource.Stage);
        Assert.Equal("OPEN", result.Resource.State);
        Assert.Equal(7, result.Resource.DisplayOrder);
        Assert.Equal("\"" + Convert.ToBase64String(version) + "\"", result.Resource.ETag);
        Assert.Equal(new DateTimeOffset(DateTime.SpecifyKind(created, DateTimeKind.Utc)), result.Resource.CreateTime);
        Assert.Equal(result.Resource.CreateTime, result.Resource.UpdateTime);
    }

    [Fact]
    public async Task Same_request_for_a_different_resource_is_rejected_within_the_period()
    {
        await using var fixture = await Seed();
        var changed = fixture.Request with { Name = fixture.Request.Parent + "/reportConfigs/another" };
        var result = await Replay(fixture, fixture.Actor, changed);
        Assert.NotNull(result);
        Assert.Equal(ConfigCreateStatus.RequestIdReused, result.Status);
        Assert.Null(result.Resource);
    }

    [Fact]
    public async Task Another_subject_cannot_obtain_the_creation_receipt()
    {
        await using var fixture = await Seed();
        var result = await Replay(fixture, fixture.Actor with { Subject = Guid.NewGuid() }, fixture.Request);
        Assert.Null(result);
    }

    [Fact]
    public async Task Issuer_trailing_space_cannot_match_another_issuer_receipt()
    {
        await using var fixture = await Seed();
        var result = await Replay(fixture, fixture.Actor with { Issuer = fixture.Actor.Issuer + " " }, fixture.Request);
        Assert.Null(result);
    }

    [Fact]
    public async Task Expired_creation_receipt_is_not_replayed_and_history_remains()
    {
        await using var fixture = await Seed();
        var historical = fixture.Request with { RequestId = Guid.NewGuid() };
        var historyKey = Guid.NewGuid().ToString("N")[..12];
        using var seed = fixture.Command("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                 CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                 LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,
                 BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
            SELECT @historyKey,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,@request,
                BEFORE_VERSION,AFTER_VERSION,DATEADD(day,-1,SYSUTCDATETIME()),RESOURCE_ID,DISPLAY_ORDER,
                DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,-1,SYSUTCDATETIME())
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@key;
            """);
        seed.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = historical.RequestId!.Value;
        seed.Parameters.Add("@historyKey", SqlDbType.NVarChar, 12).Value = historyKey;
        await seed.ExecuteNonQueryAsync();
        var result = await Replay(fixture, fixture.Actor, historical);
        using var query = fixture.Command("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@historyKey AND REQUEST_ID=@request");
        query.Parameters.Add("@historyKey", SqlDbType.NVarChar, 12).Value = historyKey;
        query.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = historical.RequestId.Value;
        var historyCount = await query.ExecuteScalarAsync();
        Assert.Null(result);
        Assert.Equal(1, historyCount);
    }

    private Task<ConfigCreateResult?> Replay(Fixture fixture, VerificationActor actor, ReportConfigCreationWrite request) =>
        new LegacyFormCreationReceiptReader(TimeSpan.FromMinutes(5)).ReadAsync(fixture.Connection, fixture.Transaction, actor, request);

    private async Task<Fixture> Seed()
    {
        var database = new LegacyConsolidatedSqlDatabase(Required("VERIFICATION_CONSOLIDATED_CONNECTION"), Required("VERIFICATION_SQL_MACHINE"));
        var connection = await database.OpenAsync();
        var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            // Primitive-only fixture: no catalogue acceptance is asserted; all rows roll back.
            var period = new LegacyResourceIdentifier().Encode(Guid.NewGuid().ToString("N")[..12]);
            var request = new ReportConfigCreationWrite("verificationPeriods/" + period + "/reportConfigs/example", period, "first", 7, Guid.NewGuid());
            var actor = new VerificationActor("fixture-issuer", Guid.NewGuid(), "WI06");
            var key = await new LegacyFormCreationWriter().CreateAsync(connection, transaction, actor, 1, request, "catalog-revision-fixture", Required("VERIFICATION_CONSOLIDATED_SEQUENCE"));
            return new(connection, transaction, actor, request, key);
        }
        catch
        {
            await transaction.DisposeAsync();
            await connection.DisposeAsync();
            throw;
        }
    }

    private string Required(string name) => Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException("Guarded SQL fixture required.");
    private sealed record Fixture(SqlConnection Connection, SqlTransaction Transaction, VerificationActor Actor,
        ReportConfigCreationWrite Request, string Key) : IAsyncDisposable
    {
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
