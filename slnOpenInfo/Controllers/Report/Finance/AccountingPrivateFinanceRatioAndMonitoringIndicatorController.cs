using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceRatioAndMonitoringIndicatorController : ReportBaseController<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateFinanceRatioAndMonitoringIndicatorController(
            IAccountingPrivateFinanceRatioAndMonitoringIndicatorService accountingPrivateFinanceRatioAndMonitoringIndicatorService
            , IReadOnlyAppService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel> readOnlyReportService
            , IReadOnlyReportModel<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel> formModel
            , AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection accountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "AccountingPrivateFinanceRatioAndMonitoringIndicator";
            FormModel.DisplayForm = "_PartialAccountingPrivateFinanceRatioAndMonitoringIndicatorList";
            FormModel.FilterForm = "_PartialAccountingPrivateFinanceRatioAndMonitoringIndicatorFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection;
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
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}