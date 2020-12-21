using System.Linq;
using IP.Universities.Api.Applications;

namespace IP.Universities.Api.Repositories
{
    public interface IUniversityRepository
    {
        IQueryable<UniversityViewModel> All();

        UniversityViewModel Find(string id);

        IQueryable<UniversityViewModel> AllByName(string name);
    }
}