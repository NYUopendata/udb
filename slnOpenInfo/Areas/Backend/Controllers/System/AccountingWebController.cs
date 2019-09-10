using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.Heip;
using IP_Web.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.System.PageParameter;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class AccountingWebController : EditBaseController<AccountingWebViewModel, ACCOUNTING_WEB_ADDRESS, IAccountingWeb>
    {		
		// GET: Notice
		public AccountingWebController()
            : this(new AccountingWebService())
        {
        }

        public AccountingWebController(AccountingWebService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "AccountingWebAddNew"; }
        }

        public override string ControllerName
        {
            get { return "AccountingWeb"; }
        }

        public override string DeleteForm
        {
            get { return "_AccountingWebDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_AccountingWebList"; }
        }

        public override string EditForm
        {
            get { return "_AccountingWebEdit"; }
        }

        public override string FormName
        {
            get { return "會計處網址設定"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override Result AfterConfirm(AccountingWebViewModel obj, FormMode mode)
        {
			AccountingWebService accountingWebService = new AccountingWebService();
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:						
					foreach (var item in accountingWebService.AddAccountingWebUniversity(obj))
					{
						obj.UNIVERSITY_KEY = item.UNIVERSITY_KEY;
						obj.HAVE_DATA = item.HAVE_DATA;
						obj.DATA_SOURCE = item.DATA_SOURCE;
					}
					break;

                case FormMode.Modify:
                    break;
            }

            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

		public ActionResult Filter(AccoutingWebParameterRequest Parameters)
		{
			AccountingWebService accountingWebService = new AccountingWebService();
			var query =accountingWebService.Filter(Parameters);
			return View(query);
		}
	}
}