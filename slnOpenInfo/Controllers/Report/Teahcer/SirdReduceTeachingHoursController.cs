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

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdReduceTeachingHoursController : ReportBaseController<SirdReduceTeachingHoursViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdReduceTeachingHoursController(
            ISirdReduceTeachingHoursService sirdReduceTeachingHoursService
            , IReadOnlyAppService<SirdReduceTeachingHoursViewModel> readOnlyReportService
            , IStatCardAppService<SirdReduceTeachingHoursViewModel> sirdReduceTeachingHours
            , IReadOnlyReportModel<SirdReduceTeachingHoursViewModel> formModel
            , SirdReduceTeachingHoursDefinitionCollection sirdReduceTeachingHoursDefinitionCollection
            ) : base(readOnlyReportService, sirdReduceTeachingHours, formModel)
        {
            FormModel.ControllerName = "SirdReduceTeachingHours";
            FormModel.DisplayForm = "_PartialSirdReduceTeachingHoursList";
            FormModel.FilterForm = "_PartialSirdReduceTeachingHoursFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdReduceTeachingHoursDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();

            FormModel.Entity = new SirdReduceTeachingHoursViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}