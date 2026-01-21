using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.Infrastructure.Data.SqlServer
{
    public sealed class SqlReportRepository : IReportRepository
    {
        private const int DefaultBatchSize = 5000;
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private readonly bool _ownsConnection;

        public SqlReportRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));

            _connection = new SqlConnection(connectionString);
            _ownsConnection = true;
        }

        internal SqlReportRepository(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _transaction = transaction;
            _ownsConnection = false;
        }

        public void BulkInsertReport(DataTable dataTable)
        {
            if (dataTable == null)
                throw new ArgumentNullException(nameof(dataTable));
            if (string.IsNullOrWhiteSpace(dataTable.TableName))
                throw new ArgumentException("Table name is required.", nameof(dataTable));

            var shouldClose = EnsureConnectionOpen();
            try
            {
                using (var bulkCopy = new SqlBulkCopy(_connection, SqlBulkCopyOptions.KeepNulls, _transaction))
                {
                    bulkCopy.BatchSize = DefaultBatchSize;
                    bulkCopy.DestinationTableName = $"dbo.{dataTable.TableName}";
                    bulkCopy.WriteToServer(dataTable);
                }
            }
            finally
            {
                if (shouldClose)
                    _connection.Close();
            }
        }

        public void BulkInsertReport<T>(IEnumerable<T> entities, string tableName) where T : class
        {
            var dataTable = BulkDataTableBuilder.FromEntities(entities, tableName);
            BulkInsertReport(dataTable);
        }

        private bool EnsureConnectionOpen()
        {
            if (_connection.State == ConnectionState.Open)
                return false;

            _connection.Open();
            return _ownsConnection;
        }
    }
}
