using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedCreationWriterTests
{
    [Fact]
    public async Task Committed_creation_has_matching_form_and_immutable_audit_snapshot()
    {
        var resource = "r" + Guid.NewGuid().ToString("N") + new string('a', 30);
        var actor = Actor();
        var request = Request(resource, Guid.NewGuid());
        await using var connection = await Database().OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var key = await new LegacyFormCreationWriter().CreateAsync(connection, transaction, actor, 7, request, "catalog-revision-fixture", Sequence());
        await transaction.CommitAsync();
        await using var reopened = await Database().OpenAsync();
        using var query = new SqlCommand("""
            SELECT f.QA_OPENDATA_STAT_SERIAL_KEY,f.RESOURCE_ID,f.DISPLAY_ORDER,f.CHECK_STATUS,f.ROW_VERSION,
                f.CREATED_AT_UTC,f.UPDATED_AT_UTC,l.TRX_MODE,l.ACTOR_ISSUER,l.ACTOR_SUBJECT,l.REQUEST_ID,
                l.BEFORE_VERSION,l.AFTER_VERSION,l.CLOSE_REASON,l.RESOURCE_ID,l.DISPLAY_ORDER,
                l.CREATED_AT_UTC,l.UPDATED_AT_UTC,l.OCCURRED_AT_UTC,l.TRX_USER_SERIAL_KEY,l.QA_OPENDATA_STAT_SERIAL_KEY,
                l.CATALOG_REVISION
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.QA_OPENDATA_STAT_KEY=@key
            """, reopened);
        query.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.True(found);
        Assert.Equal(12, key.Length);
        Assert.Equal(1, reader.GetInt32(0));
        Assert.Equal(resource, reader.GetString(1));
        Assert.Equal(7, reader.GetInt32(2));
        Assert.Equal("Processing", reader.GetString(3));
        Assert.Equal(reader.GetDateTime(5), reader.GetDateTime(6));
        Assert.Equal("Add", reader.GetString(7));
        Assert.Equal(actor.Issuer, reader.GetString(8));
        Assert.Equal("catalog-revision-fixture", reader.GetString(21));
        Assert.Equal(actor.Subject, reader.GetGuid(9));
        Assert.Equal(request.RequestId, reader.GetGuid(10));
        Assert.True(reader.IsDBNull(11));
        Assert.Equal((byte[])reader[4], (byte[])reader[12]);
        Assert.True(reader.IsDBNull(13));
        Assert.Equal(resource, reader.GetString(14));
        Assert.Equal(7, reader.GetInt32(15));
        Assert.Equal(reader.GetDateTime(5), reader.GetDateTime(16));
        Assert.Equal(reader.GetDateTime(5), reader.GetDateTime(17));
        Assert.Equal(reader.GetDateTime(5), reader.GetDateTime(18));
        Assert.Equal(7, reader.GetInt32(19));
        Assert.Equal(1, reader.GetInt32(20));
    }

    [Fact]
    public async Task Audit_insert_failure_rolls_back_form_audit_and_sequence_reservation()
    {
        var resource = Required("VERIFICATION_CONSOLIDATED_FAULT_RESOURCE");
        await using var connection = await Database().OpenAsync();
        var before = await SequenceValue(connection);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var error = await Record.ExceptionAsync(() => new LegacyFormCreationWriter().CreateAsync(
            connection, transaction, Actor(), 7, Request(resource, null), "catalog-revision-fixture", Sequence()));
        // XACT_ABORT may have already rolled back the transaction after the audit trigger's THROW.
        if (transaction.Connection is not null) await transaction.RollbackAsync();
        var after = await SequenceValue(connection);
        using var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=@period AND RESOURCE_ID=@resource)
                 + (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period AND RESOURCE_ID=@resource)
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = Catalog();
        query.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resource;
        var rows = await query.ExecuteScalarAsync();
        var sql = Assert.IsType<SqlException>(error);
        Assert.Equal(51036, sql.Number);
        Assert.Equal(before, after);
        Assert.Equal(0, rows);
    }

    private ReportConfigCreationWrite Request(string resource, Guid? request)
    {
        var encoded = new LegacyResourceIdentifier().Encode(Catalog());
        // Each committed fixture uses its own report/stage business key, independent of test order.
        var report = new LegacyResourceIdentifier().Encode(Required(request is null
            ? "VERIFICATION_CONSOLIDATED_FAULT_REPORT" : "VERIFICATION_CONSOLIDATED_HTTP_REPORT"));
        return new("verificationPeriods/" + encoded + "/reportConfigs/" + resource, report,
            "second", 7, request);
    }

    private VerificationActor Actor() => new("fixture-issuer", Guid.NewGuid(), Catalog());
    private string Catalog() => Required("VERIFICATION_CONSOLIDATED_CATALOG");
    private string Sequence() => Required("VERIFICATION_CONSOLIDATED_SEQUENCE");
    private string Required(string name) => Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException("Guarded fixture variable required: " + name);
    private LegacyConsolidatedSqlDatabase Database() => new(Required("VERIFICATION_CONSOLIDATED_CONNECTION"), Required("VERIFICATION_SQL_MACHINE"));
    private async Task<long> SequenceValue(SqlConnection connection)
    {
        using var query = new SqlCommand("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID=@sequence", connection);
        query.Parameters.Add("@sequence", SqlDbType.VarChar, 20).Value = Sequence();
        return (long)(await query.ExecuteScalarAsync())!;
    }
}
