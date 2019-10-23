using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using IP_Web.Service.System;
using IP_Web.DataAccess.IP;
using IP_Web.ReportBase;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using OpenData.Controllers.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class ComboBoxTypeController : MasterBaseController<SysComboBoxTypeViewModel, SSYS_COMBOBOX_LIST_TYPE, ISysComboBoxType>
    {
        // GET: ComboBoxType
        public ComboBoxTypeController(ISysComboBoxTypeService sysComboBoxTypeService) : base(sysComboBoxTypeService)
        {
            FormName = "下拉式清單設定";
            ControllerName = "ComboBoxType";
            DisplayForm = "_ComboBoxTypeList";
            FilterForm = string.Empty;
            RptType = string.Empty;
        }

        public override string AddNewForm => "ComboBoxTypeAddNew";

        public override string DeleteForm => "ComboBoxTypeDelete";

        public override string EditForm => "ComboBoxTypeEdit";

        public override bool IsDetialEditForm => true;

        public override Result AfterConfirm(SysComboBoxTypeViewModel obj, FormMode mode)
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
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}