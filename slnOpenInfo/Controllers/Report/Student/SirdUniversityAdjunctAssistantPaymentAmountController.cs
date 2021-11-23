using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityAdjunctAssistantPaymentAmountController : ReportBaseController<SirdUniversityAdjunctAssistantPaymentAmountViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityAdjunctAssistantPaymentAmountController(
            ISirdUniversityAdjunctAssistantService statUniversityRegistrationRateService
            , IReadOnlyAppService<SirdUniversityAdjunctAssistantPaymentAmountViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityAdjunctAssistantPaymentAmountViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityAdjunctAssistantPaymentAmountViewModel> formModel
            , SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityAdjunctAssistantPaymentAmount";
            FormModel.DisplayForm = "_PartialSirdUniversityAdjunctAssistantPaymentAmountList";
            FormModel.FilterForm = "_PartialSirdUniversityAdjunctAssistantPaymentAmountFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = DefinitionCollection;
        }

        public override string CardForm => string.Empty;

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
            ViewBag.monthList = SystemComboBoxList.GetMonthList();

            FormModel.Entity = new SirdUniversityAdjunctAssistantPaymentAmountViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}