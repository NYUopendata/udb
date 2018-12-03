using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Template;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    public class QaOpenDataCurrentStatusController : MasterBaseController<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, IQaOpenDataCurrentStatus>
    {
        public QaOpenDataCurrentStatusController() : this(new QaOpenDataCurrentStatusService())
        {
        }

        public QaOpenDataCurrentStatusController(QaOpenDataCurrentStatusService service)
          : base(service)
        {
        }

        public override string AddNewForm => "";

        public override string ControllerName => "QaOpenDataCurrentStatus";

        public override string DeleteForm => "";

        public override string DisplayForm => "_QaOpenDataCurrentStatusList";

        public override string EditForm => "_QaOpenDataCurrentStatusDetial";

        public override string FormName => "資訊公開數據檢核作業進度一覽";

        public override string FilterForm => "";

        public override string RptType => "Verification";

        public override bool IsDetialEditForm => false;

        public override Result AfterConfirm(QaOpenDataCurrentStatusViewModel obj, FormMode mode)
        {
            throw new NotImplementedException();
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            return InitialResult;
        }

        public ActionResult SendUndoNotify(string UniversityId)
        {
            IQaOpenDataCurrentStatusService OpenDataCurrentStatus = Service as IQaOpenDataCurrentStatusService;
            result = OpenDataCurrentStatus.SendUndoReportNotify(UniversityId);
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = string.Format("{0}{1}", DisplayForm, "replacetarget"), messageUrl });
            }
            return View("_QaOpenDataCurrentStatusList", FormModel);
        }
    }
}