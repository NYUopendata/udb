using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.Infrastructure.Data.SqlServer
{
    public sealed class SqlUnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;
        private readonly IDictionary<Type, string> _tableMap;
        private bool _completed;
        private bool _disposed;
        private SqlReportRepository _reportRepository;

        public SqlUnitOfWork(string connectionString)
            : this(connectionString, new Dictionary<Type, string>())
        {
        }

        public SqlUnitOfWork(string connectionString, IDictionary<Type, string> tableMap)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));

            _connection = new SqlConnection(connectionString);
            _tableMap = tableMap ?? new Dictionary<Type, string>();
        }

        public IReportRepository ReportRepository
        {
            get
            {
                ThrowIfDisposed();
                ThrowIfCompleted();
                EnsureStarted();
                return _reportRepository;
            }
        }

        public IBulkRepository<T> GetRepository<T>() where T : class
        {
            ThrowIfDisposed();
            ThrowIfCompleted();
            if (!_tableMap.TryGetValue(typeof(T), out var tableName) || string.IsNullOrWhiteSpace(tableName))
                throw new InvalidOperationException($"No table mapping configured for {typeof(T).Name}.");

            EnsureStarted();
            return new SqlBulkRepository<T>(_connection, _transaction, tableName);
        }

        public void Commit()
        {
            ThrowIfDisposed();
            if (_completed)
                return;

            if (_transaction == null)
            {
                _completed = true;
                return;
            }

            _transaction.Commit();
            _completed = true;
        }

        public void Rollback()
        {
            ThrowIfDisposed();
            if (_completed)
                return;

            if (_transaction == null)
            {
                _completed = true;
                return;
            }

            _transaction.Rollback();
            _completed = true;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (!_completed && _transaction != null)
            {
                try
                {
                    _transaction.Rollback();
                }
                catch
                {
                    // Dispose should be best-effort; rollback may fail if connection is broken.
                }
                finally
                {
                    _completed = true;
                }
            }

            _transaction?.Dispose();
            _connection.Dispose();
        }

        private void EnsureStarted()
        {
            if (_transaction != null)
                return;

            _connection.Open();
            _transaction = _connection.BeginTransaction();
            _reportRepository = new SqlReportRepository(_connection, _transaction);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(SqlUnitOfWork));
        }

        private void ThrowIfCompleted()
        {
            if (_completed)
                throw new InvalidOperationException("Unit of work has already been completed.");
        }
    }
}
