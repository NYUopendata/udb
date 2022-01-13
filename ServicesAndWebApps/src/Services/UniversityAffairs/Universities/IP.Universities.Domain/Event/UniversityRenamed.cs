using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityRenamed:INotification
    {
        public int Id { get;}
        public string ChtName { get;}
        public string EngName { get;}

        public UniversityRenamed(int id,string chtName,string engName)
        {
            Id = id;
            ChtName = chtName;
            EngName = engName;
        }
    }
}