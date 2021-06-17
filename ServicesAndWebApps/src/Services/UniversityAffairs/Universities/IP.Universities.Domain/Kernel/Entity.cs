using System;
using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Kernel
{
    public abstract class Entity:IInternalEventHandler
    {
        private readonly Action<INotification> _applier;

        public Guid Id { get; protected set; }

        protected Entity() { }

        protected Entity(Action<INotification> applier) => _applier = applier;

        protected abstract void When(INotification @event);

        protected void Apply(INotification @event)
        {
            When(@event);
            _applier(@event);
        }

        void IInternalEventHandler.Handle(INotification @event) => When(@event);
    }
}