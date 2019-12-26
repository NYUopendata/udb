using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.School
{
    public class SirdIRWebsiteListController : ReportBaseController<SirdIRWebsiteListViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIRWebsiteListController(
            ISirdIRWebsiteListService sirdIRWebsiteListService
            , IReadOnlyAppService<SirdIRWebsiteListViewModel> readOnlyReportService
            , IStatCardAppService<SirdIRWebsiteListViewModel> statCardAppService
            , IReadOnlyReportModel<SirdIRWebsiteListViewModel> formModel
            , SirdIRWebsiteListDefinitionCollection sirdIRWebsiteListDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdIRWebsiteList";
            FormModel.DisplayForm = "_PartialSirdIRWebsiteListList";
            FormModel.FilterForm = "_PartialSirdIRWebsiteListFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = sirdIRWebsiteListDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///

            //   var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdIRWebsiteListViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}