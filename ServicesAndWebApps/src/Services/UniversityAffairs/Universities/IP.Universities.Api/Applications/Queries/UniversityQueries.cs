

using System.Collections.Generic;
using System.Threading.Tasks;
using IP.Universities.Domain.Entities;
using IP.Universities.Domain.Repositories;
using System.Linq;

namespace IP.Universities.Api.Applications.Queries
{
    public class UniversityQueries:IUniversityQueries
    {
        private readonly IUniversityRepository _university;
        public UniversityQueries(IUniversityRepository university)
        {
            _university = university;
        }

        public async Task<IEnumerable<UniversityViewModel>> GetCurrentUniversitiesAsync()
        {
            var list = await _university
            .FindAsync(x => x.State == UniversityState.Current);
            return list.Select(x =>
                new UniversityViewModel(x.Id, x.Category.Name, x.EducationSystem.Name,
                x.StatId, x.ChtName, x.EngName, x.State.Name)
            );
        }

        public async Task<IEnumerable<UniversityViewModel>> GetUniversityByFinanceAsync()
        {
            var list = await _university
            .FindAsync(x => x.State == UniversityState.Current || x.State==UniversityState.Close);
            return list.Select(x =>
                new UniversityViewModel(x.Id, x.Category.Name, x.EducationSystem.Name,
                x.StatId, x.ChtName, x.EngName, x.State.Name)
            );
        }
    }
}