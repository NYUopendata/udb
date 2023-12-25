using System;
using System.Data;
using Microsoft.Extensions.Logging;
using System.Configuration;
using System.Data.SqlClient;

namespace ImportExcel.Infrastructure
{
    public class UlistContext
    {
        private string _connectionString = string.Empty;

        public UlistContext()
        {
            string defaultConnection = ConfigurationManager.AppSettings["ulist"];
            var connectionString = ConfigurationManager.ConnectionStrings[defaultConnection].ConnectionString;
            _connectionString = string.IsNullOrWhiteSpace(connectionString) == false ?
            connectionString : throw new ArgumentNullException(nameof(connectionString));
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
