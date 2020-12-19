namespace IntellectualProperty.Domain.Events
{
    public class GenerateStaticReportDomainEvent
    {
        public int Year { get; private set; }

        public string Active { get; private set; }  

        public GenerateStaticReportDomainEvent(int year,string active) => (Year,Active) = (year,active);

    }
}