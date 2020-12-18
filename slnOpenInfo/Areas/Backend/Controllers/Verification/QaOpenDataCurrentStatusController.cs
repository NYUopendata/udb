using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    public class QaOpenDataCurrentStatusController : MasterBaseController<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, IQaOpenDataCurrentStatus>
    {
        private readonly IQaOpenDataCurrentStatusService _qaOpenDataCurrentStatusService;

        public QaOpenDataCurrentStatusController(IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService) : base(qaOpenDataCurrentStatusService)
        {
            _qaOpenDataCurrentStatusService = qaOpenDataCurrentStatusService;
            FormModel.FormName = "資訊公開數據檢核作業進度一覽";
            FormModel.ControllerName = "QaOpenDataCurrentStatus";
            FormModel.DisplayForm = "_QaOpenDataCurrentStatusList";
            FormModel.FilterForm = "";
            FormModel.RptType = "Verification";
        }

        public override string AddNewForm => "";

        public override string DeleteForm => "";

        public override string EditForm => "_QaOpenDataCurrentStatusDetial";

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

        [HttpPost]
        public ActionResult SendUndoNotify(string UniversityId)
        {
            string userKey = User.GetUserKey();
            result.InnerResults.Add(AddAuditNotifyTimes(UniversityId));
            if (!result.InnerResults.Any(x => x.Success==false))
            {
                result = _qaOpenDataCurrentStatusService.SendUndoReportNotify(UniversityId);
            }
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target =$"{DisplayForm}{"replacetarget"}", messageUrl });
            }
            return View("_QaOpenDataCurrentStatusList", FormModel);
        }

        private IResult AddAuditNotifyTimes(string UniversityId)
        {
            ISysSequenceService Sequence = new SysSequenceService();
            ISysPeriodService Period = new SysPeriodService();
            QaOpenDataCurrentStatusViewModel TargetCurrentStatusObj = Service.GetSingle(x => x.STAT_UNIVERSITY_ID==UniversityId);
            QaOpenDataStatAuditNotifyService AuditNotifyService = new QaOpenDataStatAuditNotifyService();
            QaOpenDataStatAuditNotifyViewModel AuditNotify = new QaOpenDataStatAuditNotifyViewModel();
            var auditNotifyModel=AuditNotifyService.GetAll(x => x.UNIVERSTIY_KEY == TargetCurrentStatusObj.UNIVERSITY_KEY).Where(x => x.YEAR == TargetCurrentStatusObj.YEAR).FirstOrDefault();
            if (auditNotifyModel!=null)
            {
                AuditNotify = AuditNotifyService.GetSingle(x => x.UNIVERSTIY_KEY==TargetCurrentStatusObj.UNIVERSITY_KEY && x.PERIOD_KEY== auditNotifyModel.PERIOD_KEY);
                AuditNotify.AUDIT_NOTIFY_SERIAL_KEY = AuditNotify.AUDIT_NOTIFY_SERIAL_KEY + 1;
                AuditNotify.NOTIFY_COUNT = AuditNotify.NOTIFY_COUNT + 1;
                AuditNotify.TRX_MODE = FormMode.Modify.ToString();
                AuditNotify.TRX_DATE = ISysSeqService.GetSysDateTime();
                AuditNotify.LOCAL_HOST_IP = Request.UserHostAddress;
                AuditNotify.LOCAL_HOST_NAME = Request.Url.Host;
                return AuditNotifyService.Update(AuditNotify);
            }
            else
            {
                AuditNotify.AUDIT_NOTIFY_KEY = Sequence.GetsysKey("SEQ_RPT");
                AuditNotify.AUDIT_NOTIFY_SERIAL_KEY = 1;
                AuditNotify.SECTION = TargetCurrentStatusObj.SECTION;
                AuditNotify.PERIOD_KEY = Period.GetSingle(x => x.YEAR.Equals(TargetCurrentStatusObj.YEAR) && x.SEMESTER.Equals(TargetCurrentStatusObj.SEMESTER)).PERIOD_KEY;
                AuditNotify.UNIVERSTIY_KEY = TargetCurrentStatusObj.UNIVERSITY_KEY;
                AuditNotify.ITEM_TYPE = "OpenDataAudit";
                AuditNotify.NOTIFY_COUNT = 1;
                AuditNotify.ACTIVE = "Y";
                AuditNotify.TRX_MODE = FormMode.AddNew.ToString();
                AuditNotify.TRX_DATE = ISysSeqService.GetSysDateTime();
                AuditNotify.LOCAL_HOST_IP = Request.UserHostAddress;
                AuditNotify.LOCAL_HOST_NAME = Request.Url.Host;
                AuditNotify.TRX_USER_KEY = HttpContext.User.GetUserKey();
                AuditNotify.TRX_USER_SERIAL_KEY = 1;
                return AuditNotifyService.Add(AuditNotify);
            }
        }
    }
}