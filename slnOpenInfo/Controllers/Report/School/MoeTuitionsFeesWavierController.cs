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
    public class MoeTuitionsFeesWavierController : ReportBaseController<MoeTuitionsFeesWavierViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoeTuitionsFeesWavierController(
            IMoeTuitionsFeesWavierService moeTuitionsFeesWavierService
            , IReadOnlyAppService<MoeTuitionsFeesWavierViewModel> readOnlyReportService
            , IStatCardAppService<MoeTuitionsFeesWavierViewModel> statCardAppService
            , IReadOnlyReportModel<MoeTuitionsFeesWavierViewModel> formModel
            , MoeTuitionsFeesWavierDefinitionCollection moeTuitionsFeesWavierDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "MoeTuitionsFeesWavier";
            FormModel.DisplayForm = "_PartialMoeTuitionsFeesWavierList";
            FormModel.FilterForm = "_PartialMoeTuitionsFeesWavierFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = moeTuitionsFeesWavierDefinitionCollection;
        }

        public override string CardForm => "_PartialMoeTuitionsFeesWavierCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new MoeTuitionsFeesWavierViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}