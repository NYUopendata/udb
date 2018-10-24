using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System;
using IP_Web.DataAccess.IP;
using IP_Web.Extension;
using IP_Web.Service.Base.BaseModel;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SysFunctionController : EditBaseController<SysFunctionViewModel, SYS_B_FUNCTION, ISysFunction>
    {
        public SysFunctionController()
            : this(new SysFunctionService())
        {

        }
        public SysFunctionController(SysFunctionService service)
            : base(service)
        {

        }

        public override string AddNewForm
        {
            get { return "FunctionAddNew"; }
        }

        public override string ControllerName
        {
            get { return "SysFunction"; }
        }

        public override string DeleteForm
        {
            get { return "_FunctionDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_FunctionList"; }
        }

        public override string EditForm
        {
            get { return "_FunctionEdit"; }
        }

        public override string FormName
        {
            get { return "功能設定"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override Result AfterConfirm(SysFunctionViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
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
            SysComboBoxListService comboBoxList = new SysComboBoxListService();

            //var UserDifference = from user in User.GetAll()
            //                     where !(
            //                     from groupuser in User.GetAll()
            //                     join g in base.Service.GetAll() on groupuser.USER_KEY equals g.USER_KEY
            //                     select groupuser.USER_KEY
            //                     ).Contains(user.USER_KEY)
            //                     select user;
            
            ViewBag.ROOT_TYPE = new SelectList(comboBoxList.Query(x => x.DATA_TYPE == "ROOT_TYPE"), "DATA_ID", "DATA_NAME");
            ViewBag.FUNCTION_TYPE = new SelectList(comboBoxList.Query(x => x.DATA_TYPE == "FUNCTION_TYPE"), "DATA_ID", "DATA_NAME");
            ViewBag.FUNCTION = new SelectList(Service.Query(x => x.ROOT_TYPE == "Root").ToList(), "FUNCTION_KEY", "FUNCTION_NAME");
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