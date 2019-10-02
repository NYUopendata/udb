using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;

namespace IP_Web.Domain.Finance.ServiceLayer.Interface
{
    public interface IAccountingPublicFinancialStatusFollowUpService : IReadOnlyReportService<AccountingPublicFinancialStatusFollowUpViewModel>, IReportTourCard<AccountingPublicFinancialStatusFollowUpViewModel>
    {
    }
}