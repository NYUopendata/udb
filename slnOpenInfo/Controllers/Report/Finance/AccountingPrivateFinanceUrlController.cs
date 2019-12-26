using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceUrlController : ReportBaseController<AccountingPrivateFinanceUrlViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        private IAccountingPrivateFinanceUrlService _accountingFinanceUrlService;

        public AccountingPrivateFinanceUrlController(
            IAccountingPrivateFinanceUrlService accountingFinanceUrlService
            , IReadOnlyAppService<AccountingPrivateFinanceUrlViewModel> readOnlyReportService
            , IStatCardAppService<AccountingPrivateFinanceUrlViewModel> statCardAppService
            , IReadOnlyReportModel<AccountingPrivateFinanceUrlViewModel> formModel
            , AccountingPrivateFinanceUrlDefinitionCollection accountingPrivateFinanceUrlDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            _accountingFinanceUrlService = accountingFinanceUrlService;
            FormModel.ControllerName = "AccountingPrivateFinanceUrl";
            FormModel.DisplayForm = "_PartialAccountingPrivateFinanceUrlList";
            FormModel.FilterForm = "_PartialAccountingPrivateFinanceUrlFilter";
            FormModel.RptType = "財務類";
            FormModel.DefinitionCollection = accountingPrivateFinanceUrlDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        public override IEnumerable<AccountingPrivateFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            ViewBag.UpdateTime = _accountingFinanceUrlService.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();
            ViewBag.UpdateTime = _accountingFinanceUrlService.GetFinUrlUpdateTime();

            FormModel.Entity = new AccountingPrivateFinanceUrlViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}