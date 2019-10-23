using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.DataAccess.IP;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class PeriodController : EditBaseController<SysPeriodViewModel, SYS_B_PERIOD, ISysPeriod>
    {
        public PeriodController(ISysPeriodService sysPeriodService)
            : base(sysPeriodService)
        {
            this.FormName = "期數設定";
            this.ControllerName = "Period";
            this.DisplayForm = "_PeriodList";
            this.FilterForm = "";
            this.RptType = "";
        }

        public override string AddNewForm => "PeriodAddNew";

        public override string DeleteForm => "_PeriodDelete";

        public override string EditForm => "_PeriodEdit";

        public override Result AfterConfirm(SysPeriodViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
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

        // GET: Period
    }
}