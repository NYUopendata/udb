using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.AggregateModels;

namespace IP.Universities.Domain.Event
{
    public class UniversityRecoded:INotification
    {
        public University University { get;}
        public string ParentId { get;}

        public string StatId { get;}
        public UniversityRecoded(
            University university,
            string parentId,
            string statId)
        {
            University = university;
            ParentId = parentId;
            StatId = statId;
        }
    }
}