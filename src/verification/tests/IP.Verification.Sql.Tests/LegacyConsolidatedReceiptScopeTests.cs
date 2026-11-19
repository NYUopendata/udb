using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedReceiptScopeTests
{
    [Fact]
    public async Task Another_subject_cannot_replay_a_close_receipt()
    {
        await using var fixture = await CreateFixture(false);
        var result = await Replay(fixture, new VerificationActor("fixture-issuer", Guid.NewGuid(), "WI06"));
        Assert.Equal("PreconditionFailed", result.Status);
        Assert.Null(result.Version);
        Assert.Null(result.Serial);
    }

    [Fact]
    public async Task Issuer_with_trailing_space_cannot_replay_another_issuers_receipt()
    {
        await using var fixture = await CreateFixture(false);
        var result = await Replay(fixture, new VerificationActor("fixture-issuer ", fixture.Subject, "WI06"));
        Assert.Equal("PreconditionFailed", result.Status);
        Assert.Null(result.Version);
        Assert.Null(result.Serial);
    }

    [Fact]
    public async Task Expired_receipt_cannot_turn_stale_close_into_success_and_history_remains()
    {
        await using var fixture = await CreateFixture(true);
        var result = await Replay(fixture, new VerificationActor("fixture-issuer", fixture.Subject, "WI06"));
        using var query = fixture.Command("""
            SELECT f.QA_OPENDATA_STAT_SERIAL_KEY,COUNT(l.RPT_SEQ)
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.QA_OPENDATA_STAT_KEY=@key GROUP BY f.QA_OPENDATA_STAT_SERIAL_KEY
            """);
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Equal("PreconditionFailed", result.Status);
        Assert.Null(result.Version);
        Assert.True(found);
        Assert.Equal(2, reader.GetInt32(0));
        Assert.Equal(1, reader.GetInt32(1));
    }

    private Task<LegacyCloseOutcome> Replay(Fixture fixture, VerificationActor actor) =>
        new LegacyFormCloseCoordinator(TimeSpan.FromMinutes(5)).CloseAsync(fixture.Connection,
            fixture.Transaction, fixture.Key, new byte[8], actor, 1, "close", fixture.Request);

    private async Task<Fixture> CreateFixture(bool expired)
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var connection = await database.OpenAsync();
        var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var fixture = new Fixture(connection, transaction, Guid.NewGuid().ToString("N")[..12], Guid.NewGuid(), Guid.NewGuid());
        try
        {
            using var seed = fixture.Command("""
                DECLARE @occurred datetime2(7)=DATEADD(day,@days,SYSUTCDATETIME());
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                    PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,CLOSED_AT_UTC)
                VALUES(@key,2,@key,N'First',N'fixture',N'Finished',N'Y',N'2026/11/19 00:00:00',N'WI06',1,@occurred);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
                    (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                     CHECK_STATUS,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
                     LOCAL_HOST_IP,LOCAL_HOST_NAME,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,CLOSE_REASON,
                     BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC)
                SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
                    CHECK_STATUS,COMMENT,ACTIVE,'Update',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'','',
                    N'fixture-issuer',@subject,@request,N'close',0x0000000000000000,ROW_VERSION,@occurred
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key;
                """);
            seed.Parameters.Add("@days", SqlDbType.Int).Value = expired ? -1 : 0;
            seed.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = fixture.Subject;
            seed.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = fixture.Request;
            await seed.ExecuteNonQueryAsync();
            return fixture;
        }
        catch { await fixture.DisposeAsync(); throw; }
    }

    private sealed class Fixture(SqlConnection connection, SqlTransaction transaction, string key,
        Guid subject, Guid request) : IAsyncDisposable
    {
        public SqlConnection Connection { get; } = connection;
        public SqlTransaction Transaction { get; } = transaction;
        public string Key { get; } = key;
        public Guid Subject { get; } = subject;
        public Guid Request { get; } = request;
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
