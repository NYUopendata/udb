using System.Diagnostics;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Domain;
using IP.Infrastructure.Domain.Unittests.Event.TestEvent;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEntities.Application.EventHandler
{
    public class UserPasswordChangedDomainEventHandler : ITestEventHandler<UserPasswordChanged>
    {
        public UserPasswordChangedDomainEventHandler()
        {
            
        }
        public Task HandleAsync(UserPasswordChanged request)
        {
            Debug.WriteLine($"Id:{request.Id}:Password Changed. new password{request.Password},UpdateTime:{request.UpdateTime}");
            return null;
        }
    }
}