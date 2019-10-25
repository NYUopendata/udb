using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateCurrentExpenditureService : ReadOnlyReportService<AccountingPrivateCurrentExpenditureViewModel, OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW>, IAccountingPrivateCurrentExpenditureService
    {
        public AccountingPrivateCurrentExpenditureService(
            IAccountingPrivateCurrentExpenditure accountingPrivateCurrentExpenditure
        , AccountingPrivateCurrentExpenditureDefinitionCollection accountingPrivateCurrentExpenditureDefinitionCollection
            ) : base(accountingPrivateCurrentExpenditure, accountingPrivateCurrentExpenditureDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "學年度","設立別","學校類別", "學校統計處代碼", "學校名稱"
                        , "人事費支出(含退休撫卹+超額年金)金額(單位：千元)" , "人事費支出(含退休撫卹+超額年金)(%)"
                        , "業務費(不含折舊及攤銷)金額(單位：千元)", "業務費(不含折舊及攤銷)(%)"
                        ,"折舊及攤銷金額(單位：千元)","折舊及攤銷(%)"
                        ,"獎學金支出金額(單位：千元)","獎學金支出(%)"
                        ,"補助弱勢清寒學生之助學性支出金額(單位：千元)","補助弱勢清寒學生之助學性支出(%)"
                        ," 建築物及設備之維護費用金額(單位：千元)"," 建築物及設備之維護費用(%)"
                        ,"利息費用金額(單位：千元)","利息費用(%)"
                        ,"各項投資、基金及附屬機構損失金額(單位：千元)","各項投資、基金及附屬機構損失(%)"
                        ,"其他校務支出金額(單位：千元)","其他校務支出(%)"
                        ,"合計金額(單位：千元)","合計(%)"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "PERSONNEL", "PERSONNEL_PERCENT", "AGENCY", "AGENCY_PERCENT"
                        , "DEPRECIATION", "DEPRECIATION_PERCENT", "SCHOLARSHIP", "SCHOLARSHIP_PERCENT"
                        , "SUBSIDIZE", "SUBSIDIZE_PERCENT", "MAINTENANCE", "MAINTENANCE_PERCENT"
                        , "INTEREST_EXPENSE", "INTEREST_EXPENSE_PERCENT"
                        , "INVESTMENT_LOSS", "INVESTMENT_LOSS_PERCENT"
                        , "OTHER", "OTHER_PERCENT", "TOTAL", "TOTAL_PERCENT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateCurrentExpenditureViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateCurrentExpenditureParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateCurrentExpenditureParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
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

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateCurrentExpenditureViewModel> source, string objectId)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.TOTAL.ToString()))
                }).ToList().OrderBy(p => p.Total);
            AccountingPrivateCurrentExpenditureCardModel card = new AccountingPrivateCurrentExpenditureCardModel(sumList, objectId);
            card.ReportName = "各項經常支出";
            card.UnitOfMeasurement = "千元";
            card.AddSampleData(sumList, objectId, "金額", "千元");
            return card;
        }
    }
}