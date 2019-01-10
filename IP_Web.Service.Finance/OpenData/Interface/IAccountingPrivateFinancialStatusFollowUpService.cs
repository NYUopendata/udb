using IP_Web.Damain.Service.Interface;
using IP_Web.Service.Finance.OpenData.ViewModel;

namespace IP_Web.Service.Finance.OpenData.Interface
{
    public interface IAccountingPrivateFinancialStatusFollowUpService : IReadOnlyReportService<AccountingPrivateFinancialStatusFollowUpViewModel>, IReportBaseSetting
    {
    }
}