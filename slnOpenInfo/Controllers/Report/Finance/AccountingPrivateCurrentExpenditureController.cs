using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateCurrentExpenditureController : ReportBaseController<AccountingPrivateCurrentExpenditureViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateCurrentExpenditureController(
            IAccountingPrivateCurrentExpenditureService accountingPrivateCurrentExpenditureService
          , IReadOnlyAppService<AccountingPrivateCurrentExpenditureViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPrivateCurrentExpenditureViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPrivateCurrentExpenditureViewModel> formModel
            , AccountingPrivateCurrentExpenditureDefinitionCollection accountingPrivateCurrentExpenditureDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "AccountingPrivateCurrentExpenditure";
            FormModel.DisplayForm = "_PartialAccountingPrivateCurrentExpenditureList";
            FormModel.FilterForm = "_PartialAccountingPrivateCurrentExpenditureFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPrivateCurrentExpenditureDefinitionCollection;
        }

        public override string CardForm => "_PartialAccountingPrivateCurrentExpenditureCard";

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

            FormModel.Entity = new AccountingPrivateCurrentExpenditureViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}