using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateTuitionsFeesIncomeController : ReportBaseController<AccountingPrivateTuitionsFeesIncomeViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateTuitionsFeesIncomeController(
            IAccountingPrivateTuitionsFeesIncomeService accountingTuitionsFeesIncomeService
            , IReadOnlyAppService<AccountingPrivateTuitionsFeesIncomeViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPrivateTuitionsFeesIncomeViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPrivateTuitionsFeesIncomeViewModel> formModel
            , AccountingPrivateTuitionsFeesIncomeDefinitionCollection accountingPrivateTuitionsFeesIncomeDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "AccountingPrivateTuitionsFeesIncome";
            FormModel.DisplayForm = "_PartialAccountingPrivateTuitionsFeesIncomeList";
            FormModel.FilterForm = "_PartialAccountingPrivateTuitionsFeesIncomeFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPrivateTuitionsFeesIncomeDefinitionCollection;
        }

        public override string CardForm => "_PartialAccountingTuitionsFeesIncomeCard";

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

            FormModel.Entity = new AccountingPrivateTuitionsFeesIncomeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}