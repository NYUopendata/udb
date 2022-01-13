using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.AggregateModels;

namespace IP.Universities.Domain.Event
{
    public class UniversityReorganized:INotification
    {
        public University NewUniversity { get; set; }

        public UniversityReorganized(University newUniversity)
        {
            NewUniversity = newUniversity;
        }
    }
}