using System.Collections;
using System.Security.Cryptography.X509Certificates;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.Entities;
using IP.Universities.Domain.Repositories;

namespace IP.Universities.Api.Applications.Queries.GetUniversities
{
    public class GetUniversitiesQuery:IRequest<IEnumerable<UniversityViewModel>>
    {
        public string Category { get; set; }
        public string EducationSystem { get; set; }
        public string UniversityState { get; set; }
        public string StatId{ get; set; }
        public string Name{ get; set; }
    }

    public class GetUniversityQueryHandler : IRequestHandler<GetUniversitiesQuery, IEnumerable<UniversityViewModel>>
    {
        private readonly IUniversityRepository _university;
        public GetUniversityQueryHandler(IUniversityRepository university)
        {
            _university = university;
        }
        public async Task<IEnumerable<UniversityViewModel>> Handle(GetUniversitiesQuery request, CancellationToken cancellationToken)
        {
            var category = Category.List();
            var educationSystem = EducationSystem.List();
            var universityState = UniversityState.List();
            var categoryName = string.IsNullOrEmpty(request.Category) ? "" : category.Where(x => x.Name == request.Category.ToLower()).SingleOrDefault().Name;
            var educationSystemName = string.IsNullOrEmpty(request.EducationSystem) ? "" : educationSystem.Where(x => x.Name == request.EducationSystem.ToLower()).SingleOrDefault().Name;
            var universityStateName = string.IsNullOrEmpty(request.UniversityState) ? "" : universityState.Where(x => x.Name == request.UniversityState.ToLower()).SingleOrDefault().Name;

            var university = await _university.FindAsync(x => x.StatId != "");
            if(!string.IsNullOrEmpty(request.Name))
                university = university.Where(x => x.ChtName.Contains(request.Name));
            if(!string.IsNullOrEmpty(categoryName))
                university = university.Where(x => x.Category.Name == categoryName);
            if(!string.IsNullOrEmpty(educationSystemName))
                university = university.Where(x => x.EducationSystem.Name == educationSystemName);
            if(!string.IsNullOrEmpty(universityStateName))
                university = university.Where(x => x.State.Name == universityStateName);
            if (university.Count() > 0)
            {
                return university.Select(x =>new UniversityViewModel(x.Id, x.Category, x.EducationSystem,
                x.StatId, x.ChtName, x.EngName, x.State));
            }
            else
            {
                return Enumerable.Empty<UniversityViewModel>();
            }


        }
    }
}