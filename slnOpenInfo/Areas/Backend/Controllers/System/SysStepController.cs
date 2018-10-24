using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SysStepController : MasterBaseController<SysStepViewModel, SBRM_STEP, ISysStep>
    {
        public SysStepController()
            : this(new SysStepService())
        {
        }

        public SysStepController(SysStepService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get
            {
                return "SysStepAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "SysStep";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "SysStepDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_SysStepList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "SysStepEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "站點設定";
            }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return false;
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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