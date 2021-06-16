using System.Threading;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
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
        private readonly IUniversityRepository _repo;
        public CreateUniversityCommandHandler(IUniversityRepository repo)
        {
            _repo = repo;
        }
        public async Task<int> Handle(CreateUniversityCommand request, CancellationToken cancellationToken)
        {
            var university =University.New(
                Category.FromName(request.Category),
                EducationSystem.FromName(request.EducationSystem),
                request.StatId,
                ChtName.FromString(request.ChtName),
                EngName.FromString(request.EngName)
                );
            _repo.Add(university);
            var executed=await _repo.UnitOfWork.SaveChangesAsync();
            return executed;
        }
    }
}