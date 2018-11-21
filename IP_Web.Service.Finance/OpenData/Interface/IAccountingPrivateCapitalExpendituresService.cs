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
    public interface IAccountingPrivateCapitalExpendituresService : IFilterBaseService<AccountingPrivateCapitalExpendituresViewModel, OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW, IAccountingPrivateCapitalExpenditures>
    {
    }
}
