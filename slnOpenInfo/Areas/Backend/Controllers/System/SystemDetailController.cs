using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.DataAccess.IP;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Collections.Generic;
using Infrastructure.UI.Pagination;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.System.PageParameter;
using System.Linq;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SystemDetailController : EditFormBaseController<SysSystemDetailViewModel, SYS_SYSTEM_DET, ISysSystemDetail>
    {
        private readonly ISysComboBoxListService _sysComboBoxListService;

        // GET: SystemDetail
        public SystemDetailController(
            ISysSystemDetailService sysSystemDetailService
            , ISysSequenceService sysSeqService
            , ISysComboBoxListService sysComboBoxListService)
            : base(sysSystemDetailService, sysSeqService)
        {
            _sysComboBoxListService = sysComboBoxListService;
            FormModel.FormName = "整合學制設定";
            FormModel.ControllerName = "SystemDetail";
            FormModel.DisplayForm = "_SystemDetailList";
            FormModel.FilterForm = "_PartialEduSystemFilter";
            FormModel.RptType = "";
            FormModel.AddNewForm = "SystemDetailAddNew";
            FormModel.EditForm = "_SystemDetailEdit";
            FormModel.DeleteForm = "_SystemDetailDelete";
        }

        public override string BaseLayoutPage => "";

        public override Result AfterConfirm(SysSystemDetailViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:

                    break;

                case FormMode.Modify:
                    break;

                case FormMode.Delete:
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

        public override IEnumerable<SysSystemDetailViewModel> FilterExecuting(string Parameter)
        {
            SystemDetailParameterRequest parameter = ParameterTranslate.Deserialize<SystemDetailParameterRequest>(Parameter);
            IEnumerable<SysSystemDetailViewModel> systemDetailTable = Service.GetAll();
            if (!string.IsNullOrEmpty(parameter.UniversityType))
                systemDetailTable = systemDetailTable.Where(x => x.UNIVERSITY_TYPE == parameter.UniversityType);
            if (parameter.LevelList != null && parameter.LevelList.Length > 0)
                systemDetailTable = systemDetailTable.Where(x => parameter.LevelList.Contains(x.DATA_ID));
            return systemDetailTable;
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check

            var universityTypeList = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="一般大學", Value="Reg" },
                new SelectListItem {    Text ="技職校院", Value="Tech" },
            }, "Value", "Text");
            ViewBag.UniversityTypeList = universityTypeList;

           
            ViewBag.LevelList = new SelectList(_sysComboBoxListService.GetDataTypeList("Level"), "DATA_ID", "DATA_NAME");

            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}