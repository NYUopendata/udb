using System.Reflection;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEvent
{
    public class TestEventDispatcher : ITestEventDispatcher
    {
        private readonly IServiceProvider  _services;

        public TestEventDispatcher(IServiceProvider  services)
        {
            _services = services;
        }
        public async Task Handle<T>(params T[] events) where T : ITestEvent
        {
            foreach (var @event in events)
            {
                if (@event == null)
                    throw new ArgumentNullException(nameof(@event), "Event can not be null");
                
                
                // var service = this._services.GetService(typeof(ITestEventHandler<T>)) as ITestEventHandler<T>;
                // await service.HandleAsync(@event);

                var eventType = @event.GetType();
                var handlerType = typeof(ITestEventHandler<>).MakeGenericType(eventType);
                var handler = this._services.GetService(handlerType);
                var method = handler.GetType().GetMethod("HandleAsync");
                return await  (Task)((dynamic)method.Invoke(handler,new object[]{@event}));
                // var method =handler.GetType().GetRuntimeMethods().First(x => x.Name.Equals(""));
                // await  (Task) ((dynamic) handler).HandleAsync(@event);
            }
        }
    }
}