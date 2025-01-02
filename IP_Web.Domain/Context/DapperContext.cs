using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Context
{
    public class DapperDbContext : IDisposable
    {
        private readonly IDbConnection _dbConnection;
        private IDbTransaction _transaction;

        public DapperDbContext(string connectionString)
        {
            _dbConnection = new SqlConnection(connectionString);
        }

        public IDbConnection Connection => _dbConnection;

        public void OpenConnection()
        {
            if (_dbConnection.State == ConnectionState.Closed)
            {
                _dbConnection.Open();
            }
        }

        public void BeginTransaction()
        {
            if (_dbConnection.State == ConnectionState.Closed)
            {
                OpenConnection();
            }
            _transaction = _dbConnection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            _transaction?.Commit();
            DisposeTransaction();
        }

        public void RollbackTransaction()
        {
            _transaction?.Rollback();
            DisposeTransaction();
        }

        public void DisposeTransaction()
        {
            _transaction?.Dispose();
            _transaction = null;
        }

        public void Dispose()
        {
            DisposeTransaction();
            if (_dbConnection.State != ConnectionState.Closed)
            {
                _dbConnection.Close();
            }
            _dbConnection.Dispose();
        }
    }
}
