using Infrastructure.Helper.Result;

namespace Infrastructure.Service.Interface
{
    public interface INotificationService
    {
        Result Send();
    }
}