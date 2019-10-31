using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SysStepController : MasterBaseController<SysStepViewModel, SBRM_STEP, ISysStep>
    {
        public SysStepController(ISysStepService sysStepService)
            : base(sysStepService)
        {
            FormModel.FormName = "站點設定";
            FormModel.ControllerName = "SysStep";
            FormModel.DisplayForm = "_SysStepList";
            FormModel.FilterForm = "_AccountingWebFilter";
            FormModel.RptType = string.Empty;
        }

        public override string AddNewForm => "SysStepAddNew";
        public override string DeleteForm => "SysStepDelete";
        public override string EditForm => "SysStepEdit";
        public override bool IsDetialEditForm => false;

        public override Result AfterConfirm(SysStepViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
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
    }
}