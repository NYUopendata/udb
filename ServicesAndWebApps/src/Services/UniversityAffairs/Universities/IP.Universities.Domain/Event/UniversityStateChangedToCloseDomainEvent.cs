using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityStateChangedToCloseDomainEvent:IRequest<int>
    {
         public int EntityId { get; set; }
    }
}