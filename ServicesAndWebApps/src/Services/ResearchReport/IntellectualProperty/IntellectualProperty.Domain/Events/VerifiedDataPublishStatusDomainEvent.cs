using IntellectualProperty.Domain.SeedWork.Event;

namespace IntellectualProperty.Domain.Events
{
    public class VerifiedDataPublishStatusDomainEvent:INotification
    {
        public int Year{ get; private set; }
        public string DataSource{ get; private set; }

        public string Active{ get; set; }
        public VerifiedDataPublishStatusDomainEvent(int year,string dataSource,string active)
        {
            Year = year;
            DataSource = dataSource;
            Active = active;
        }
    }
}