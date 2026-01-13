using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.Infrastructure.Data.SqlServer
{
    public sealed class SqlUnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private readonly IDictionary<Type, string> _tableMap;
        private bool _completed;

        public SqlUnitOfWork(string connectionString)
            : this(connectionString, new Dictionary<Type, string>())
        {
        }

        public SqlUnitOfWork(string connectionString, IDictionary<Type, string> tableMap)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));

            _connection = new SqlConnection(connectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
            _tableMap = tableMap ?? new Dictionary<Type, string>();
            ReportRepository = new SqlReportRepository(_connection, _transaction);
        }

        public IReportRepository ReportRepository { get; }

        public IBulkRepository<T> GetRepository<T>() where T : class
        {
            if (!_tableMap.TryGetValue(typeof(T), out var tableName) || string.IsNullOrWhiteSpace(tableName))
                throw new InvalidOperationException($"No table mapping configured for {typeof(T).Name}.");

            return new SqlBulkRepository<T>(_connection, _transaction, tableName);
        }

        public void Commit()
        {
            if (_completed)
                return;

            _transaction.Commit();
            _completed = true;
        }

        public void Rollback()
        {
            if (_completed)
                return;

            _transaction.Rollback();
            _completed = true;
        }

        public void Dispose()
        {
            if (!_completed)
                Rollback();

            _transaction.Dispose();
            _connection.Dispose();
        }
    }
}
