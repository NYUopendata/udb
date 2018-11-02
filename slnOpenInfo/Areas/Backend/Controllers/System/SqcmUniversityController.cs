using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SqcmUniversityController : DetailBaseController<SqcmUniversityViewModel, SQCM_UNIVERSITY, SqcmUniversity>
    {
        public SqcmUniversityController()
            : this(new SqcmUniversityService(), new SqcmUniversity())
        {
        }

        public SqcmUniversityController(SqcmUniversityService service, SqcmUniversity entity)
            : base(service, entity)
        {
        }

        public override string AddNewForm
        {
            get
            {
                return "_SqcmUniversityAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "SqcmUniversity";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_SqcmUniversityDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_SqcmUniversityList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_SqcmUniversityEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "學校檢測資料設定";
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
                return "SqcmUniversity";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 });

        protected override IResult ServiceAddNewCommit(SqcmUniversityViewModel obj)
        {
            IResult result = new Result();
            obj.QC_DATE = ISysSeqService.GetSysDateTime();
            result.InnerResults.Add(Service.Add(SetSystemValue(obj, FormMode.AddNew)));
            //QcTeacherExpertiseService qcTeacherExpertise = new QcTeacherExpertiseService();
            //QcTeacherExpertiseViewModel objTeacherExpertise = qcTeacherExpertise.GetSingle(x => x.TEACHER_KEY.Equals(obj.TEACHER_KEY));
            //objTeacherExpertise.QC_TEACHER_SERIAL_KEY += 1;
            //objTeacherExpertise.CHECK_STATUS = "Y";
            //objTeacherExpertise.TRX_MODE = "Modify";
            //objTeacherExpertise.TRX_USER_KEY = HttpContext.User.GetUserKey();
            //objTeacherExpertise.LOCAL_HOST_IP = Request.UserHostAddress;
            //objTeacherExpertise.LOCAL_HOST_NAME = Request.Url.Host;
            //result.InnerResults.Add(qcTeacherExpertise.Update(objTeacherExpertise));
            return result;
            //return base.ServiceCommit(obj);
        }

        public override Result AfterConfirm(SqcmUniversityViewModel obj, FormMode mode)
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
            FormModel.Entity = new SqcmUniversityViewModel();
            FormModel.Entity.UNIVERSITY_KEY = Parameter.MasterPrimaryKey;
            var qcStepList = ContextManager.GetObjectSet(new SBRM_STEP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.STEP_TYPE.Equals("QC")).Select(c => new { c.STEP_KEY, c.STEP_NAME }).AsNoTracking().ToList();
            var qcStepUserMatchList = ContextManager.GetObjectSet(new SBRM_STEP_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).Select(c => new { c.STEP_KEY, c.USER_KEY }).AsNoTracking().ToList();
            var userList = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).Select(c => new { c.USER_KEY, c.USER_ID, c.USER_NAME }).AsNoTracking().ToList();

            var stepUserList = from step in qcStepList
                               join qcStepUserMatch in qcStepUserMatchList on step.STEP_KEY equals qcStepUserMatch.STEP_KEY
                               join user in userList on qcStepUserMatch.USER_KEY equals user.USER_KEY
                               select new
                               {
                                   USER_KEY = user.USER_KEY,
                                   USER_NAME = user.USER_NAME
                               };
            var CheckColumnList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_COLUMN")).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            var qcTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("QC_TYPE")).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            ViewBag.CHECK_COLUMN = new SelectList(CheckColumnList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.QC_TYPE = new SelectList(qcTypeList.ToList(), "DATA_ID", "DATA_NAME");

            ViewBag.STEP = new SelectList(qcStepList.ToList(), "STEP_KEY", "STEP_NAME");
            ViewBag.QC_USER = new SelectList(stepUserList.ToList(), "USER_KEY", "USER_NAME");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///
            if (RouteData.Values.ContainsKey("PrimaryKey"))
                ViewData["PrimaryKey"] = RouteData.Values["PrimaryKey"];
            else
            {
                if (Request.QueryString.AllKeys.Contains("PrimaryKey"))
                    ViewData["PrimaryKey"] = Request.QueryString["PrimaryKey"];
            }
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(SqcmUniversityViewModel obj)
        {
            return obj.UNIVERSITY_KEY;
        }

        public override Expression<Func<SQCM_UNIVERSITY, bool>> MasterFieldExpression(string value)
        {
            return x => x.UNIVERSITY_KEY == value;
        }
    }
}