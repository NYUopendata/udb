using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Helper.Result.Interface;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    public class QaOpenDataStatFormController : MasterBaseController<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, IQaOpenDataStatAuditForm>
    {
        private readonly IQaOpenDataStatFormAuditService _qaOpenDataStatFormAuditService;
        private readonly IQaOpenDataCurrentStatusService _qaOpenDataCurrentStatusService;

        public QaOpenDataStatFormController(
            IQaOpenDataStatFormAuditService qaOpenDataStatFormAuditService
            , IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService

            ) : base(qaOpenDataStatFormAuditService)
        {
            _qaOpenDataStatFormAuditService = qaOpenDataStatFormAuditService;
        }

        public override string AddNewForm => "QaOpenDataStatFormAddNew";

        public override string ControllerName => "QaOpenDataStatForm";

        public override string DeleteForm => "QaOpenDataStatFormDelete";

        public override string DisplayForm => "_QaOpenDataStatFormList";

        public override string EditForm => "QaOpenDataStatFormEdit";

        public override string FormName => "資訊公開數據檢核作業";

        public override string FilterForm => string.Empty;

        public override string RptType => throw new NotImplementedException();

        public override bool IsDetialEditForm => false;

        public override Result AfterConfirm(QaOpenDataStatFormAuditViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            switch (mode)
            {
                case FormMode.AddNew:
                    break;

                case FormMode.Modify:
                    obj.CHECK_STATUS = "Y";
                    break;
            }

            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check

            var comboPeriod = ContextManager.GetObjectSet(new SYS_B_PERIOD(), ContextManager.DataAccessIP)
           .Where(x => x.ACTIVE.Equals("Y"))
          .Select(x => new { x.RPT_SEQ, x.PERIOD_KEY, PERIOD_NAME = x.YEAR + "-" + x.SEMESTER })
          .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboPeriod = new SelectList(comboPeriod, "PERIOD_KEY", "PERIOD_NAME");
            string[] displayType = { "Current", "Test" };
            var comboReport = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP)
            .Where(x => x.ACTIVE.Equals("Y") && displayType.Contains(x.DISPLAY_ON_OPENDATA))
           .Select(x => new
           { x.RPT_SEQ, FORM_KEY = x.REPORT_DISPLAY_KEY, FORM_NAME = x.REPORT_NAME })
           .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboReport = new SelectList(comboReport, "FORM_KEY", "FORM_NAME");

            Dictionary<string, string> stage = new Dictionary<string, string>
            {
                { "First", "第一階段" },
                { "Second", "第二階段" }
            };
            ViewBag.comboStage = new SelectList(stage, "Key", "Value");

            Dictionary<string, string> operationMode = new Dictionary<string, string>
            {
                { "Processing", "作業中" },
                { "Finished", "已完成" }
            };
            ViewBag.comboOperationMode = new SelectList(operationMode, "Key", "Value");

            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            string UniversityKey = User.GetUserGroupUniversity();
            FormModel.DataList = _qaOpenDataStatFormAuditService.GetProcessingAuditForm(User.GetUserKey()).AsPagination(PageIndex, PageSize);
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            ViewData["FinishStatus"] = InitialResult.Success;
            return InitialResult;
        }

        public ActionResult Preview(FormDataRequest Parameter)
        {
            string UniversityKey = User.GetUserGroupUniversity();
            List<QaOpenDataStatFormAuditViewModel> previewList = _qaOpenDataStatFormAuditService.GetProcessingAuditForm(User.GetUserKey());
            if (User.IsUniversity())
            {
                result = _qaOpenDataCurrentStatusService.GetUniversityAuditCurrentStatus(UniversityKey);
                if (result.Success.Equals(false))
                    return PartialView("_MessageBox", result);
            }
            return View("_QaOpenDataStatFormPreview", previewList);
        }

        public ActionResult Close(FormDataRequest Parameter)
        {
            QaOpenDataStatFormAuditViewModel targetObject = _qaOpenDataStatFormAuditService.GetSingle(x => x.QA_OPENDATA_STAT_KEY.Equals(Parameter.PrimaryKey));
            targetObject.CHECK_STATUS = "Finished";
            targetObject.TRX_MODE = FormMode.Modify.ToString();
            targetObject.LOCAL_HOST_IP = Request.UserHostAddress;
            targetObject.LOCAL_HOST_NAME = Request.Url.Host;
            IResult result = _qaOpenDataStatFormAuditService.Update(targetObject);
            return RedirectToAction("Index", Parameter.PageNumber);
        }
    }
}