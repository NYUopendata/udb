
using System.Collections.Generic;
using System.Threading.Tasks;
using IntellectualProperty.Domain.SeedWork;

namespace IntellectualProperty.Domain.AggregatesModel
{
    public interface IIntellectuallPropertyRepository:IRepository<IntellectualPropertyOperation>
    {
        IntellectualPropertyOperation Add(IntellectualPropertyOperation data);
        
        void Update(IntellectualPropertyOperation data);

        Task<IntellectualPropertyOperation> GetAsync(string id);
        
        Task<List<IntellectualPropertyOperation>> GetLocationListAsync();
    }
}