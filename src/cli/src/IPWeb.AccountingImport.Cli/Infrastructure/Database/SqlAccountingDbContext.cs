using System.Data;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Database;

public sealed class SqlAccountingDbContextFactory(string connectionString) : IAccountingDbContextFactory
{
    public IAccountingDbContext Create() => new SqlAccountingDbContext(connectionString);
}

public sealed class SqlAccountingDbContext : IAccountingDbContext
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;
    private bool _completed;

    public SqlAccountingDbContext(string connectionString)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction();
    }

    public IDbConnection Connection => _connection;

    public IDbTransaction Transaction => _transaction;

    public void BulkInsert(DataTable table)
    {
        using var bulkCopy = new SqlBulkCopy(_connection, SqlBulkCopyOptions.CheckConstraints, _transaction)
        {
            DestinationTableName = table.TableName,
        };

        foreach (DataColumn column in table.Columns)
        {
            bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        }

        bulkCopy.WriteToServer(table);
    }

    public void Commit()
    {
        if (_completed)
        {
            return;
        }

        _transaction.Commit();
        _completed = true;
    }

    public void Dispose()
    {
        if (!_completed)
        {
            try
            {
                _transaction.Rollback();
            }
            catch (InvalidOperationException)
            {
            }
        }

        _transaction.Dispose();
        _connection.Dispose();
    }
}
