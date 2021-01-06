using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversitiesMergedDomainEvent:IRequest<int>
    {
        public int EntityId { get; set; }

        public string[] StatIdList { get; set; }
    }
}