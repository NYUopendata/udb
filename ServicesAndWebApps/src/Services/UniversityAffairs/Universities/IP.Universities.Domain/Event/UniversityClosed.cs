using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.AggregateModels;

namespace IP.Universities.Domain.Event
{
    public class UniversityClosed:INotification
    {
         public University University { get;}

         public UniversityClosed(University university)
         {
            University = university;
        }
    }
}