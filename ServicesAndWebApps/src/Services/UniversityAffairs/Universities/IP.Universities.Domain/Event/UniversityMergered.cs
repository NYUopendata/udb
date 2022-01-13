using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.AggregateModels;

namespace IP.Universities.Domain.Event
{
    public class UniversityMergered:INotification
    {
        public University University { get; set; }
        public UniversityMergered(University university)
        {
            University = university;
        }
    }
}