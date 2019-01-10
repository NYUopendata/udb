using IP_Web.Damain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingPrivateIncome : IReadOnlyRepository<OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW>
    {
    }
}