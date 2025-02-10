using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateBalanceOfPaymentsService : ReadOnlyReportService<AccountingPrivateBalanceOfPaymentsViewModel, OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW>, IAccountingPrivateBalanceOfPaymentsService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<AccountingPrivateBalanceOfPaymentsViewModel> _currentStateSpecification;
        public AccountingPrivateBalanceOfPaymentsService(
            IAccountingPrivateBalanceOfPayments accountingPrivateBalanceOfPayments
            , IReportDisplayFormService reportDisplayFormService
        , AccountingPrivateBalanceOfPaymentsDefinitionCollection accountingPrivateBalanceOfPaymentsDefinitionCollection
            ) : base(accountingPrivateBalanceOfPayments, accountingPrivateBalanceOfPaymentsDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<AccountingPrivateBalanceOfPaymentsViewModel>();
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_HEADER).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_HEADER).ToList();

            reportDisplayFormList.Insert(0, FormName);
            return reportDisplayFormList.ToArray();
        }
        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_COLUMN).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_COLUMN).ToList();

            return reportDisplayFormList.ToArray();
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override string MoneyUnit => "(單位：千元)";

        public override IEnumerable<AccountingPrivateBalanceOfPaymentsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateBalanceOfPaymentsParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateBalanceOfPaymentsParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.ComputationYear != null && parameters.ComputationYear.Length > 0)
                    AddCondition(x => parameters.ComputationYear.Contains(x.YEAR_TYPE));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateBalanceOfPaymentsViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{
                        Year = m.Key.YEAR
                    , ObjectId = m.Key.UNIVERSITY_KEY
                    , ItemType = "Surplus"
                    ,Total=m.Sum(x => double.Parse(x.SURPLUS_OR_DEFICIT.ToString()))
                    },
                    new OpenDataSampleData{
                        Year = m.Key.YEAR
                    , ObjectId = m.Key.UNIVERSITY_KEY
                    , ItemType = "AccumulatedSurplus"
                    ,Total=m.Sum(x => double.Parse(x.ACCUMULATION_SURPLUS_OR_DEFICIT.ToString()=="..."?(0).ToString():x.ACCUMULATION_SURPLUS_OR_DEFICIT.ToString() ))
                    },
                }).ToList();
            AccountingPrivateBalanceOfPaymentsCardModel card = new AccountingPrivateBalanceOfPaymentsCardModel(sumList, objectId);
            card.ReportName = "收支餘絀情形";
            card.UnitOfMeasurement = "千元";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Surplus")), objectId, "本期餘絀", "千元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AccumulatedSurplus")), objectId, "累積餘絀", "千元");
            return card;
        }
    }
}