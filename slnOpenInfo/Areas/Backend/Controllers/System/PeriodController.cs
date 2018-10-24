using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.DataAccess.IP;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class PeriodController : EditBaseController<SysPeriodViewModel, SYS_B_PERIOD, ISysPeriod>
    {
        public PeriodController()
            : this(new SysPeriodService())
        {

        }
        public PeriodController(SysPeriodService service)
            : base(service)
        {

        }

        public override string AddNewForm
        {
            get { return "PeriodAddNew"; }
        }

        public override string ControllerName
        {
            get { return "Period"; }
        }

        public override string DeleteForm
        {
            get { return "_PeriodDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_PeriodList"; }
        }

        public override string EditForm
        {
            get { return "_PeriodEdit"; }
        }

        public override string FormName
        {
            get { return "期數設定"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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