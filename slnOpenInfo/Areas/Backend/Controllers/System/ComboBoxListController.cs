using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Linq.Expressions;
using IP_Web.Domain.System.Interface;
using IP_Web.Domain.Service.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class ComboBoxListController : DetailBaseController<SysComboBoxListViewModel, SSYS_COMBOBOX_LIST, ISysComboBoxList>
    {
        private readonly ISysComboBoxListService _sysComboBoxListService;

        public ComboBoxListController(ISysComboBoxListService service) : base(service)
        {
            _sysComboBoxListService = service;
            FormModel.FormName = "下拉式清單項目設定";
            FormModel.ControllerName = "ComboBoxList";
            FormModel.DisplayForm = "_ComboBoxList";
            FormModel.FilterForm = "";
            FormModel.RptType = "Verification";
        }

        public override string AddNewForm => "_ComboBoxAddNew";
        public override string DeleteForm => "_ComboBoxListDelete";

        public override string EditForm => "_ComboBoxListEdit";

        public override bool IsDetialEditForm => true;

        public override string MasterControllerName => "ComboBoxType";

        public override string ReturnUrl => Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 }); 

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
            if (!string.IsNullOrEmpty(FormModel.MasterPrimaryKey))
                ViewData["PrimaryKey"] = FormModel.MasterPrimaryKey;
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