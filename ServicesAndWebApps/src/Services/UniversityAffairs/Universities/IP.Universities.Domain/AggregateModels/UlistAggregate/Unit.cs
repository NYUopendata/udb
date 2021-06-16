using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public enum UnitType
    {
        College,Department,EduSystem,Center,Other
    }
    public class Unit:Entity
    {
        public ExternalId ExternalId { get;private set; }
        public Phone Phone { get;private set; }
        public Fax Fax{ get; private set;}
    }
}