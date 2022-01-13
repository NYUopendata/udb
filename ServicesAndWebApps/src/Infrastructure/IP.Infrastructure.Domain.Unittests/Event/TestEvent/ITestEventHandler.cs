using System.Threading.Tasks;

namespace IP.Infrastructure.Domain.Unittests.Event.TestEvent
{
    public interface ITestEventHandler<in TRequest>
    where TRequest:ITestEvent
    {
        Task HandleAsync(TRequest request);
    }

    public interface ITestEventHandler<in TRequest,TResponse>
    where TRequest:ITestEvent<TResponse>
    {
        Task<TResponse> HandleAsync(TRequest request);
    }
}