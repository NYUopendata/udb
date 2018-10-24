using OpenData.Controllers.ReportBase;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.System;
using IP_Web.Extension.Pagination;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System;
using System.Linq.Expressions;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{ 
    [Authorize]
    public class ComboBoxListController : DetailBaseController<SysComboBoxListViewModel, SSYS_COMBOBOX_LIST, SysComboBoxList>
    {
        public override string AddNewForm
        {
            get
            {
                return "_ComboBoxAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "ComboBoxList";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_ComboBoxListDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_ComboBoxList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_ComboBoxListEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "下拉式清單項目設定";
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
                return "ComboBoxType";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl => throw new NotImplementedException();

        public ComboBoxListController()
            : this(new SysComboBoxListService(),new SysComboBoxList())
        {

        }
        public ComboBoxListController(SysComboBoxListService service, SysComboBoxList entity)
            : base(service, entity)
        {

        }

        public override Result AfterConfirm( SysComboBoxListViewModel obj, FormMode mode)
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