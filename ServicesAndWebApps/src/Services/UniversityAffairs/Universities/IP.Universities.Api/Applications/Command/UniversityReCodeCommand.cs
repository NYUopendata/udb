using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Api.Applications.Command
{
    public class UniversityReCodeCommand:IRequest<int>
    {
        public string NewStatId { get; set; }

        public int EntityId{ get; set; }
    }
}