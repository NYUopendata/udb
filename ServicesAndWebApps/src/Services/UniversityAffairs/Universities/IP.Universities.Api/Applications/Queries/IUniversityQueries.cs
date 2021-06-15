using System.Collections.Generic;
using System.Threading.Tasks;
using IP.Universities.Api.Applications.Contracts;
using IP.Universities.Api.ViewModels;

namespace IP.Universities.Api.Applications.Queries
{
    public interface IUniversityQueries
    {
        Task<IEnumerable<UniversityViewModel>> Query(GetCurrentUniversities query);

        Task<IEnumerable<UniversityViewModel>> Query();
    }
}