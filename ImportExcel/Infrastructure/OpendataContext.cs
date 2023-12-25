using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Infrastructure
{
    public class OpendataContext
    {
        private string _connectionString = string.Empty;
        public OpendataContext()
        {
            string defaultConnection = ConfigurationManager.AppSettings["opendata"];
            var connectionString = ConfigurationManager.ConnectionStrings[defaultConnection].ConnectionString;
            _connectionString = string.IsNullOrWhiteSpace(connectionString) == false ?
            connectionString : throw new ArgumentNullException(nameof(connectionString));
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
