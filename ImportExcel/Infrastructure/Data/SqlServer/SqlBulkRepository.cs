using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.Infrastructure.Data.SqlServer
{
    public sealed class SqlBulkRepository<T> : IBulkRepository<T> where T : class
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private readonly bool _ownsConnection;
        private readonly string _tableName;

        public SqlBulkRepository(string connectionString)
            : this(connectionString, typeof(T).Name)
        {
        }

        public SqlBulkRepository(string connectionString, string tableName)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name is required.", nameof(tableName));

            _connection = new SqlConnection(connectionString);
            _tableName = tableName;
            _ownsConnection = true;
        }

        internal SqlBulkRepository(SqlConnection connection, SqlTransaction transaction, string tableName)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _transaction = transaction;
            _tableName = string.IsNullOrWhiteSpace(tableName)
                ? throw new ArgumentException("Table name is required.", nameof(tableName))
                : tableName;
            _ownsConnection = false;
        }

        public void BulkInsert(IEnumerable<T> entities)
        {
            var dataTable = BulkDataTableBuilder.FromEntities(entities, _tableName);
            BulkInsert(dataTable);
        }

        public void BulkInsert(DataTable dataTable)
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

        private bool EnsureConnectionOpen()
        {
            if (_connection.State == ConnectionState.Open)
                return false;

            _connection.Open();
            return _ownsConnection;
        }
    }
}
