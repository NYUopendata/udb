using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Finance.OpenData.ViewModel;

namespace IP_Web.Service.Finance.OpenData.Interface
{
    public interface IAccountingFinanceUrlService : IReadOnlyReportService<AccountingFinanceUrlViewModel>, IReportBaseSetting
    {
        string GetFinUrlUpdateTime();
    }
}