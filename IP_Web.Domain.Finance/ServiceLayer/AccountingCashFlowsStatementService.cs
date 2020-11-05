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
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingCashFlowsStatementService : ReadOnlyReportService<AccountingCashFlowsStatementViewModel, OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW>, IAccountingCashFlowsStatementService
    {
        public AccountingCashFlowsStatementService(
            IAccountingCashFlowsStatement accountingCashFlowsStatement
            , AccountingCashFlowsStatementDefinitionCollection accountingCashFlowsStatementDefinitionCollection
            ) : base(accountingCashFlowsStatement, accountingCashFlowsStatementDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]{FormName,"年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國立學校可用資金(單位：千元)", "國立學校業務活動之淨現金流入(出)(單位：千元)", "國立學校投資活動之淨現金流入(出)(單位：千元)"
                , "國立學校融資活動之淨現金流入(出)(單位：千元)", "國立學校匯率變動影響數(107新增)(單位：千元)", "國立學校小計(單位：千元)"  };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "AVAILABLE_FUNDS", "BUSINESS", "INVESTMENT", "FINANCING", "REMITTANCE_SPREAD", "TOTAL" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingCashFlowsStatementViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Public"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingCashFlowsStatementParameterRequest parameters = ParameterTranslate.Deserialize<AccountingCashFlowsStatementParameterRequest>(Parameter);

                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingCashFlowsStatementViewModel> source, string objectId)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Public"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.AVAILABLE_FUNDS.ToString()))
                }).ToList().OrderBy(p => p.Total);
            AccountingCashFlowsStatementCardModel card = new AccountingCashFlowsStatementCardModel(sumList, objectId);
            card.ReportName = "國立學校可用資金";
            card.UnitOfMeasurement = "千元";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList, objectId, "金額", "千元");
            return card;
        }
    }
}