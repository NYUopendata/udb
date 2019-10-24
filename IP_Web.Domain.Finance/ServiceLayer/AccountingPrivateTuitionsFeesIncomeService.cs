using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateTuitionsFeesIncomeService : ReadOnlyReportService<AccountingPrivateTuitionsFeesIncomeViewModel, OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW>, IAccountingPrivateTuitionsFeesIncomeService
    {
        public AccountingPrivateTuitionsFeesIncomeService(
            IAccountingTuitionsFeesIncome accountingTuitionsFeesIncome
            , AccountingPrivateTuitionsFeesIncomeDefinitionCollection accountingPrivateTuitionsFeesIncomeDefinitionCollection
            ) : base(accountingTuitionsFeesIncome, accountingPrivateTuitionsFeesIncomeDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "學雜費收入(單位：千元)", "業務總收入(總收入)(單位：千元)", "學雜費收入占總收入之比率(%)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "TUITION_INCOME", "TOTAL_INCOME", "INCOME_PERCENT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateTuitionsFeesIncomeViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingTuitionsFeesIncomeParameterRequest parameters = ParameterTranslate.Deserialize<AccountingTuitionsFeesIncomeParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateTuitionsFeesIncomeViewModel> source, string objectId)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.INCOME_PERCENT.ToString()))
                }).ToList().OrderBy(p => p.Total);
            AccountingTuitionsFeesIncomeCardModel card = new AccountingTuitionsFeesIncomeCardModel(sumList, objectId);
            card.ReportName = "學雜費收入占總收入之比率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList, objectId, "比率", "%");
            return card;
        }
    }
}