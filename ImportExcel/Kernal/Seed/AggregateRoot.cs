using ImportExcel.Kernal.Event;
using Infrastructure.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.Seed
{
    public abstract class AggregateRoot : IAggregateRoot
    {
        public string RootId { get; protected set; }
        public int Version { get; private set; } = -1;
        protected abstract void When(IDomainEvent @event);
        public IEnumerable<IDomainEvent> GetChanges() => _changes.AsReadOnly();
        private readonly List<IDomainEvent> _changes;
        protected AggregateRoot()
        {
            _changes = new List<IDomainEvent>();
        }

        protected void Apply(IDomainEvent @event)
        {
            When(@event);
            EnsureValidState();
            Version++;
            _changes.Add(@event);
        }

        public void Load(IEnumerable<IDomainEvent> history)
        {
            foreach (var e in history)
            {
                When(e);
                Version++;
            }
        }

        public void ClearChanges() => _changes.Clear();

        protected abstract void EnsureValidState();

        protected void ApplyToEntity(IInternalRequestHandler entity, object @event) => entity?.Handle(@event);
    }

}
