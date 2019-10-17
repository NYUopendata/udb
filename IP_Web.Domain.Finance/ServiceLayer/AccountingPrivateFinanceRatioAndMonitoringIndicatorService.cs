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
    public class AccountingPrivateFinanceRatioAndMonitoringIndicatorService : ReadOnlyReportService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_AND_MONITORING_INDICATTORR_REPORT_VIEW>, IAccountingPrivateFinanceRatioAndMonitoringIndicatorService
    {
        public AccountingPrivateFinanceRatioAndMonitoringIndicatorService(
            IAccountingPrivateFinanceRatioAndMonitoringIndicator accountingPrivateFinanceRatioAndMonitoringIndicator
        , AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection accountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection
            ) : base(accountingPrivateFinanceRatioAndMonitoringIndicator, accountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                            , "統計說明"
        //                                            , "一、學年度：係指【學年度】為篩選條件。"
        //                                            , "二、設立別：係指【私立】大學校院等分類。"
        //                                            , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "四、學校名稱：係指【學校校名】。"
        //                                            , "五、學雜費收入變動率(%)："
        //                                            ,"1.	指標公式：（本學年度學雜費收入-上學年度學雜費收入）/上學年度學雜費收入。"
        //                                            ,"2.	指標定義說明：該比率是用來分析學校營運之主要收入來源變動情況。該數據如果為負數，顯示學校營運收入呈下滑現象，營運風險將上升。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            , "六、現金餘絀變動率(%)："
        //                                            ,"1.	指標公式：（本學年度扣減不動產前現金餘絀-上學年度扣減不動產前現金餘絀）/本學年度總收入。"
        //                                            ,"2.	指標定義說明：該比率主要係評估學校支付經常性支出後結餘的現金儲蓄能力。比率愈高，表示學校現金儲蓄狀況較佳，可承受之財務風險程度相對較高。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            ,"七、本期餘絀比率(%)："
        //                                            ,"1.	指標公式：本期餘絀/總收入。"
        //                                            ,"2.	指標定義說明：該比率主要係評估學校本期總體收益能力。比率愈高，表示學校財務狀況較佳，可承受之財務風險程度相對較高。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            , "八、現金流量比率(%)："
        //                                            ,"1.	指標公式：（營運活動現金流量+附屬機構淨匯回數-購置動產、無形資產及其他資產現金支出）/流動負債。"
        //                                            ,"2.	指標定義說明：該比率是用於分析學校以營運業務產生現金加上常態性附屬機構投資之淨匯回數及扣減以政府補助款收入支付之動產設備支出後，賸餘償還流動負債之能力高低。該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或籌資活動現金挹注。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            , "九、速動比率(%)："
        //                                            ,"1.	指標公式：（流動資產-材料-預付款項）/流動負債。"
        //                                            ,"2.  指標定義說明：該比率係分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期償債人較有保障。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            ,"十、可用資金比率(%)："
        //                                            ,"1.	指標公式：(現金＋銀行存款)＋(流動金融資產＋應收款項)－(流動負債－預收款項＋存入保證金＋應付退休及離職金)/人事費總額（含退休撫卹及超額年金給付）。"
        //                                            ,"2.	指標定義說明：該比率主要衡量私校短期可用資金與經常性人事費用的倍數關係，藉以測度私校人事費支出獲得保障的程度。指標倍數愈高，表示學校支付人事費的能力愈強，相對能承受的風險較高。"
        //                                            ,"3.  燈號依比值排序方式：低到高排序。"
        //                                            ,"十一、負債權益比率(%)："
        //                                            ,"1.	指標公式：總負債期末餘額/（累積餘絀+未指定用途權益基金）。"
        //                                            ,"2.	指標定義說明：該比率主要衡量學校的長期償債能力，該比率愈高，表示債權人受保障程度越低，學校財務狀況較差，可承受之風險程度相對較低。"
        //                                            ,"3.  燈號依比值排序方式：高到低排序。"
        //                                            ,"十二、舉債指數："
        //                                            ,"1. 指標公式：（貨幣性負債-貨幣性資產）／扣減不動產支出前現金餘絀。"
        //                                            ,"2.  指標定義說明：該指標僅作為評估學校融資之必要性與辦理相關作業之依據，避免學校過度舉債，致影響校務之運作及發展，不涉債務清償之保證效力。"
        //                                            ,"3.  燈號依比值排序方式：不排序。"
        //                                            ,"4.  (1)應於借款前，專案報本部核定後 始得辦理：Ｘ＞5、Ｘ＜0"
        //                                            ,"(2)應於借款後一個月內專案報本部備查：0＜Ｘ≦5"
        //                                            ,"(3)無須報本部核定或備查：X＝0。"
        //                                            ,"十三、備註："
        //                                            ,"指標燈號標準："
        //                                            ,"●綠燈：指標比率數值位於前20百分位數者"
        //                                            ,"●藍燈：指標比率數值介於20-40百分位數者"
        //                                            ,"●黃燈：指標比率數值介於40-60百分位數者"
        //                                            ,"●橙燈：指標比率數值介於60-80百分位數者"
        //                                            ,"●紅燈：指標比率數值介於80-100百分位數者。"
        //                                            ,"十四、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "學年度","設立別","學校類別" ,"學校統計處代碼", "學校名稱"
                ,"營運能力-學雜費收入變動率燈號","營運能力-學雜費收入變動率(%)數值"
                ,"營運能力-現金餘絀變動率燈號","營運能力-現金餘絀變動率(%)數值"
                ,"營運能力-本期餘絀比率燈號","營運能力-本期餘絀比率(%)數值"
                ,"償債能力-現金流量比率燈號","償債能力-現金流量比率(%)數值"
                ,"償債能力-速動比率燈號"  ,"償債能力-速動比率(%)數值"
                ,"償債能力-可用資金比率燈號"  ,"償債能力-可用資金比率(%)數值"
                ,"財務結構-負債權益比率燈號","財務結構-負債權益比率(%)數值"
                ,"其他-舉債指數"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "TUITION_INCOME_LIGHT", "TUITION_INCOME"
                    , "CASH_SURPLUS_LIGHT", "CASH_SURPLUS"
                    , "CURRENTT_SURPLUS_LIGHT", "CURRENTT_SURPLUS"
                    , "CASH_FLOW_LIGHT", "CASH_FLOW"
                    , "QUICK_RATIO_LIGHT", "QUICK_RATIO"
                    ,"AVAILABLE_FUND_LIGHT","AVAILABLE_FUND"
                    , "LIABILITIES_LIGHT", "LIABILITIES"
                    , "DEBT_INDEX" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateFinanceRatioAndMonitoringIndicatorParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateFinanceRatioAndMonitoringIndicatorParameterRequest>(Parameter);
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