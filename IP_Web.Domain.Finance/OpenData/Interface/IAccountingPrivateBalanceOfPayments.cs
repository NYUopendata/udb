using IP_Web.Damain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingPrivateBalanceOfPayments : IReadOnlyRepository<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW>
    {
    }
}