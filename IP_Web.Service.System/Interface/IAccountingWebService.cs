using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;

namespace IP_Web.Service.System.Interface
{
    public interface IAccountingWebService : IService<AccountingWebViewModel, ACCOUNTING_WEB_ADDRESS, IAccountingWeb>
    {
    }
}