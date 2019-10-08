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
using IP_Web.Service.System.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.FormModel;
using IP_Web.ReportBase.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class AccountingWebController : EditBaseController<AccountingWebViewModel, ACCOUNTING_WEB_ADDRESS, IAccountingWeb>
    {
        private readonly IAccountingWebService _accountingWebService;   

        // GET: Notice
        public AccountingWebController(IAccountingWebService accountingWebService)
            : base(accountingWebService)
        {
            _accountingWebService = accountingWebService;       
        }

        public override string AddNewForm => "AccountingWebAddNew";

        public override string ControllerName => "AccountingWeb";
        public override string DeleteForm => "_AccountingWebDelete";

        public override string DisplayForm => "_AccountingWebList";
        public override string EditForm => "_AccountingWebEdit";
        public override string FormName => "會計處網址設定";
        public override string FilterForm => "_AccountingWebFilter";

        public override string RptType => throw new NotImplementedException();

        public override Result AfterConfirm(AccountingWebViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
                    foreach (var item in _accountingWebService.AddAccountingWebUniversity(obj))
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
            FormModel.ValueList.Add("UniversityName", "");
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        [HttpPost]
        public ActionResult Filter(string PrimaryKey)
        {
            AccoutingWebParameterRequest Parameter = new AccoutingWebParameterRequest();
            Parameter.UNIVERSITY_NAME = PrimaryKey;
            FormModel.DataList = _accountingWebService.Filter(Parameter).AsPagination(1,10);
            FormModel.PageNumber = 1;
            FormModel.PageSize = 10;
               //var query = accountingWebService.Filter(Parameters);
            return PartialView(DisplayForm, FormModel);
        }
    }
}