using IP_Web.Damain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingCashFlowsStatement : IReadOnlyRepository<OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW>
    {
    }
}