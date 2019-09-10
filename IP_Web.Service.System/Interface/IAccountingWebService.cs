using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System.Collections.Generic;
using IP_Web.Domain.Helper.Result.Interface;
using IP_Web.Service.System.PageParameter;

namespace IP_Web.Service.System.Interface
{
    public interface IAccountingWebService : IService<AccountingWebViewModel, ACCOUNTING_WEB_ADDRESS, IAccountingWeb>
    {
		List<AccountingWebViewModel> AddAccountingWebUniversity(AccountingWebViewModel obj);

		IEnumerable<AccountingWebViewModel> Filter(AccoutingWebParameterRequest parameters);
		//IResult AddAccountingWebUniversity(AccountingWebViewModel obj);
	}
}