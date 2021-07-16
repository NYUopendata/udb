using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityDataSourceBound:INotification
    {
        public int Id { get; set; }

        public string ExternalId { get; set; }

        public UniversityDataSourceBound(int id ,string externalId)
        {
            Id = id;
            ExternalId = externalId;
        }
    }
}