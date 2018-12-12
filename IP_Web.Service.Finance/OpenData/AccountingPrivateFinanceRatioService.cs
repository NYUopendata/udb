using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.PageParameter;
using IP_Web.Service.Finance.OpenData.ViewModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingPrivateFinanceRatioService : FilterService<AccountingPrivateFinanceRatioViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW, AccountingPrivateFinanceRatio>, IAccountingPrivateFinanceRatioService
    {
        public AccountingPrivateFinanceRatioService()
            : this(new AccountingPrivateFinanceRatio())
        {
        }

        public AccountingPrivateFinanceRatioService(AccountingPrivateFinanceRatio obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "三、學校：係指【學校校名】。"
                                                    , "四、累積餘絀比率："
                                                    ,"1. 指標公式：（累積餘絀+未指定用途權益基金）/總資產。"
                                                    ,"2.  指標定義說明：該比率係在衡量學校長期獲利能力，比率愈高，表示學校財務狀況較佳，相對能承受的風險較高。"
                                                    ,"3.  燈號依比值排序方式：高到低排序。"
                                                    , "五、資產效益比率(原本期餘絀比率)："
                                                    ,"1.	指標公式：本期餘絀/平均總資產。"
                                                    ,"2.  指標定義說明：該比率主要係評估學校運用總資產所產生之總體收益能力。比率愈高，表示學校財務狀況較佳，可承受之財務風險程度相對較高。"
                                                    ,"3.  燈號依比值排序方式：高到低排序。"
                                                    , "六、現金流量比率："
                                                    ,"1.	指標公式：營運活動現金流量/流動負債。"
                                                    ,"2.  指標定義說明：該比率是用於分析學校以營運業務產生現金賸餘償還流動負債之能力高低。該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或融資活動現金挹注。"
                                                    ,"3.  燈號依比值排序方式：高到低排序。"
                                                    , "七、速動比率："
                                                    ,"1.	指標公式：（流動資產-材料-預付款項）/流動負債。"
                                                    ,"2.  指標定義說明：該比率係分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期償債人較有保障。"
                                                    ,"3.  燈號依比值排序方式：高到低排序。"
                                                    ,"八、負債變動率："
                                                    ,"1.	指標公式：（總負債期末餘額-總負債期初餘額）/總負債期初餘額。"
                                                    ,"2.  指標定義說明：該比率主要衡量學校負債變動情形，該比率如果為正數，顯示學校整體負債較前一年度增加，日後償付額度加大。"
                                                    ,"3.  燈號依比值排序方式：低到高排序。"
                                                    ,"九、學雜費收入變動率："
                                                    ,"1. 指標公式：（本學年度學雜費收入-上學年度學雜費收入）/上學年度學雜費收入。"
                                                    ,"2.  指標定義說明：該比率是用來分析學校營運之主要收入來源變動情況。該數據如果為負數，顯示學校營運收入呈下滑現象，營運風險將上升。"
                                                    ,"3.  燈號依比值排序方式：高到低排序。"
                                                    ,"十、舉債指數："
                                                    ,"1. 指標公式：（貨幣性負債-貨幣性資產）／扣減不動產支出前現金餘絀。"
                                                    ,"2.  指標定義說明：該指標僅作為評估學校融資之必要性與辦理相關作業之依據，避免學校過度舉債，致影響校務之運作及發展，不涉債務清償之保證效力。"
                                                    ,"3.  燈號依比值排序方式：不排序。"
                                                    ,"4.  (1)應於借款前，專案報本部核定後 始得辦理：Ｘ＞5、Ｘ＜0"
                                                    ,"(2)應於借款後一個月內專案報本部備查：0＜Ｘ≦5"
                                                    ,"(3)無須報本部核定或備查：X＝0。"
                                                    ,"十一、備註："
                                                    ,"指標燈號標準："
                                                    ,"●綠燈：指標比率數值位於前20百分位數者"
                                                    ,"●藍燈：指標比率數值介於20-40百分位數者"
                                                    ,"●黃燈：指標比率數值介於40-60百分位數者"
                                                    ,"●橙燈：指標比率數值介於60-80百分位數者"
                                                    ,"●紅燈：指標比率數值介於80-100百分位數者。"
                                                    ,"十二、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "學年度","學校類別" ,"學校統計處代碼", "學校","營運能力-累積餘絀比率燈號","營運能力-累積餘絀比率(%)數值","營運能力-資產效益比率燈號","營運能力-資產效益比率(%)數值","營運能力-學雜費收入變動率燈號","營運能力-學雜費收入變動率(%)數值","償債能力-現金流量比率燈號","償債能力-現金流量比率(%)數值","償債能力-速動比率燈號"  ,"償債能力-速動比率(%)數值"  ,"財務結構-負債變動率燈號","財務結構-負債變動率(%)數值","其他-舉債指數"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR"/*, "BUILD_TYPE_NAME""*/, "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT_LIGHT", "D_5_COUNT", "D_6_COUNT_LIGHT", "D_6_COUNT", "D_7_COUNT_LIGHT", "D_7_COUNT", "D_8_COUNT_LIGHT", "D_8_COUNT", "D_9_COUNT_LIGHT", "D_9_COUNT", "D_10_COUNT_LIGHT", "D_10_COUNT", "D_11_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財2-5.私立學校財務相關比率-以「校」統計";
        }

        public override IEnumerable<AccountingPrivateFinanceRatioViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingPrivateFinanceRatioViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateFinanceRatioParameterRequest parameters = JsonConvert.DeserializeObject<AccountingPrivateFinanceRatioParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                {
                    try
                    {
                        if (HttpContext.Current.User.Identity.IsAuthenticated)
                            FilterData = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N"));
                    }
                    catch (HttpException)
                    {
                    }
                }
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}