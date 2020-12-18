using System.Collections.Generic;
using System.Threading.Tasks;
using IntellectualProperty.Domain.AggregatesModel;

namespace IntellectualProperty.API.Application.Queries
{
    public class IntellectualPropertyQueries : IIntellectualPropertyQueries
    {
        public IntellectualPropertyQueries(string connection)
        {
            
        }

        public Task<IntellectualPropertyOperation> FilterData(QueryParameter param)
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<IntellectualPropertyOperation>> GetIntellectualPropertiesFromActiveAsync(string Active)
        {
            throw new System.NotImplementedException();
        }

        public Task<IntellectualPropertyOperation> GetIntellectualPropertiesFromDataSourceAsync(string DataSource)
        {
            throw new System.NotImplementedException();
        }

        public Task<IntellectualPropertyOperation> GetIntellectualPropertyFromIdAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public Task<IntellectualPropertyOperation> GetIntellectualPropertyFromKeyAsync(string key)
        {
            throw new System.NotImplementedException();
        }
    }
}