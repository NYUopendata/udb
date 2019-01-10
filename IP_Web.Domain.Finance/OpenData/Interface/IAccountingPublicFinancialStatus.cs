using IP_Web.Damain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingPublicFinancialStatus : IReadOnlyRepository<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_REPORT_VIEW>
    {
    }
}