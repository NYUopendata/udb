using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.Shared;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public enum UnitType
    {
        College,Department,EduSystem,Center,Other
    }
    public class Unit : Entity
    {
        public ExternalId ExternalId { get; private set; }
        public StatId StatId { get; private set;}
        public Phone Phone { get;private set; }
        public Fax Fax{ get; private set;}
        public WebAddress Url { get; private set; }
        public UnitType Type{ get; private set; }
    }
}