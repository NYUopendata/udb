using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Finance.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Finance.OpenData.Interface
{
    public interface IAccountingPrivateFinancialStatusFollowUpService : IFilterBaseService<AccountingPrivateFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, IAccountingPrivateFinancialStatusFollowUp>
    {
    }
}
