using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class OrganizeSendToReview:INotification
    {
        public int Id { get; private set; }
        public OrganizeSendToReview(int id)
        {
            Id =id;
        }
    }
}