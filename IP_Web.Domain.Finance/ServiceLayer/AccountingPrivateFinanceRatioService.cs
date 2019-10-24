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
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateFinanceRatioService : ReadOnlyReportService<AccountingPrivateFinanceRatioViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW>, IAccountingPrivateFinanceRatioService
    {
        public AccountingPrivateFinanceRatioService(
            IAccountingPrivateFinanceRatio accountingPrivateFinanceRatio
        , AccountingPrivateFinanceRatioDefinitionCollection accountingPrivateFinanceRatioDefinitionCollection
            ) : base(accountingPrivateFinanceRatio, accountingPrivateFinanceRatioDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "學年度","設立別","學校類別" ,"學校統計處代碼", "學校名稱"
                ,"營運能力-累積餘絀比率燈號","營運能力-累積餘絀比率(%)數值"
                ,"營運能力-資產效益比率燈號","營運能力-資產效益比率(%)數值"
                ,"營運能力-學雜費收入變動率燈號","營運能力-學雜費收入變動率(%)數值"
                ,"償債能力-現金流量比率燈號","償債能力-現金流量比率(%)數值"
                ,"償債能力-速動比率燈號"  ,"償債能力-速動比率(%)數值"
                ,"財務結構-負債變動率燈號","財務結構-負債變動率(%)數值"
                ,"其他-舉債指數"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "ACCUMULATED_DEFICIT_LIGHT", "ACCUMULATED_DEFICIT"
                    , "ASSET_EFFICIENCY_LIGHT", "ASSET_EFFICIENCY"
                    , "TUITION_INCOME_LIGHT", "TUITION_INCOME"
                    , "CASH_FLOW_LIGHT", "CASH_FLOW"
                    , "QUICK_RATIO_LIGHT", "QUICK_RATIO"
                    , "LIABILITIES_LIGHT", "LIABILITIES"
                    , "DEBT_INDEX" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateFinanceRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateFinanceRatioParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateFinanceRatioParameterRequest>(Parameter);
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
    }
}