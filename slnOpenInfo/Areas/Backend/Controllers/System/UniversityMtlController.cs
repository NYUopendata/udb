using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.UI.Pagination;
using System.Collections.Generic;
using OpenData.Models.ComBoBoxList;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.System.PageParameter;
using System.Linq;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UniversityMtlController : EditFormBaseController<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, IUniversityMtl>
    {
        // GET: UniversityMtl
        public UniversityMtlController(IUniversityMtlService universityMtlService, ISysSequenceService sysSeqService)
            : base(universityMtlService, sysSeqService)
        {
            FormModel.FormName = "學校基本資料設定";
            FormModel.ControllerName = "UniversityMtl";
            FormModel.DisplayForm = "_UniversityMtlList";
            FormModel.FilterForm = "_PartialUniversityMtlFilter";
            FormModel.RptType = "";
            FormModel.AddNewForm = "UniversityMtlAddNew";
            FormModel.EditForm = "_UniversityMtlDelete";
            FormModel.DeleteForm = "_UniversityMtlEdit";
        }

        public override string BaseLayoutPage => "";

        public override Result AfterConfirm(UniversityMtlViewModel obj, FormMode mode)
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
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override IEnumerable<UniversityMtlViewModel> FilterExecuting(string Parameter)
        {
            UniversityMtlParameterRequest parameter = ParameterTranslate.Deserialize<UniversityMtlParameterRequest>(Parameter);
            IEnumerable<UniversityMtlViewModel> universityTable = Service.GetAll();
            if (parameter.UniversityType != null && parameter.UniversityType.Length > 0)
                universityTable = universityTable.Where(x => parameter.UniversityType.Contains(x.UNIVERSITY_TYPE));
            if (!string.IsNullOrEmpty(parameter.BuildType))
                universityTable = universityTable.Where(x => x.BUILD_TYPE == parameter.BuildType);
            if (!string.IsNullOrEmpty(parameter.UniversityState))
                universityTable = universityTable.Where(x => x.UNIVERSITY_STATE == parameter.UniversityState);
            if (!string.IsNullOrEmpty(parameter.StatUniversityId))
                universityTable = universityTable.Where(x => x.STAT_UNIVERSITY_ID == parameter.StatUniversityId);
                return universityTable;
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check

            ViewBag.UniversityTypeList = SystemComboBoxList.GetUniversityTypeList();

            var buildTypeList = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="公立", Value="Public" },
                new SelectListItem {    Text ="私立", Value="Private" },
            }, "Value", "Text");
            ViewBag.BuildTypeList = buildTypeList;

            var UniversityStateList = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="現存", Value="Current" },
                new SelectListItem {    Text ="改制", Value="Reorganized" },
                new SelectListItem {    Text ="重新編碼", Value="Recode" },
                new SelectListItem {    Text ="整併", Value="Mergered" },
                new SelectListItem {    Text ="停辦", Value="Close" },
            }, "Value", "Text");
            ViewBag.UniversityStateList = UniversityStateList;

            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}