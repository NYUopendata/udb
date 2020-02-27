using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Web.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.School
{
    public class StatLibaryBookInforMationFundingController : ReportBaseController<StatLibaryBookInforMationFundingViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatLibaryBookInforMationFundingController(
            IStatLibaryBookInforMationFundingService statLibaryBookInforMationFundingService
            , IReadOnlyAppService<StatLibaryBookInforMationFundingViewModel> readOnlyReportService
            , IReadOnlyReportModel<StatLibaryBookInforMationFundingViewModel> formModel
            , StatLibaryBookInforMationFundingDefinitionCollection statLibaryBookInforMationFundingDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "StatLibaryBookInforMationFunding";
            FormModel.DisplayForm = "_PartialStatLibaryBookInforMationFundingList";
            FormModel.FilterForm = "_PartialStatLibaryBookInforMationFundingFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = statLibaryBookInforMationFundingDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(new List<int>() { 108 }, "YEAR");

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new StatLibaryBookInforMationFundingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}