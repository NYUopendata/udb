using System.Collections.Generic;
namespace IP.Infrastructure.Domain.Unittests.Event.TestEvent
{
    public interface ITestEvent
    {

    }

    public interface ITestEvent<out TResponse>
    {

    }
    

}