using System.Linq;
using Xunit;
using System;
using Microsoft.Extensions.DependencyInjection;
using IP.Infrastructure.Domain.Unittests.Event.TestEvent;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Application.EventHandler;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Domain;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Application.Command;
using Xunit.Abstractions;

namespace IP.Infrastructure.Domain.Unittests.Event
{
    public class EventUnitTests
    {
        public ServiceProvider _serviceProvider { get; set; }
        
         private readonly ITestOutputHelper _output;
        public EventUnitTests(ITestOutputHelper output)
        {
            _output = output;

            
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton<ITestEventDispatcher, TestEventDispatcher>();
            serviceCollection.AddScoped<ITestEventHandler<CreateTestUserCommand>, TestUserCreated>();
            serviceCollection.AddScoped<ITestEventHandler<UserPasswordChanged>, UserPasswordChangedDomainEventHandler>();
            _serviceProvider = serviceCollection.BuildServiceProvider();
        }

        [Fact]
        public void TestName()
        {

            using (var scope = _serviceProvider.CreateScope())
            {
                //Given
                TestUser user = new TestUser("stone", "12345678");
                var scopedServiceProvider = scope.ServiceProvider;
                TestEventDispatcher dispatcher = new TestEventDispatcher(scopedServiceProvider);
                // var passwordChanged = scope.ServiceProvider.GetServices<ITestEventHandler<UserPasswordChanged>>();

                //When
                string newPassword = "4567890";
                user.ChangedPassword(newPassword);
                dispatcher.Handle(user.Events.ToArray());
                
                //Then

            }
        }
    }
}