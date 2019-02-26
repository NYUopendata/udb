using IP_Web.Domain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingPrivateFinancialStatus : IReadOnlyRepository<OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_REPORT_VIEW>
    {
    }
}