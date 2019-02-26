using IP_Web.Domain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingBalanceSheet : IReadOnlyRepository<OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW>
    {
    }
}