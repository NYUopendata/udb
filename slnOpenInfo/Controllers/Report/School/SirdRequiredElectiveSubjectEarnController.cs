using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.School
{
    public class SirdRequiredElectiveSubjectEarnController : ReportBaseController<SirdRequiredElectiveSubjectEarnViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRequiredElectiveSubjectEarnController(
            ISirdRequiredElectiveSubjectEarnService sirdRequiredElectiveSubjectEarnService
            , IReadOnlyAppService<SirdRequiredElectiveSubjectEarnViewModel> readOnlyReportService
            , IStatCardAppService<SirdRequiredElectiveSubjectEarnViewModel> statCardAppService
            , IReadOnlyReportModel<SirdRequiredElectiveSubjectEarnViewModel> formModel
            , SirdRequiredElectiveSubjectEarnDefinitionCollection sirdRequiredElectiveSubjectEarnDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdRequiredElectiveSubjectEarn";
            FormModel.DisplayForm = "_PartialSirdRequiredElectiveSubjectEarnList";
            FormModel.FilterForm = "_PartialSirdRequiredElectiveSubjectEarnFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = sirdRequiredElectiveSubjectEarnDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdRequiredElectiveSubjectEarnCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdRequiredElectiveSubjectEarnViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}