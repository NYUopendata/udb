using Dapper;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

/// <summary>Owns an empty, unique database on an explicitly selected local SQL Server.</summary>
internal sealed class LocalSqlDatabase : IDisposable
{
    internal const string EnvironmentVariable = "IPWEB_TEST_SQLSERVER_MASTER_CONNECTION";
    private readonly string masterConnection;
    private readonly string name = "IPWEB_TEST_" + Guid.NewGuid().ToString("N");
    private bool owned;
    public string ConnectionString { get; }

    public LocalSqlDatabase()
    {
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable(EnvironmentVariable));
        var endpoint = settings.DataSource.Split(',');
        if (endpoint.Length > 2 || endpoint[0] is not ("127.0.0.1" or "localhost") ||
            (endpoint.Length == 2 && (!ushort.TryParse(endpoint[1], out var port) || port == 0)) ||
            !settings.InitialCatalog.Equals("master", StringComparison.OrdinalIgnoreCase) ||
            settings.AttachDBFilename.Length != 0 || settings.FailoverPartner.Length != 0)
            throw new InvalidOperationException("Tests require an explicit local master connection.");
        settings.Pooling = false;
        masterConnection = settings.ConnectionString;
        settings.InitialCatalog = name;
        ConnectionString = settings.ConnectionString;
        using var connection = new SqlConnection(masterConnection);
        connection.Execute($"CREATE DATABASE [{name}] COLLATE Chinese_Taiwan_Stroke_CI_AS");
        owned = true;
    }

    public void Execute(string sql, object? parameters = null)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Execute(sql, parameters);
    }

    public T Scalar<T>(string sql)
    {
        using var connection = new SqlConnection(ConnectionString);
        return connection.ExecuteScalar<T>(sql)!;
    }

    public void CreateSequence(long value)
    {
        // Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_SEQ.md (including bigint storage).
        Execute("""
            CREATE TABLE dbo.SYS_SEQ (
              ID varchar(20) NOT NULL PRIMARY KEY, DESCRIPTION varchar(50) NULL,
              NOW_VALUE bigint NULL, START_VAL int NULL, MAX_VAL bigint NULL, ID_LEN int NULL);
            INSERT dbo.SYS_SEQ (ID,NOW_VALUE) VALUES ('SEQ_RPT',@value);
            """, new { value });
    }

    public void CreateFinancialTables(bool logIdentity = false)
    {
        // Repository column schema plus explicit OFFLINE identity hypotheses, not formal metadata.
        const string columns = """
            FINANCIAL_SITUATION_KEY varchar(12) NOT NULL,
            FINANCIAL_SITUATION_SERIAL_KEY int NOT NULL, YEAR int NOT NULL,
            DATA_SOURCE varchar(12) NOT NULL, UNIVERSITY_KEY varchar(12) NOT NULL,
            AUDIT_RANGE varchar(20) NOT NULL, SITUATION varchar(40) NOT NULL,
            FACTOR varchar(400) NULL, COUNT int NOT NULL, RESULT varchar(400) NULL,
            COMMENT varchar(400) NULL, HAVE_DATA varchar(1) NOT NULL, ACTIVE varchar(1) NOT NULL,
            TRX_DATE varchar(19) NOT NULL, TRX_USER_KEY varchar(12) NOT NULL,
            TRX_USER_SERIAL_KEY int NOT NULL
            """;
        var logColumn = logIdentity ? "int IDENTITY(1001,7) NOT NULL PRIMARY KEY" : "int NOT NULL";
        Execute($"CREATE TABLE dbo.ACCOUNTING_FINANCIAL_SITUATION (RPT_SEQ int IDENTITY(101,3) NOT NULL PRIMARY KEY,{columns});" +
                $"CREATE TABLE dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG (RPT_SEQ {logColumn},{columns}, LOG_DATE varchar(19) NOT NULL);");
    }

    public void Dispose()
    {
        if (!owned) return;
        using var connection = new SqlConnection(masterConnection);
        // name is private, generated here, and never read from connection settings or callers.
        connection.Execute($"ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}];");
        owned = false;
    }
}

public sealed class LocalSqlFactAttribute : FactAttribute
{
    public LocalSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(LocalSqlDatabase.EnvironmentVariable)))
            Skip = "Requires opt-in local master connection; creates and drops only its own unique database.";
    }
}

public sealed class LocalSqlTheoryAttribute : TheoryAttribute
{
    public LocalSqlTheoryAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(LocalSqlDatabase.EnvironmentVariable)))
            Skip = "Requires opt-in local master connection; creates and drops only its own unique database.";
    }
}
