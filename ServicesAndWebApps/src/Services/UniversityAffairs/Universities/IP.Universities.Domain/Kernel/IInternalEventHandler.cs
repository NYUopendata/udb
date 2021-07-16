using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Kernel
{
    public interface IInternalEventHandler
    {
        void Handle(INotification @event);
    }
}