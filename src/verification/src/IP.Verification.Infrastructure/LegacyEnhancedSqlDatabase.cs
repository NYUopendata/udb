using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// The legacy-first adapter is restricted to the separately marked writable local fixture.
public sealed class LegacyEnhancedSqlDatabase
{
    private const string DatabaseName = "VerificationLegacyEnhanced";
    private readonly string connectionString;
    private readonly string expectedMachine;

    public LegacyEnhancedSqlDatabase(string connectionString, string expectedMachine)
    {
        SqlConnectionStringBuilder settings;
        try { settings = new(connectionString); }
        catch (ArgumentException) { throw new InvalidOperationException("Invalid legacy-enhanced SQL configuration."); }
        if (settings.DataSource != "127.0.0.1,14339" || settings.InitialCatalog != DatabaseName ||
            settings.UserID != "verification_migration" || settings.IntegratedSecurity || settings.UserInstance ||
            settings.AttachDBFilename.Length != 0 || settings.FailoverPartner.Length != 0 ||
            string.IsNullOrWhiteSpace(expectedMachine))
            throw new InvalidOperationException("SQL target is outside the authorized legacy-enhanced database.");
        this.connectionString = settings.ConnectionString;
        this.expectedMachine = expectedMachine;
    }

    public async Task<SqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT DB_NAME(), CONVERT(nvarchar(128),SERVERPROPERTY('MachineName')),
                    CONVERT(nvarchar(20),DATABASEPROPERTYEX(DB_NAME(),'Updateability')),
                    CONVERT(nvarchar(128),(SELECT value FROM sys.extended_properties
                        WHERE class=0 AND name='udb.verification.purpose'))
                """;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken) || reader.GetString(0) != DatabaseName ||
                reader.GetString(1) != expectedMachine || reader.GetString(2) != "READ_WRITE" ||
                reader.IsDBNull(3) || reader.GetString(3) != "legacy-enhanced-sandbox")
                throw new InvalidOperationException("Legacy-enhanced SQL identity or database state mismatch.");
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
