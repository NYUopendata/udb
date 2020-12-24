using System.Collections.Generic;
using System.Threading.Tasks;

namespace IP.Universities.Api.Applications.Queries
{
    public interface IUniversityQueries
    {

        Task<IEnumerable<UniversityViewModel>> GetCurrentUniversitiesAsync();

        Task<IEnumerable<UniversityViewModel>> GetUniversityByFinanceAsync();
    }
}