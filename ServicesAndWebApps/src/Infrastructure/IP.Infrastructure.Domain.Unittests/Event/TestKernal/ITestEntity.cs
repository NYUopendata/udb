using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Unittests.Event.TestEvent;

namespace IP.Infrastructure.Domain.Unittests.Event.TestKernal
{
    public interface ITestEntity
    {
        IEnumerable<ITestEvent> Events { get;}
    }

    public abstract class TestEntity:ITestEntity
    {
        public readonly IDictionary<Type, ITestEvent> _events = new Dictionary<Type, ITestEvent>();

        public IEnumerable<ITestEvent> Events => _events.Values;

        public void AddEvents(ITestEvent @event)
        {
            _events[@event.GetType()] = @event;
        }

        public void ClearEvents()
        {
            _events.Clear();
        }
    }
}