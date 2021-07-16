using System.Collections.Generic;
using System.Threading.Tasks;
using IntellectualProperty.Domain.AggregatesModel;

namespace IntellectualProperty.API.Application.Queries
{
    public interface IIntellectualPropertyQueries
    {
        Task<IntellectualPropertyOperation> FilterData(QueryParameter param);
        Task<IntellectualPropertyOperation> GetIntellectualPropertyFromIdAsync(int id);

        Task<IntellectualPropertyOperation> GetIntellectualPropertyFromKeyAsync(string key);

        Task<IntellectualPropertyOperation> GetIntellectualPropertiesFromDataSourceAsync(string DataSource);

        Task<IEnumerable<IntellectualPropertyOperation>> GetIntellectualPropertiesFromActiveAsync(string Active);
    }
}