using C1MvcQueryCheck.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseModel;
using System.Linq.Expressions;
using IP_Web.Extension.Pagination;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Collections;
using C1MvcQueryCheck.Models;
using C1MvcQueryCheck.Models.DataRequest;

namespace C1MvcQueryCheck.Controllers.System
{
    public class SysStepUserController : DetailBaseController<SysStepUserViewModel, SBRM_STEP_USER, SysStepUser>
    {
        public SysStepUserController()
            : this(new SysStepUserService(),new SysStepUser())
        {

        }
        public SysStepUserController(SysStepUserService service, SysStepUser entity)
            : base(service, entity)
        {

        }

        public override string AddNewForm
        {
            get
            {
                return "_SysStepUserAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "SysStepUser";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_SysStepUserDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_SysStepUserList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_SysStepUserEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "站對對應使用者";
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
                return "SysStep";
            }
        }

        public override Result AfterConfirm(ref SysStepUserViewModel obj, FormMode mode)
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
            FormModel.Entity = new SysStepUserViewModel();
            FormModel.Entity.STEP_KEY = Parameter.PrimaryKey;
            var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), typeof(SYS_B_USER).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var stepUserTable = ContextManager.GetObjectSet(new SBRM_STEP_USER(), typeof(SBRM_STEP_USER).Name).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            IEnumerable UserDifference = (from user in userTable
                                          where !(
                                       from usergroup in userTable
                                       join g in stepUserTable on usergroup.USER_KEY equals g.USER_KEY
                                       select usergroup.USER_KEY).Contains(user.USER_KEY) && user.ACTIVE.Equals("Y")
                                          select new
                                          {
                                              user.USER_KEY,
                                              user.USER_NAME
                                          });
            ViewBag.USER = new SelectList(UserDifference, "USER_KEY", "USER_NAME");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///
            if (string.IsNullOrEmpty(Request["key"].ToString()))
                ViewData["key"] = RouteData.Values["key"];
            else
                ViewData["key"] = Request["key"];
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(SysStepUserViewModel obj)
        {
            return obj.STEP_KEY;
        }

        public override Expression<Func<SBRM_STEP_USER, bool>> MasterFieldExpression(string value)
        {
            return x => x.STEP_KEY == value;
        }
    }
    
}