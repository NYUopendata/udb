using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityAdjunctTeacherNotRenewingReasonsController : ReportBaseController<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>
    {
        public SirdUniversityAdjunctTeacherNotRenewingReasonsController(
            IStatRegularTeacherService statRegularTeacherService
            , IReadOnlyAppService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel> formModel
            , SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityAdjunctTeacherNotRenewingReasons";
            FormModel.DisplayForm = "_PartialSirdUniversityAdjunctTeacherNotRenewingReasonsList";
            FormModel.FilterForm = "_PartialSirdUniversityAdjunctTeacherNotRenewingReasonsFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = DefinitionCollection;
        }

        public override string CardForm => string.Empty;

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
         
            var heipEduSystemList = DropDownList.GetHeipEduSystemAllList()
                         .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.TeachtypeList = SystemComboBoxList.GetTeachTypeList();
            FormModel.Entity = new SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}