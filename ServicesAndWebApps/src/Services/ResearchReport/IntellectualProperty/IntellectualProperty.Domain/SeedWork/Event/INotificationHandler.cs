using System.Threading.Tasks;
using System.Threading;
namespace IntellectualProperty.Domain.SeedWork.Event
{
    public interface INotificationHandler<in TNotification> where TNotification : INotification
    {
        Task Handle(TNotification notification, CancellationToken cancellationToken);
    }
}