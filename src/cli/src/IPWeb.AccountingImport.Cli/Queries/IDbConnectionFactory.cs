using System.Data;

namespace IPWeb.AccountingImport.Cli.Queries;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
