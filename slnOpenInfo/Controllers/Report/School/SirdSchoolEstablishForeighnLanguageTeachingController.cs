using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Web.Mvc;
using System.Linq;

namespace OpenData.Controllers.Report.School
{
    public class SirdSchoolEstablishForeighnLanguageTeachingController : ReportBaseController<SirdSchoolEstablishForeighnLanguageTeachingViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdSchoolEstablishForeighnLanguageTeachingController(
            ISirdDirectorAndSupervisorListService sirdDirectorAndSupervisorListService
            , IReadOnlyAppService<SirdSchoolEstablishForeighnLanguageTeachingViewModel> readOnlyReportService
            , IStatCardAppService<SirdSchoolEstablishForeighnLanguageTeachingViewModel> statCardAppService
            , IReadOnlyReportModel<SirdSchoolEstablishForeighnLanguageTeachingViewModel> formModel
            , SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdSchoolEstablishForeighnLanguageTeaching";
            FormModel.DisplayForm = "_PartialSirdSchoolEstablishForeighnLanguageTeachingList";
            FormModel.FilterForm = "_PartialSirdSchoolEstablishForeighnLanguageTeachingFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = DefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //   var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            var heipEduSystemList = DropDownList.GetHeipEduSystemUnderBachelorOfDayList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();
            ViewBag.TypeList = DropDownList.GetTypeList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdSchoolEstablishForeighnLanguageTeachingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}