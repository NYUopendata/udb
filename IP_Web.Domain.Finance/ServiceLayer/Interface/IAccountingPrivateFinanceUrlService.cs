using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.Interface
{
    public interface IAccountingPrivateFinanceUrlService : IReadOnlyReportService<AccountingPrivateFinanceUrlViewModel>, IReportTourCard<AccountingPrivateFinanceUrlViewModel>
    {
        string GetFinUrlUpdateTime();
    }
}