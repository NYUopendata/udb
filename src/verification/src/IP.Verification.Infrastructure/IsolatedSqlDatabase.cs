using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// This factory intentionally has no production connection path. A deployment adapter is a later gate.
public sealed class IsolatedSqlDatabase
{
    // The prototype database plus the disposable empty-schema database for migration rollback tests.
    private static readonly HashSet<string> AuthorizedDatabases = new(StringComparer.Ordinal)
        { "VerificationMigration", "VerificationMigrationEmpty" };
    private readonly string connectionString;
    private readonly string databaseName;
    private readonly string expectedMachine;

    public IsolatedSqlDatabase(string connectionString, string expectedMachine)
    {
        SqlConnectionStringBuilder settings;
        try { settings = new(connectionString); }
        catch (ArgumentException) { throw new InvalidOperationException("Invalid isolated SQL configuration."); }
        if (settings.DataSource != "127.0.0.1,14339" || !AuthorizedDatabases.Contains(settings.InitialCatalog) ||
            settings.UserID != "verification_migration" || settings.IntegratedSecurity || settings.UserInstance ||
            settings.AttachDBFilename.Length != 0 || settings.FailoverPartner.Length != 0 ||
            string.IsNullOrWhiteSpace(expectedMachine))
            throw new InvalidOperationException("SQL target is outside the authorized isolated database.");
        this.connectionString = settings.ConnectionString;
        databaseName = settings.InitialCatalog;
        this.expectedMachine = expectedMachine;
    }

    public async Task<SqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT DB_NAME(), CONVERT(nvarchar(128),SERVERPROPERTY('MachineName')), CONVERT(nvarchar(20),DATABASEPROPERTYEX(DB_NAME(),'Updateability'))";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken) || reader.GetString(0) != databaseName ||
                reader.GetString(1) != expectedMachine || reader.GetString(2) != "READ_WRITE")
                throw new InvalidOperationException("Isolated SQL server identity or database state mismatch.");
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
