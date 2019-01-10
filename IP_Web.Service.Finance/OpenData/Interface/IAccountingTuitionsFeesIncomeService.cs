using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Finance.OpenData.ViewModel;

namespace IP_Web.Service.Finance.OpenData.Interface
{
    public interface IAccountingTuitionsFeesIncomeService : IReadOnlyReportService<AccountingTuitionsFeesIncomeViewModel>, IReportBaseSetting, IReportTourCard
    {
    }
}