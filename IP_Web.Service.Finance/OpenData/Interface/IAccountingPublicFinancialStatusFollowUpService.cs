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
    public interface IAccountingPublicFinancialStatusFollowUpService : IFilterBaseService<AccountingPublicFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, IAccountingPublicFinancialStatusFollowUp>
    {
    }
}
