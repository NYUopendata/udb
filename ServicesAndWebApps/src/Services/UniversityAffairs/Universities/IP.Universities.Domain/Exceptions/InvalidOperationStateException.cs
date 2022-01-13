using System;
namespace IP.Universities.Domain.Exceptions
{
    public class InvalidOperationStateException:Exception
    {
        public InvalidOperationStateException(object entity,string message)
        :base($"Entity {entity.GetType().Name} state change rejected , {message}")
        {
            
        }
    }
}