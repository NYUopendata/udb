using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using IP_Web.DataAccess.IP;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Collections.Generic;
using Infrastructure.UI.Pagination;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.System.PageParameter;
using System.Linq;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class ComboBoxTypeController : MasterFormBaseController<SysComboBoxTypeViewModel, SSYS_COMBOBOX_LIST_TYPE, ISysComboBoxType>
    {
        // GET: ComboBoxType
        public ComboBoxTypeController(ISysComboBoxTypeService sysComboBoxTypeService, ISysSequenceService sysSeqService) : base(sysComboBoxTypeService, sysSeqService)
        {
            FormModel.FormName = "下拉式清單設定";
            FormModel.ControllerName = "ComboBoxType";
            FormModel.DisplayForm = "_ComboBoxTypeList";
            FormModel.FilterForm = "_PartialComboBoxTypeFilter";
            FormModel.RptType = string.Empty;
            FormModel.AddNewForm = "ComboBoxTypeAddNew";
            FormModel.EditForm = "ComboBoxTypeEdit";
            FormModel.DeleteForm = "ComboBoxTypeDelete";
        }

        public override bool IsDetialEditForm => true;

        public override string BaseLayoutPage => string.Empty;

        public override bool UsePartialEditPage => false;

        public override bool UsePartialDeletePage => false;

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

        public override IEnumerable<SysComboBoxTypeViewModel> FilterExecuting(string Parameter)
        {
            ComboBoxTypeParameterRequest parameters = ParameterTranslate.Deserialize<ComboBoxTypeParameterRequest>(Parameter);
            IEnumerable<SysComboBoxTypeViewModel> dataList = Service.GetAll();

            if (!string.IsNullOrEmpty(parameters.ComboBoxTypeId))
                dataList = dataList.Where(x => x.DATA_TYPE== parameters.ComboBoxTypeId);
            return dataList;
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            
            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}