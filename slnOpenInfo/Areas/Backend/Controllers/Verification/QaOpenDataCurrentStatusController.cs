using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Helper.Result.Interface;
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
        }

        //public QaOpenDataCurrentStatusController(QaOpenDataCurrentStatusService service)
        //  : base(service)
        //{
        //}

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
            //IQaOpenDataCurrentStatusService OpenDataCurrentStatus = Service as IQaOpenDataCurrentStatusService;
            result = _qaOpenDataCurrentStatusService.SendUndoReportNotify(UniversityId);
            if (result.InnerResults.Any(x => x.Messages.Equals("寄送成功")))
            {
                AddAuditNotifyTimes(UniversityId);
            }
            if (result != null || result.InnerResults.Count > 0)
            {
                TempData["Restult"] = result;
                string messageUrl = Url.Action("_MessageBox", ControllerName, new { Result = result });
                return Json(new { success = false, target = string.Format("{0}{1}", DisplayForm, "replacetarget"), messageUrl });
            }
            return View("_QaOpenDataCurrentStatusList", FormModel);
        }

        private IResult AddAuditNotifyTimes(string UniversityId)
        {
            ISysSequenceService Sequence = new SysSequenceService();
            ISysPeriodService Period = new SysPeriodService();
            QaOpenDataCurrentStatusViewModel TargetCurrentStatusObj = Service.GetSingle(x => x.STAT_UNIVERSITY_ID.Equals(UniversityId));
            QaOpenDataStatAuditNotifyService AuditNotifyService = new QaOpenDataStatAuditNotifyService();
            QaOpenDataStatAuditNotifyViewModel AuditNotify = new QaOpenDataStatAuditNotifyViewModel();
            if (AuditNotifyService.GetAll().Any(x => x.UNIVERSTIY_KEY.Equals(TargetCurrentStatusObj.UNIVERSITY_KEY)))
            {
                AuditNotify = AuditNotifyService.GetSingle(x => x.UNIVERSTIY_KEY.Equals(TargetCurrentStatusObj.UNIVERSITY_KEY));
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