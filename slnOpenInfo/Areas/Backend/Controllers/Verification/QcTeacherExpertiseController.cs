using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Extension.Pagination;
using IP_Web.Service.System.ViewModel;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.Service.BaseInterface;
using IP_Web.ReportBase.DataRequest;
using OpenData.Models;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    public class QcTeacherExpertiseController : MasterBaseController<QcTeacherExpertiseViewModel, QC_TEACHER_EXPERTISE, IQcTeacherExpertise>
    {
        public QcTeacherExpertiseController()
            : this(new QcTeacherExpertiseService())
        {
        }

        public QcTeacherExpertiseController(QcTeacherExpertiseService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "QcTeacherExpertiseAddNew"; }
        }

        public override string ControllerName
        {
            get { return "QcTeacherExpertise"; }
        }

        public override string DeleteForm
        {
            get { return "QcTeacherExpertiseDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_QcTeacherExpertiseList"; }
        }

        public override string EditForm
        {
            get { return "QcTeacherExpertiseEdit"; }
        }

        public override string FormName
        {
            get
            {
                return "教師學術專長檢核";
            }
        }

        public override bool IsDetialEditForm
        {
            get { return false; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            string userKey = HttpContext.User.GetUserKey();
            string CheckUniversity = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from qcTeacherExpertise in db.QC_TEACHER_EXPERTISE
                             join qcUniversityList in db.SQCM_UNIVERSITY.Where(x => x.QC_USER_KEY.Equals(userKey)) on qcTeacherExpertise.UNIVERSITY_KEY equals qcUniversityList.UNIVERSITY_KEY
                             where qcTeacherExpertise.CHECK_STATUS.Equals("N")
                             group qcTeacherExpertise by
                             qcTeacherExpertise.UNIVERSITY_KEY into g
                             select new
                             {
                                 UNIVERSITY_KEY = g.Key.ToString(),
                                 Count = g.Count() > 0
                             }).AsNoTracking();
                ///檢驗人員應檢核學校
                ///如數目為0則輸入空字串
                if (query.Count() > 0)
                    CheckUniversity = query.ToList().FirstOrDefault().UNIVERSITY_KEY;
                else
                    CheckUniversity = string.Empty;
                db.Dispose();
            };

            //var userTable = ContextManager.GetObjectSet(new SQCM_UNIVERSITY(), "SQCM_UNIVERSITY_QCT_EXPERTISE").Where(x => x.ACTIVE.Equals("Y") && x.QC_USER_KEY.Equals(userKey)).AsNoTracking();
            ///加入記憶體，增加快速讀取
            //List<QcTeacherExpertiseViewModel> viewModelList = MemoryCache.Cache.Get("此參數暫時無用，未來列入修改", "QcTeacherExpertiseViewModel", () => Service.GetAll());
            //FormModel.DataList = viewModelList.Where(x => x.UNIVERSITY_KEY.Equals(userTable.UNIVERSITY_KEY)).AsPagination(base.PageIndex);

            ///如應檢核工作全部完成，且無任何新的派單則顯示空
            if (!string.IsNullOrEmpty(CheckUniversity))
                FormModel.DataList = Service.GetAll(x => x.UNIVERSITY_KEY.Equals(CheckUniversity) && x.CHECK_STATUS.Equals("N")).OrderBy(x => x.RPT_SEQ).AsPagination(base.PageIndex);
            else
                FormModel.DataList = Service.GetAll(x => x.UNIVERSITY_KEY.Equals("N") && x.CHECK_STATUS.Equals("N")).OrderBy(x => x.RPT_SEQ).AsPagination(base.PageIndex);
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public ActionResult AjaxCorrect(string qcTeacherKey, int page)
        {
            QcTeacherExpertiseService qcTeacherExpertise = new QcTeacherExpertiseService();
            QcTeacherExpertiseViewModel objTeacherExpertise = qcTeacherExpertise.GetSingle(x => x.QC_TEACHER_KEY.Equals(qcTeacherKey));
            objTeacherExpertise.QC_TEACHER_SERIAL_KEY += 1;
            objTeacherExpertise.CHECK_STATUS = "Y";
            objTeacherExpertise.TRX_MODE = "Modify";
            objTeacherExpertise.TRX_USER_KEY = HttpContext.User.GetUserKey();
            objTeacherExpertise.LOCAL_HOST_IP = Request.UserHostAddress;
            objTeacherExpertise.LOCAL_HOST_NAME = Request.Url.Host;
            result.InnerResults.Add(qcTeacherExpertise.Update(objTeacherExpertise));
            QcTExpertiseErrorService qctErrorService = new QcTExpertiseErrorService();
            QcTExpertiseErrorViewModel ErrorModel = new QcTExpertiseErrorViewModel();
            ErrorModel.EXPERTISE_ERROR_KEY = ISysSeqService.GetsysKey("SEQ_RPT");
            ErrorModel.EXPERTISE_ERROR_SERIAL_KEY = 1;
            ErrorModel.TEACHER_KEY = objTeacherExpertise.TEACHER_KEY;
            ErrorModel.ERROR_COLUMN = "CORRECT";
            ErrorModel.ERROR_ID = "A";
            ErrorModel.COMMENT = string.Empty;
            ErrorModel.ACTIVE = "Y";
            ErrorModel.TRX_DATE = ISysSeqService.GetSysDateTime();
            ErrorModel.TRX_MODE = "AddNew";
            ErrorModel.TRX_USER_KEY = HttpContext.User.GetUserKey();
            ErrorModel.TRX_USER_SERIAL_KEY = 1;
            ErrorModel.LOCAL_HOST_IP = Request.UserHostAddress;
            ErrorModel.LOCAL_HOST_NAME = Request.Url.Host;
            result.InnerResults.Add(qctErrorService.Add(ErrorModel));

            return Json(new { isok = true, Page = page });
        }
    }
}