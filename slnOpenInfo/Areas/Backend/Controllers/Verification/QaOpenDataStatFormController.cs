using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Reflection;
using System.IO;
using OpenData.ActionFilter;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    public class QaOpenDataStatFormController : MasterBaseController<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, IQaOpenDataStatAuditForm>
    {
        private readonly IQaOpenDataStatFormAuditService _qaOpenDataStatFormAuditService;
        private readonly IQaOpenDataCurrentStatusService _qaOpenDataCurrentStatusService;
        private readonly IQaOpenDataStatAuditResultService _qaOpenDataStatAuditResultService;
        private readonly ISysUserService _userService;
        private readonly IUniversityMtlService _university;
        private readonly ISysSequenceService _seq;
        private readonly int _validationYear = 113;
        private readonly string _validationDeadline = "113年12月23日(一)下午17時";

        public QaOpenDataStatFormController(
            IQaOpenDataStatFormAuditService qaOpenDataStatFormAuditService
            , IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService
            , IQaOpenDataStatAuditResultService qaOpenDataStatAuditResultService
            , ISysUserService userService
            , IUniversityMtlService universityService
            , ISysSequenceService seq

            ) : base(qaOpenDataStatFormAuditService)
        {
            _qaOpenDataStatFormAuditService = qaOpenDataStatFormAuditService;
            _qaOpenDataCurrentStatusService = qaOpenDataCurrentStatusService;
            _qaOpenDataStatAuditResultService = qaOpenDataStatAuditResultService;
            _seq = seq;
            _userService = userService;
            _university = universityService;
            FormModel.FormName = "資訊公開數據檢核作業";
            FormModel.ControllerName = "QaOpenDataStatForm";
            FormModel.DisplayForm = "_QaOpenDataStatFormList";
            FormModel.FilterForm = "_QaOpenDataStatFormFilter";
            FormModel.RptType = string.Empty;
        }

        public override string AddNewForm => "QaOpenDataStatFormAddNew";

        public override string DeleteForm => "QaOpenDataStatFormDelete";

        public override string EditForm => "QaOpenDataStatFormEdit";

        public override bool IsDetialEditForm => false;

        private List<SYS_B_USER> UserList = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).AsNoTracking().ToList();
        private List<SBRD_UNIVERSITY_MTL> UniversityList = ContextManager.GetObjectSet(new SBRD_UNIVERSITY_MTL(), ContextManager.DataAccessIP).AsNoTracking().ToList();

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            string UniversityKey = User.GetUserGroupUniversity();
            if (User.IsUniversity())
            {
                FormModel.DataList = _qaOpenDataStatFormAuditService
                    .GetProcessingAuditForm(User.GetUserKey())
                    .Where(x => x.SECTION.Equals("First", StringComparison.InvariantCulture))
                    .AsPagination(PageIndex, PageSize);
            }
            else
            {
                if (String.IsNullOrEmpty(Parameter.FilterParameters))
                {
                    FormModel.DataList = _qaOpenDataStatFormAuditService
                    .GetProcessingAuditForm(User.GetUserKey())
                    .AsPagination(PageIndex, PageSize);
                }
                else
                {
                    FormModel.DataList = _qaOpenDataStatFormAuditService
                    .GetProcessingAuditForm(User.GetUserKey())
                    .Where(x => x.REPORT_NAME.Contains(Parameter.FilterParameters))
                    .AsPagination(PageIndex, PageSize);
                }
            }
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            ViewData["FinishStatus"] = InitialResult.Success;
            return InitialResult;
        }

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
           .Where(x => x.ACTIVE == "Y")
          .Select(x => new { x.RPT_SEQ, x.PERIOD_KEY, PERIOD_NAME = x.YEAR + "-" + x.SEMESTER })
          .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboPeriod = new SelectList(comboPeriod, "PERIOD_KEY", "PERIOD_NAME");
            string[] displayType = { "Current", "Test" };
            var comboReport = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP)
            .Where(x => x.ACTIVE == "Y" && displayType.Contains(x.DISPLAY_ON_OPENDATA))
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

            var ReportDisplay = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP).AsNoTracking().ToList();
            var auditForm = ContextManager.GetObjectSet(new QA_OPENDATA_STAT_AUDIT_FORM(), ContextManager.DataAccessIP).AsNoTracking().ToList();
            var ReportGroup = ContextManager.GetObjectSet(new SBR_REPORT_GROUP(), ContextManager.DataAccessIP).AsNoTracking().ToList();

            if (Parameter.PrimaryKey != null)
            {
                var definition = (from display in ReportDisplay
                                  join audit in auditForm on display.REPORT_DISPLAY_KEY equals audit.FORM_KEY
                                  join reportgroup in ReportGroup on display.REPORT_GROUP_KEY equals reportgroup.REPORT_GROUP_KEY
                                  where audit.QA_OPENDATA_STAT_KEY.Contains(Parameter.PrimaryKey)
                                  select new
                                  {
                                      display.REPORT_ID,
                                      display.REPORT_NAME,
                                      reportgroup.GROUP_ID
                                  }).FirstOrDefault();

                DefinitionFindAssembly(definition.REPORT_ID, definition.GROUP_ID);
            }

            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public ActionResult Preview(FormDataRequest Parameter)
        {
            string UniversityKey = User.GetUserGroupUniversity();
            IEnumerable<QaOpenDataStatFormAuditViewModel> previewList = _qaOpenDataStatFormAuditService.GetProcessingAuditForm(User.GetUserKey()).Where(x => x.SECTION == "First");
            if (User.IsUniversity())
            {
                result = _qaOpenDataCurrentStatusService.GetUniversityAuditCurrentStatus(UniversityKey);
                if (result.Success.Equals(false))
                    return PartialView("_MessageBox", result);
            }
            var universityName = previewList.FirstOrDefault().AuditResult.Count == 0 ? "" : previewList.FirstOrDefault().AuditResult.FirstOrDefault().UniversityName;
            AuditResultViewModel auditResultViewModel = new AuditResultViewModel(_validationYear, universityName, _validationDeadline, previewList);
            return View("_QaOpenDataStatFormPreview", auditResultViewModel);
        }

        [HttpPost]
        public ActionResult Close(FormDataRequest Parameter)
        {
            var entities = Parameter.PrimaryKey.Split(',');
            foreach (var entity in entities)
            {
                QaOpenDataStatFormAuditViewModel targetObject = _qaOpenDataStatFormAuditService.GetSingle(x => x.QA_OPENDATA_STAT_KEY == entity);
                targetObject.CHECK_STATUS = "Finished";
                targetObject.TRX_MODE = FormMode.Modify.ToString();
                targetObject.LOCAL_HOST_IP = Request.UserHostAddress;
                targetObject.TRX_DATE = _seq.GetSysDateTime();
                targetObject.LOCAL_HOST_NAME = Request.Url.Host;
                IResult result = _qaOpenDataStatFormAuditService.Update(targetObject);
            }
            return Json(new { Page = Parameter.PageNumber, Success = result.Success, message = result.Messages });
        }

        [HttpPost]
        public ActionResult Commit(FormDataRequest Parameter)
        {
            Result results = new Result();
            if (string.IsNullOrEmpty(Parameter.PrimaryKey))
            {
                results.Success = false;
                results.Add(new Result(false)
                {
                    Level = ResultLevel.Warning,
                    Messages = "請勾選一筆資料列"
                });
                results.Messages = "檢核完成";
                TempData["Restult"] = results;
                var messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = results });
                return Json(new { success = false, Page = Parameter.PageNumber, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
            }
            else
            {
                var entities = Parameter.PrimaryKey.Split(',');
                foreach (var entity in entities)
                {
                    QaOpenDataStatAuditResultViewModel targetObject = new QaOpenDataStatAuditResultViewModel();

                    targetObject.AUDIT_RESULT_KEY = _seq.GetsysKey("SEQ_RPT");
                    targetObject.AUDIT_RESULT_SERIAL_KEY = 1;
                    targetObject.QA_OPENDATA_STAT_KEY = entity;
                    targetObject.UNIVERSITY_KEY = User.GetUserGroupUniversity();
                    targetObject.ERROR_ID = "已檢核";
                    targetObject.COMMENT = string.Empty;
                    targetObject.ACTIVE = "Y";
                    targetObject.TRX_MODE = FormMode.AddNew.ToString();
                    targetObject.TRX_DATE = _seq.GetSysDateTime();
                    targetObject.TRX_USER_KEY = User.GetUserKey();
                    targetObject.TRX_USER_SERIAL_KEY = 1;
                    targetObject.LOCAL_HOST_IP = Request.UserHostAddress;
                    targetObject.LOCAL_HOST_NAME = Request.Url.Host;
                    IResult result = _qaOpenDataStatAuditResultService.Add(targetObject);
                    results.Add(result);
                }
                results.Title = FormModel.FormName;
                results.Success = !results.InnerResults.Any(x => x.Success == false);
                results.Messages = results.Success ? "檢核完成" : "部份作業錯誤，請通知作業小組";
                TempData["Restult"] = results;
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = results });
                return Json(new { success = results.Success, Page = Parameter.PageNumber, target = $"{FormModel.DisplayForm}{"replacetarget"}", messageUrl });
            }
        }

        public void DefinitionFindAssembly(string definitionID, string reportGroupID)
        {
            var definitionName = definitionID + "DefinitionCollection";
            string targetClassName = $"IP_Web.Domain.{reportGroupID}.ServiceLayer.StatDefinition.{definitionName}";
            Assembly targetAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .Where(x => x.GetName().Name.Equals($"IP_Web.Domain.{reportGroupID}", StringComparison.InvariantCulture)).FirstOrDefault();
            Type targetClassType = targetAssembly.GetType(targetClassName);
            var targetClassinstance = Activator.CreateInstance(targetClassType);
            MethodInfo targetMethodInfo = targetClassType.GetMethod("GetVersion", new Type[] { typeof(bool) });
            var result = targetMethodInfo.Invoke(targetClassinstance, new object[] { true });
            ViewData["Definition"] = result;
        }

        [LogActionFilter(UserID = "DataValidation")]
        public ActionResult Download(string user, string fileType)
        {
            var universityId = _userService.Find(x => x.USER_NAME.Equals(user)).ORGAN_ID;
            var universityName = universityId.Equals("AD") ? "AllReports" : _university.Find(x => x.STAT_UNIVERSITY_ID.Equals(universityId)).UNIVERSITY_CHT_NAME;
            string fileName = $"{universityName}.{fileType}";
            string filePath = Server.MapPath($"~/Download/University/{universityName}.{fileType}");
            string contentType = "application/zip, application/octet-stream";
            ViewData["fileName"] = $"{user}.{fileType}";

            if (!user.Equals(User.Identity.Name))
            {
                return Content("非法的下載，你只能下載該校檔案");
            }

            if (!universityId.Equals("N"))
            {
                try
                {
                    if (fileType.Equals("xlsx"))
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    if (fileType.Equals("zip"))
                        contentType = "application/zip, application/octet-stream";

                    Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                    return File(stream, contentType, fileName);
                }
                catch (Exception)
                {
                    return Content($"查無此檔案資料,煩請聯絡校務資訊公開管理者：05-5342601#5375 ,告知檢核完整下載未能找到該校檔案path:{filePath}");
                }
            }
            else
                return Content($"{user}查無ORGAN_ID學校對應ID:{universityId},煩請聯絡校務資訊公開管理者：05-5342601#5375 ,告知檢核完整下載未能找到該校檔案");
        }

        /// <summary>
        /// 代理方法：轉發到前台Report Controllers的Read方法
        /// </summary>
        public ActionResult ProxyReportRead(string reportId, string filterParameters)
        {
            // 使用完整路徑強制調用Backend路由
            var url = $"/Backend/{reportId}/Read";
            
            // 這裡可以使用HttpClient或其他方式來調用前台Controller
            // 或者直接返回一個包含iframe的View來載入前台內容
            var iframeUrl = $"/Backend/{reportId}/Read?FilterParameters={filterParameters}";
            ViewBag.IframeUrl = iframeUrl;
            
            return PartialView("_ProxyReportRead");
        }
    }
}