using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceUrlController : ReportBaseController<AccountingPrivateFinanceUrlViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        private IAccountingPrivateFinanceUrlService _accountingFinanceUrlService;

        public AccountingPrivateFinanceUrlController(
            IAccountingPrivateFinanceUrlService accountingFinanceUrlService
                        , IReadOnlyAppService<AccountingPrivateFinanceUrlViewModel> readOnlyReportService
                        , IStatCardAppService<AccountingPrivateFinanceUrlViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
            _accountingFinanceUrlService = accountingFinanceUrlService;
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "AccountingPrivateFinanceUrl";

        public override string DisplayForm => "_PartialAccountingPrivateFinanceUrlList";

        public override string FilterForm => "_PartialAccountingPrivateFinanceUrlFilter";

        public override string RptType => "財務類";
        public override string CardForm => string.Empty;

        public override IEnumerable<AccountingPrivateFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            ViewBag.UpdateTime = _accountingFinanceUrlService.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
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