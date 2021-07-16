using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityStatIdUpdated:INotification
    {
        public string StatId { get; set; }

        public UniversityStatIdUpdated(string statId)
        {
            StatId = statId;
        }
    }
}