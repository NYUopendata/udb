using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.System;
using IP_Web.Domain.System;
using System.Linq.Expressions;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.System.Interface;
using IP_Web.Domain.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class ComboBoxListController : DetailBaseController<SysComboBoxListViewModel, SSYS_COMBOBOX_LIST, ISysComboBoxList>
    {
        public override string AddNewForm => "_ComboBoxAddNew";

        public override string ControllerName => "ComboBoxList";
        public override string DeleteForm => "_ComboBoxListDelete";
        public override string DisplayForm => "_ComboBoxList";

        public override string EditForm => "_ComboBoxListEdit";

        public override string FormName => "下拉式清單項目設定";

        public override bool IsDetialEditForm => true;

        public override string MasterControllerName => "ComboBoxType";

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => throw new NotImplementedException();

        public ComboBoxListController(ISysComboBoxListService sysComboBoxListService)
            : base(sysComboBoxListService)
        {
        }

        public override Result AfterConfirm(SysComboBoxListViewModel obj, FormMode mode)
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
            FormModel.Entity = new SysComboBoxListViewModel();
            FormModel.Entity.DATA_TYPE = Parameter.PrimaryKey;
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
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            //FormModel.ControllerName = "ComboBoxList";
            //FormModel.DisplayForm = "_ComboBoxList";
            //FormModel.AddNewForm = "_ComboBoxAddNew"; ;
            //FormModel.EditForm = "_ComboBoxListEdit";
            //FormModel.DeleteForm = "_ComboBoxListDelete";
            //FormModel.FormName = "下拉式清單項目設定";
            //FormModel.IsDetialEditForm = true;
            //FormModel.MasterControllerName = "ComboBoxType";
            return InitialResult;
        }

        public override string GetMasterKey(SysComboBoxListViewModel obj)
        {
            return obj.DATA_TYPE;
        }

        public override Expression<Func<SSYS_COMBOBOX_LIST, bool>> MasterFieldExpression(string value)
        {
            return x => x.DATA_TYPE == value;
        }
    }
}