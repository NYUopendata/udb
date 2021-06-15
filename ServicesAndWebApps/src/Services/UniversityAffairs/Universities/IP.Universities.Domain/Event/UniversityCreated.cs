using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class UniversityCreated:INotification
    {
        public string Category { get; set;}
        public string EducationSystem { get; set;}
        public string StatId { get; set; }
        public string ChtName { get; set; }
        public string EngName { get; set; }

        public UniversityCreated(
            string statId,
            string category,
            string educationSystem,
            string chtName,
            string engName)
        {
            StatId = statId;
            ChtName = chtName;
            EngName = engName;
            EducationSystem = educationSystem;
            Category = category;
        }
    }
}