using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using OpenData.Models;
using IP_Web.Service.ReportVerification.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using IP_Web.Service.ReportVerification.Commands;
using System.Collections.Generic;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.Report.PageParameter;
using IP_Web.Service.System.Interface;
using Infrastructure.Helper.Result.Interface;
using IP_Web.Service.ReportVerification.Parameters;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    public class QcTeacherExpertiseController : MasterFormBaseController<QcTeacherExpertiseViewModel, QC_TEACHER_EXPERTISE, IQcTeacherExpertise>
    {
        private readonly IQcTeacherExpertiseService _qcTeacherExpertiseService;
        private readonly ISysSequenceService _seq;
        public override bool IsDetialEditForm => true;

        public override string BaseLayoutPage => "";

        public override bool UsePartialEditPage => false;

        public override bool UsePartialDeletePage => false;

        public QcTeacherExpertiseController(
            IQcTeacherExpertiseService qcTeacherExpertiseService, ISysSequenceService sysSeqService)
            : base(qcTeacherExpertiseService, sysSeqService)
        {
            _seq = sysSeqService;
            _qcTeacherExpertiseService = qcTeacherExpertiseService;
            FormModel.FormName = "教師學術專長檢核";
            FormModel.ControllerName = "QcTeacherExpertise";
            FormModel.DisplayForm = "_QcTeacherExpertiseList";
            FormModel.FilterForm = "_QcTeacherExpertiseFilter";
            FormModel.RptType = "QcTeacherExpertise";
            FormModel.AddNewForm = "QcTeacherExpertiseAddNew";
            FormModel.EditForm = "QcTeacherExpertiseEdit";
            FormModel.DeleteForm = "QcTeacherExpertiseDelete";
        }

        public override Result AfterConfirm(QcTeacherExpertiseViewModel obj, FormMode mode)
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

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            string userKey = HttpContext.User.GetUserKey();
            string CheckUniversity = GetValidateUniversityKey(userKey);
            ViewData["token"] = CheckUniversity;
            var checkStatus = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="未檢核", Value="N" },
                new SelectListItem {    Text ="已檢核", Value="Y" },
            }, "Value", "Text");
            ViewBag.CheckStatus = checkStatus;

            if (FormModel.PageNumber == 0)
                FormModel.PageNumber = DefaultPageNumber;
            ///如應檢核工作全部完成，且無任何新的派單則顯示空
            if (!string.IsNullOrEmpty(CheckUniversity))
                FormModel.DataList = Service.GetAll(x => x.UNIVERSITY_KEY.Equals(CheckUniversity) && x.CHECK_STATUS.Equals("N"))
                    .Where(x => x.TrxUser.Equals(userKey))
                    .OrderBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x=>x.RPT_SEQ)
                    .AsPagination(FormModel.PageNumber);
            else
                FormModel.DataList = Service.GetAll(x => x.UNIVERSITY_KEY.Equals("N") && x.CHECK_STATUS.Equals("N"))
                    .Where(x => x.TrxUser.Equals(userKey))
                    .OrderBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.RPT_SEQ)
                    .AsPagination(FormModel.PageNumber);
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        private string GetValidateUniversityKey(string userKey)
        {
            string checkUniversity = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from qcTeacherExpertise in db.QC_TEACHER_EXPERTISE
                             join qcUniversityList in db.SQCM_UNIVERSITY on qcTeacherExpertise.UNIVERSITY_KEY equals qcUniversityList.UNIVERSITY_KEY
                             join swipEntity in db.SWIP_ENTITY on qcUniversityList.UNIVERSITY_KEY equals swipEntity.ENTITY_KEY
                             where swipEntity.ENTITY_STATUS.Equals("QC") && qcUniversityList.QC_USER_KEY.Equals(userKey)
                             group qcTeacherExpertise by
                             qcTeacherExpertise.UNIVERSITY_KEY into g
                             select new
                             {
                                 UNIVERSITY_KEY = g.Key.ToString(),
                                 Count = g.Count() > 0
                             }).OrderBy(x => x.UNIVERSITY_KEY).AsNoTracking();
                ///檢驗人員應檢核學校
                ///如數目為0則輸入空字串
                if (query.Count() > 0)
                    checkUniversity = query.ToList().FirstOrDefault().UNIVERSITY_KEY;
                else
                    checkUniversity = string.Empty;
                db.Dispose();
            };
            return checkUniversity;
        }

        public override IEnumerable<QcTeacherExpertiseViewModel> FilterExecuting(string Parameter)
        {
            QcTeacherExpertiseParameters parameters = ParameterTranslate.Deserialize<QcTeacherExpertiseParameters>(Parameter);
            string userKey = HttpContext.User.GetUserKey();
            IEnumerable<QcTeacherExpertiseViewModel> dataList = _qcTeacherExpertiseService.GetAll().Where(x => x.TrxUser == userKey);
            if (!string.IsNullOrEmpty(parameters.Token))
            {
                ViewData["token"] = parameters.Token;
                dataList = dataList.Where(x => x.UNIVERSITY_KEY == parameters.Token);
            }
            if (!string.IsNullOrEmpty(parameters.Status))
                dataList = dataList.Where(x => x.CHECK_STATUS == parameters.Status);
            return dataList.OrderBy(x=>x.UNIVERSITY_ID).ThenBy(x => x.RPT_SEQ);
        }

        public ActionResult AjaxCorrect(string qcTeacherKey, int page)
        {
            var command = new TeacherExpertiseValidatedCommand(qcTeacherKey, HttpContext.User.GetUserKey(), Request.UserHostAddress, Request.Url.Host);
            var teacherExpertiseResult = _qcTeacherExpertiseService.ExpertiseValidated(command);
            result.InnerResults.Add(teacherExpertiseResult);
            return Json(new { isok = true, Page = page });
        }

        public ActionResult ValidateFinished(string universityKey, int page)
        {
            var command = new ValidateFinishedCommand(universityKey, HttpContext.User.GetUserKey(), Request.UserHostAddress, Request.Url.Host);
            var result = _qcTeacherExpertiseService.ValidateFinished(command);
            if (result.Success is false)
            {
                Result systemResult = new Result();
                systemResult.Add(result);
                return PartialView("_MessageBox", systemResult);
            }
            string userKey = HttpContext.User.GetUserKey();
            string CheckUniversity = GetValidateUniversityKey(userKey);
            return Json(new { isok = true, Page = page, token = CheckUniversity });
        }
    }
}