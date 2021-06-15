using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.Entities;

namespace IP.Universities.Domain.Event
{
    public class UniversityMerged:INotification
    {
        public University University { get; set; }
        public UniversityMerged(University university)
        {
            University = university;
        }
    }
}