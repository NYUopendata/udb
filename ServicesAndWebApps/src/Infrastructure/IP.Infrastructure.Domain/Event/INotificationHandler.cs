using System.Threading;
using System.Threading.Tasks;

namespace IP.Infrastructure.Domain.Event
{
    public interface INotificationHandler<in TNotification> where TNotification : INotification
    {
        Task Handle(TNotification notification, CancellationToken cancellationToken);
    }
}