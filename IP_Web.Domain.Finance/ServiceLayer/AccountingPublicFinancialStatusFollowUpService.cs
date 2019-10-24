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
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPublicFinancialStatusFollowUpService : ReadOnlyReportService<AccountingPublicFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW>
        , IAccountingPublicFinancialStatusFollowUpService
    {
        public AccountingPublicFinancialStatusFollowUpService(
            IAccountingPublicFinancialStatusFollowUp accountingPublicFinancialStatusFollowUp
            , AccountingPublicFinancialStatusFollowUpDefinitionCollection accountingPublicFinancialStatusFollowUpDefinitionCollection
            ) : base(accountingPublicFinancialStatusFollowUp, accountingPublicFinancialStatusFollowUpDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "查核年度","設立別","學校類別" , "學校統計處代碼","學校名稱"
                        , "受查範圍(年度)" , "未發現重大異常情形"
                        , "建議改進事項(件)", "更正事項(件)","收回事項(件)"
                        ,"查明事項(件)","其他事項(件)"
                         ,"本部持續追蹤改善結果說明"
                        ,"備註"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AUDIT_RANGE"
                    , "NONE", "IMPROVE", "REVISE", "RECOVER", "INQUIRY"
                        , "OTHER", "RESULT", "COMMENT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPublicFinancialStatusFollowUpViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPublicFinancialStatusFollowUpParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPublicFinancialStatusFollowUpParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<AccountingPublicFinancialStatusFollowUpViewModel> source, string objectId)
        {
            var sumList = source
                         .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                         .Select(m => new OpenDataSampleData
                         {
                             Year = m.Key.YEAR,
                             ObjectId = m.Key.UNIVERSITY_KEY,
                             Total = m.Count()
                         })
                         .ToList().OrderBy(p => p.Total);
            AccountingPublicFinancialStatusFollowUpCardModel card = new AccountingPublicFinancialStatusFollowUpCardModel(sumList, objectId);
            card.ReportName = "查核國立各校財務狀況結果及追蹤辦理情形";
            //card.UnitOfMeasurement = "%";
            return card;
        }
    }
}