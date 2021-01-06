using System;
using System.Diagnostics;
using System.Threading.Tasks;
using IP.Infrastructure.Domain.Unittests.Event.TestEvent;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEntities.Application.Command
{
    public class CreateTestUserCommand:ITestEvent
    {
        public string Id { get; private set; }

        public string Password { get; private set; }

        public CreateTestUserCommand(string id,string password)
        {
            Id = id;
            Password = password;
        }
    }

    public class TestUserCreated : ITestEventHandler<CreateTestUserCommand>
    {
        public Task HandleAsync(CreateTestUserCommand request)
        {
            Debug.WriteLine($"Id:{request.Id}/password{request.Password} Created");
            return null;
        }
    }
}