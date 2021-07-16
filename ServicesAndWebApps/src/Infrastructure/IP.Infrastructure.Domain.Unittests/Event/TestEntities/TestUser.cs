using System.Diagnostics;
using System;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Application.Command;
using IP.Infrastructure.Domain.Unittests.Event.TestEntities.Domain;
using IP.Infrastructure.Domain.Unittests.Event.TestKernal;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEntities
{
    public class TestUser:TestEntity
    {
        public string Id { get; protected set; }

        public string Password { get; protected set; }

        public string UpdateTime{ get; protected set; }

        protected TestUser()
        {
            
        }

        public TestUser(string id,string password)
        {
            Id = id;
            Password = password;
            CreateTestUser(id,password);
        }

        public void CreateTestUser(string id, string password)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentNullException("id can not be empty", nameof(id));
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException("password can not be empty", nameof(password));
            base.AddEvents(new CreateTestUserCommand(id, password));
        }

        public void ChangedPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException("password can not be empty", nameof(password));
            if (Password.Equals(password))
                return;
            this.Password = password;
            UpdateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            base.AddEvents(new UserPasswordChanged(this.Id,this.Password,this.UpdateTime));
        }
    }
}