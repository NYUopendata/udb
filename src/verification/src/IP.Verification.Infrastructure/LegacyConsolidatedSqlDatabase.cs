using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Local consolidated schema version guard. Full schema drift is checked by the migration verifier.
public sealed class LegacyConsolidatedSqlDatabase
{
    private const string DatabaseName = "VerificationLegacyConsolidated";
    private readonly string connectionString;
    private readonly string expectedMachine;

    public LegacyConsolidatedSqlDatabase(string connectionString, string expectedMachine)
    {
        SqlConnectionStringBuilder settings;
        try { settings = new(connectionString); }
        catch (ArgumentException) { throw new InvalidOperationException("Invalid legacy-consolidated SQL configuration."); }
        if (settings.DataSource != "127.0.0.1,14339" || settings.InitialCatalog != DatabaseName ||
            settings.UserID != "verification_migration" || settings.IntegratedSecurity || settings.UserInstance ||
            settings.AttachDBFilename.Length != 0 || settings.FailoverPartner.Length != 0 ||
            string.IsNullOrWhiteSpace(expectedMachine))
            throw new InvalidOperationException("SQL target is outside the authorized legacy-consolidated database.");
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
                        WHERE class=0 AND name='udb.verification.consolidated.version'))
                """;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken) || reader.GetString(0) != DatabaseName ||
                reader.GetString(1) != expectedMachine || reader.GetString(2) != "READ_WRITE" ||
                reader.IsDBNull(3) || reader.GetString(3) != "1")
                throw new InvalidOperationException("Legacy-consolidated SQL identity or database state mismatch.");
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
