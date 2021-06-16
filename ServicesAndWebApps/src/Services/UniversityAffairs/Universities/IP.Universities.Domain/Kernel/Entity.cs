using System;

namespace IP.Universities.Domain.Kernel
{
    public abstract class Entity
    {
        private readonly Action<object> _applier;

        public Guid Id { get; protected set; }

        protected Entity() { }

        protected Entity(Action<object> applier) => _applier = applier;

        protected abstract void When(object @event);

        protected void Apply(object @event)
        {
            When(@event);
            _applier(@event);
        }

        // void IInternalEventHandler.Handle(object @event) => When(@event);
    }
}