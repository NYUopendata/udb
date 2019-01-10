using IP_Web.Damain.Helper.Result;

namespace IP_Web.Domain.Common.Email.Interface
{
    public interface INotificationService
    {
        Result Send();
    }
}