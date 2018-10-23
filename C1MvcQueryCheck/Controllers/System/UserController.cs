using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System;
using IP_Web.Service.BaseModel;
using IP_Web.DataAccess.IP;
using IP_Web.Extension;
using IP_Web.Service.Base.BaseModel;
using C1MvcQueryCheck.Models;
using C1MvcQueryCheck.Models.DataRequest;

namespace C1MvcQueryCheck.Controllers.System
{
    [Authorize]
    public class UserController : EditBaseController<SysUserViewModel, SYS_B_USER, ISysUser>
    {
        public UserController()
            : this(new SysUserService())
        {

        }
        public UserController(SysUserService service)
            : base(service)
        {

        }

        public override string AddNewForm
        {
            get { return "UserAddNew"; }
        }

        public override string ControllerName
        {
            get { return "User"; }
        }

        public override string DeleteForm
        {
            get { return "_UserDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_UserList"; }
        }

        public override string EditForm
        {
            get { return "_UserEdit"; }
        }

        public override string FormName
        {
            get { return "使用者資料設定"; }
        }


        public override Result AfterConfirm(ref SysUserViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
                    RandomPassword password = new RandomPassword();
                    obj.PASSWORD = password.GetRandomPassword(8);
                    break;
                case FormMode.Modify:
                    break;
            }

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
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}