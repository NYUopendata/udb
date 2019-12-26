using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using System.Linq;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.School
{
    public class SirdSchoolFeesChargesStandardsController : ReportBaseController<SirdSchoolFeesChargesStandardsViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdSchoolFeesChargesStandardsController(
            ISirdSchoolFeesChargesStandardsService sirdSchoolFeesChargesStandardsService
            , IReadOnlyAppService<SirdSchoolFeesChargesStandardsViewModel> readOnlyReportService
            , IStatCardAppService<SirdSchoolFeesChargesStandardsViewModel> statCardAppService
            , IReadOnlyReportModel<SirdSchoolFeesChargesStandardsViewModel> formModel
            , SirdSchoolFeesChargesStandardsDefinitionCollection sirdSchoolFeesChargesStandardsDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdSchoolFeesChargesStandards";
            FormModel.DisplayForm = "_PartialSirdSchoolFeesChargesStandardsList";
            FormModel.FilterForm = "_PartialSirdSchoolFeesChargesStandardsFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = sirdSchoolFeesChargesStandardsDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
           
            var heipEduSystemList = DropDownList.GetHeipEduSystemUnderBachelorOfDayList();
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdSchoolFeesChargesStandardsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}