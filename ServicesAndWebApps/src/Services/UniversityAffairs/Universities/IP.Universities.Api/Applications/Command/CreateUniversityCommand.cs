using System.Threading;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.Entities;
using IP.Universities.Domain.Repositories;

namespace IP.Universities.Api.Applications.Command
{
    public class CreateUniversityCommand:IRequest<int>
    {
        public string Category { get; set; }
        public string EducationSystem { get; set; }

        public string StatId { get; set; }

        public string ExternalId { get; set; }

        public string ChtName { get; set; }

        public string EngName { get; set; }

    }

    public class CreateUniversityCommandHandler : IRequestHandler<CreateUniversityCommand, int>
    {
        private readonly IUniversityRepository _university;
        public CreateUniversityCommandHandler(IUniversityRepository university)
        {
            _university = university;
        }
        public async Task<int> Handle(CreateUniversityCommand request, CancellationToken cancellationToken)
        {
            Category.FromDisplayName<Category>(request.Category);
            var university =University.CreateNew(
                Category.FromDisplayName<Category>(request.Category),
                Category.FromDisplayName<EducationSystem>(request.EducationSystem)
            , request.ExternalId, request.StatId, request.ChtName, request.EngName);
            _university.Add(university);
            var executed=await _university.UnitOfWork.SaveChangesAsync();
            return executed;
        }
    }
}