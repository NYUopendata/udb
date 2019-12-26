using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.School
{
    public class SirdGraduateEarnController : ReportBaseController<SirdGraduateEarnViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdGraduateEarnController(
            ISirdGraduateEarnService sirdGraduateEarnService
            , IReadOnlyAppService<SirdGraduateEarnViewModel> readOnlyReportService
            , IStatCardAppService<SirdGraduateEarnViewModel> statCardAppService
            , IReadOnlyReportModel<SirdGraduateEarnViewModel> formModel
            , SirdGraduateEarnDefinitionCollection sirdGraduateEarnDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdGraduateEarn";
            FormModel.DisplayForm = $"_Partial{FormModel.ControllerName }List";
            FormModel.FilterForm = $"_Partial{FormModel.ControllerName}Filter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = sirdGraduateEarnDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdGraduateEarnCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
             .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdGraduateEarnViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}