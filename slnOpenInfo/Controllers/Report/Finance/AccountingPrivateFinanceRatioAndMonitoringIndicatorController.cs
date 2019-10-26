using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;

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
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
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