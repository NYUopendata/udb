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
using System.Linq.Expressions;
using IP_Web.Extension.Pagination;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Collections;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{ 
    [Authorize]
    public class UserGroupMatchController : DetailBaseController<SysUserGroupMatchViewModel, SYS_B_USER_GROUP_MATCH, SysUserGroupMatch>
    {
        public UserGroupMatchController()
            : this(new SysUserGroupMatchService(),new SysUserGroupMatch())
        {

        }
        public UserGroupMatchController(SysUserGroupMatchService service, SysUserGroupMatch entity)
            : base(service, entity)
        {

        }

        public override string AddNewForm
        {
            get
            {
                return "_UserGroupMatchAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "UserGroupMatch";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_UserGroupMatchDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_UserGroupMatchList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_UserGroupMatchEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "使用者對應使用者群組";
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
                return "UserGroup";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => throw new NotImplementedException();

        public override Result AfterConfirm( SysUserGroupMatchViewModel obj, FormMode mode)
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
            FormModel.Entity = new SysUserGroupMatchViewModel();
            FormModel.Entity.USER_GROUP_KEY = Parameter.PrimaryKey;
            var userTable =ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            var userGroupTable = ContextManager.GetObjectSet(new SYS_B_USER_GROUP_MATCH(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            IEnumerable UserDifference =(from user in userTable
                                 where !(
                              from usergroup in userTable
                              join g in userGroupTable on usergroup.USER_KEY equals g.USER_KEY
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
            if(string.IsNullOrEmpty(Request["PrimaryKey"].ToString()))
                ViewData["PrimaryKey"] = RouteData.Values["PrimaryKey"];
            else
                ViewData["PrimaryKey"] = Request["PrimaryKey"];
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(SysUserGroupMatchViewModel obj)
        {
            return obj.USER_GROUP_KEY;
        }

        public override Expression<Func<SYS_B_USER_GROUP_MATCH, bool>> MasterFieldExpression(string value)
        {
            return x => x.USER_GROUP_KEY == value;
        }
    }
}