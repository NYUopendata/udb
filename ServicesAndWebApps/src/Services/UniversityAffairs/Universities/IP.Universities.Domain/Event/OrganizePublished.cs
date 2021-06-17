using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class OrganizePublished:INotification
    {
        public int Id { get;private set; }
        public OrganizePublished(int id)
        {
            Id = id;
        }
    }
}