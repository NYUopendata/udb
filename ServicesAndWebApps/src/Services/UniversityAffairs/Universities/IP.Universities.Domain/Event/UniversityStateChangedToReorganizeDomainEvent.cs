using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityStateChangedToReorganizeDomainEvent:IRequest<int>
    {
         public int EntityId { get; set; }
         
         public string UniversityKey{ get; set; }
    }
}