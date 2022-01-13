using System.Threading.Tasks;
namespace IP.Infrastructure.Domain.Unittests.Event.TestEvent
{
    public interface ITestEventDispatcher
    {
        Task Handle<T>(params T[] events) where T : ITestEvent;
    }
}