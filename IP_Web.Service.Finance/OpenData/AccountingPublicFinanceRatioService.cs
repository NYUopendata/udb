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
    public class AccountingPublicFinanceRatioService : FilterService<AccountingPublicFinanceRatioViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW, AccountingPublicFinanceRatio>, IAccountingPublicFinanceRatioService
    {
        public AccountingPublicFinanceRatioService()
            : this(new AccountingPublicFinanceRatio())
        {
        }

        public AccountingPublicFinanceRatioService(AccountingPublicFinanceRatio obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、年度：係指學校決算經費之【年度】，國立學校會計年度，於每年1月1日開始，至同年12月31日止。"
                                                    , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "三、基金名稱：係指【基金名稱】。"
                                                    , "四、學雜費收入占總收入比率："
                                                    ,"學雜費收入占總收入比率＝學雜費收入／總收入 "
                                                    ,"說明：學校收入來源中，仰賴學雜費收入之比率，比率愈高顯示學校越易受學生招生情形，影響整體收入。"
                                                    , "五、負債占總資產比率："
                                                    ,"負債占總資產比率＝（負債總額－應付代管資產）／（資產總額－代管資產淨額）"
                                                    ,"(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
                                                    ,"(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
                                                    , "六、速動比率："
                                                    ,"速動比率＝（流動資產－存貨－預付款項）／流動負債"
                                                    ,"說明：分析學校流動負債由流動性較高之流動資產償還之能力，此指標比流動比率更能體現償還短期債務能力，該比率愈高，對短期債權人較有保障。"
                                                    , "七、營運活動淨現金流量占流動負債比率："
                                                    ,"營運活動淨現金占流動負債比率＝營運活動淨現金流量／流動負債 "
                                                    ,"說明：現金是所有流動資產中流動性最高之科目，此比率是用於分析學校以營運業務產生現金賸餘償還流動負債之能力高低。該數據如果為負數，顯示學校營運活動產生現金短絀，償還流動負債另需仰賴投資活動或融資活動現金挹注。"
                                                    ,"八、備註："
                                                    ,"1.  (註1)學雜費收入無須扣除學雜費減免。"
                                                    ,"2.  財務比率分析皆含附設實驗國民小學之數據。本表不包括臺北市立大學資訊。"
                                                    ,"九、資料由【教育部會計處】提供；國立以學校每年4月30日前，由行政院院編決算資料為基礎，經教育部彙整後公告。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "年度", "學校類別", "學校統計處代碼", "基金名稱", "學雜費收入占總收入比率(%)(財務結構，註1)","負債占總資產比率(%)(財務結構允當性)","速動比率(%)(短期償債能力)","營運活動淨現金流量占流動負債比率(%)(指學校營運產生的主要收支現金賸餘，用以償還流動負債之能力)"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR",/* "BUILD_TYPE_NAME",*/ "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財1-5.國立學校財務相關比率-以「校」統計";
        }

        public override IEnumerable<AccountingPublicFinanceRatioViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingPublicFinanceRatioViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPublicFinanceRatioParameterRequest parameters = JsonConvert.DeserializeObject<AccountingPublicFinanceRatioParameterRequest>(Parameter);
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