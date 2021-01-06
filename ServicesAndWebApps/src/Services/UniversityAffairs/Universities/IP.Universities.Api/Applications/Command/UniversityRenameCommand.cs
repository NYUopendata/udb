using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Api.Applications.Command
{
    public class UniversityRenameCommand:IRequest<int>
    {
        public string NewChtName { get; set; }

        public string NewEngName { get; set; }
        
        public int EntityId { get; set; }
    }
}