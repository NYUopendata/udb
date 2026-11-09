using System.Data;

namespace IPWeb.ReportImport.Cli.Queries;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
