using IP.Infrastructure.Domain.Unittests.Event.TestEvent;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEntities.Domain
{
    public class UserPasswordChanged:ITestEvent
    {
        public string Id { get; }

        public string Password { get; }

        public string UpdateTime{ get; }

        public UserPasswordChanged(string id,string password,string updateTime)
        {
            Id = id;
            Password = password;
            UpdateTime = updateTime;

        }
    }
}