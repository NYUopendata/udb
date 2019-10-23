using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.Service.System;
using IP_Web.DataAccess.IP;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SystemDetailController : EditBaseController<SysSystemDetailViewModel, SYS_SYSTEM_DET, ISysSystemDetail>
    {
        // GET: SystemDetail
        public SystemDetailController(ISysSystemDetailService sysSystemDetailService)
            : base(sysSystemDetailService)
        {
            this.FormName = "整合學制設定";
            this.ControllerName = "SystemDetail";
            this.DisplayForm = "_SystemDetailList";
            this.FilterForm = "";
            this.RptType = "";
        }

        public override string AddNewForm => "SystemDetailAddNew";

        public override string DeleteForm => "_SystemDetailDelete";

        public override string EditForm => "_SystemDetailEdit";

        public override Result AfterConfirm(SysSystemDetailViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:

                    break;

                case FormMode.Modify:
                    break;

                case FormMode.Delete:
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
    }
}