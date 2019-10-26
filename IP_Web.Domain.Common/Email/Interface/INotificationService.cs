using Infrastructure.Helper.Result;

namespace IP_Web.Domain.Common.Email.Interface
{
    public interface INotificationService
    {
        Result Send();
    }
}