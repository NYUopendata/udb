
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using IP_Web.Service.System;
using IP_Web.DataAccess.IP;
using IP_Web.ReportBase;
using IP_Web.Service.Base.BaseModel;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class ComboBoxTypeController : MasterBaseController<SysComboBoxTypeViewModel, SSYS_COMBOBOX_LIST_TYPE, ISysComboBoxType>
    {
        // GET: ComboBoxType
        public ComboBoxTypeController()
            : this(new SysComboBoxTypeService())
        {

        }
        public ComboBoxTypeController(SysComboBoxTypeService service)
            : base(service)
        {

        }

        public override string AddNewForm
        {
            get
            {
                return "ComboBoxTypeAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "ComboBoxType";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "ComboBoxTypeDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_ComboBoxTypeList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "ComboBoxTypeEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "下拉式清單設定";
            }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override Result AfterConfirm( SysComboBoxTypeViewModel obj, FormMode mode)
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