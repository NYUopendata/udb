using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Database;

public interface IAccountingDbContext : IDisposable
{
    IDbConnection Connection { get; }

    IDbTransaction Transaction { get; }

    void BulkInsert(DataTable table);

    void Commit();
}

public interface IAccountingDbContextFactory
{
    IAccountingDbContext Create();
}
