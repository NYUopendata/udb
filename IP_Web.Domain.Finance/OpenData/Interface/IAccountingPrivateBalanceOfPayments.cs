using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.OpenData.Interface
{
    public interface IAccountingPrivateBalanceOfPayments : IRepository<OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW>
    {
    }
}
