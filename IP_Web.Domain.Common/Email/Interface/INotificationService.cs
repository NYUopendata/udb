using IP_Web.Domain.Helper.Result;

namespace IP_Web.Domain.Common.Email.Interface
{
    public interface INotificationService
    {
        Result Send();
    }
}