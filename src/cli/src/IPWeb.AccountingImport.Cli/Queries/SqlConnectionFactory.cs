using System.Data;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}
