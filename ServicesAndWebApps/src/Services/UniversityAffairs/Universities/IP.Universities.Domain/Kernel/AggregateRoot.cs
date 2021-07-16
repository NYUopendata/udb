using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Event;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Kernel
{
    public abstract class AggregateRoot:IAggregateRoot,IInternalEventHandler
    {
        private int _Id{get;set;}

        public virtual int Id { get { return _Id; }protected set { _Id = value; } }

        protected abstract void When (INotification @event);

        public IEnumerable<INotification> GetChanges() => _changes.AsReadOnly();
        private List<INotification> _changes;

        protected AggregateRoot()
        {
            _changes = new List<INotification>();
        }

        protected void Apply(INotification @event)
        {
            When(@event);
            EnsureValidState();
            _changes.Add(@event);
        }

        public void Handle(INotification @event) => When(@event);

        protected abstract void EnsureValidState();

        public void AddDomainEvent(INotification @event)
        {
            _changes = _changes ?? new List<INotification>();
            _changes.Add(@event);
        }

        public void ClearChanges() => _changes.Clear();

        public void RemoveEvent(INotification eventItem)
        {
            _changes?.Remove(eventItem);
        }

        protected void ApplyToEntity(IInternalEventHandler entity, INotification @event) => entity?.Handle(@event);
    }
}