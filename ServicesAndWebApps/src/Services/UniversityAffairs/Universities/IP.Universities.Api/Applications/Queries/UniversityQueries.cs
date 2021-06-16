

using System.Collections.Generic;
using System.Threading.Tasks;
using IP.Universities.Domain.AggregateModels;
using System.Linq;
using IP.Universities.Api.ViewModels;
using IP.Universities.Api.Applications.Contracts;
using Microsoft.Extensions.Configuration;
using System;
using Microsoft.Data.SqlClient;
using Dapper;

namespace IP.Universities.Api.Applications.Queries
{
    public class UniversityQueries:IUniversityQueries
    {
        private string _connectionString = string.Empty;
        public UniversityQueries(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            _connectionString = !string.IsNullOrWhiteSpace(connectionString) ? 
                connectionString : throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<IEnumerable<UniversityViewModel>> Query(GetCurrentUniversities query)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var result = await connection.QueryAsync<UniversityViewModel>(@"
                select * from universities u
                where state=@state
                
                ",new {state=UniversityState.Current.Name});
                return result;
            }
        }

        public async Task<IEnumerable<UniversityViewModel>> Query()
        {
            throw new System.NotImplementedException();
        }
    }
}