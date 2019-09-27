using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Linq.Expressions;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using OpenData.Models;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Helper.Result.Interface;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Domain.ReportVerification.Interface;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    public class QcTExpertiseErrorController : DetailBaseController<QcTExpertiseErrorViewModel, QCT_EXPERTISE_ERROR, IQcTExpertiseError>
    {
        private readonly IQcTExpertiseErrorService _qcTExpertiseErrorService;
        private readonly IQcTeacherExpertiseService _qcTeacherExpertiseService;

        public QcTExpertiseErrorController(
            IQcTExpertiseErrorService qcTExpertiseErrorService
            , IQcTeacherExpertiseService qcTeacherExpertiseService)
            : base(qcTExpertiseErrorService)
        {
            _qcTExpertiseErrorService = qcTExpertiseErrorService;
            _qcTeacherExpertiseService = qcTeacherExpertiseService;
        }

        public override string AddNewForm
        {
            get
            {
                return "_QcTExpertiseErrorAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "QcTExpertiseError";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_QcTExpertiseErrorDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_QcTExpertiseErrorList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_QcTExpertiseErrorEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "學術專長錯誤項目設定";
            }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
            }
        }

        public override string MasterControllerName
        {
            get
            {
                return "QcTeacherExpertise";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => Url.Action("Index", ControllerName, new { PageSize = 10, PageNumber = 1 });

        protected override IResult ServiceAddNewCommit(QcTExpertiseErrorViewModel obj)
        {
            IResult result = new Result();
            result.InnerResults.Add(Service.Add(SetSystemValue(obj, FormMode.AddNew)));
            QcTeacherExpertiseViewModel objTeacherExpertise = _qcTeacherExpertiseService.GetSingle(x => x.TEACHER_KEY.Equals(obj.TEACHER_KEY));
            objTeacherExpertise.QC_TEACHER_SERIAL_KEY += 1;
            objTeacherExpertise.CHECK_STATUS = "Y";
            objTeacherExpertise.TRX_MODE = "Modify";
            objTeacherExpertise.TRX_USER_KEY = HttpContext.User.GetUserKey();
            objTeacherExpertise.LOCAL_HOST_IP = Request.UserHostAddress;
            objTeacherExpertise.LOCAL_HOST_NAME = Request.Url.Host;
            result.InnerResults.Add(_qcTeacherExpertiseService.Update(objTeacherExpertise));
            return result;
        }

        protected override IResult ServiceDeleteCommit(QcTExpertiseErrorViewModel obj)
        {
            IResult result = new Result();
            result.InnerResults.Add(Service.Delete(obj));
            if (Service.GetAll(x => x.TEACHER_KEY.Equals(obj.TEACHER_KEY)).Count() == 0)
            {
                QcTeacherExpertiseViewModel objTeacherExpertise = _qcTeacherExpertiseService.GetSingle(x => x.TEACHER_KEY.Equals(obj.TEACHER_KEY));
                objTeacherExpertise.QC_TEACHER_SERIAL_KEY += 1;
                objTeacherExpertise.CHECK_STATUS = "N";
                objTeacherExpertise.TRX_MODE = "Modify";
                objTeacherExpertise.TRX_USER_KEY = HttpContext.User.GetUserKey();
                objTeacherExpertise.LOCAL_HOST_IP = Request.UserHostAddress;
                objTeacherExpertise.LOCAL_HOST_NAME = Request.Url.Host;
                result.InnerResults.Add(_qcTeacherExpertiseService.Update(objTeacherExpertise));
            }
            return result;
        }

        public override Result AfterConfirm(QcTExpertiseErrorViewModel obj, FormMode mode)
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
            FormModel.Entity = new QcTExpertiseErrorViewModel();
            FormModel.Entity.TEACHER_KEY = Parameter.PrimaryKey;
            var errorColumnList = ContextManager.GetObjectSet(new IP_Web.DataAccess.IP.SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            var errorCodeList = ContextManager.GetObjectSet(new IP_Web.DataAccess.IP.SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("SKILL_ERROR_CODE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            ViewBag.ERROR_COLUMN = new SelectList(errorColumnList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.ERROR_ID = new SelectList(errorCodeList.ToList(), "DATA_ID", "DATA_NAME");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (RouteData.Values.ContainsKey("PrimaryKey"))
                ViewData["PrimaryKey"] = RouteData.Values["PrimaryKey"];
            else
            {
                if (Request.QueryString.AllKeys.Contains("PrimaryKey"))
                    ViewData["PrimaryKey"] = Request.QueryString["PrimaryKey"];
            }
            //if (string.IsNullOrEmpty(Request.QueryString["key"].ToString()))
            //else
            //    ViewData["key"] = Request.QueryString["key"];
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(QcTExpertiseErrorViewModel obj)
        {
            return obj.TEACHER_KEY;
        }

        public override Expression<Func<QCT_EXPERTISE_ERROR, bool>> MasterFieldExpression(string value)
        {
            return x => x.TEACHER_KEY == value;
        }
    }
}