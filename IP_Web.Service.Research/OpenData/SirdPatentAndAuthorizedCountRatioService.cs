using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.PageParameter;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdPatentAndAuthorizedCountRatioService : FilterService<SirdPatentAndAuthorizedCountRatioViewModel, OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW, SirdPatentAndAuthorizedCountRatio>, ISirdPatentAndAuthorizedCountRatioService
    {
        public SirdPatentAndAuthorizedCountRatioService()
            : this(new SirdPatentAndAuthorizedCountRatio())
        {
        }

        public SirdPatentAndAuthorizedCountRatioService(SirdPatentAndAuthorizedCountRatio obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專利、新品質、授權件數："
                                                    ,"1.	本表資料以專利公告日期為主，並區分【中華民國；美國；其他國家】等專利審查國家統計專利數及新品種數合計。"
                                                    ,"(1) 中華民國有實體審查專利公告數與新品種數："
                                                    ,"A.  以學校為申請人，經中華民國智慧財產局實體審查後公告之專利數與農委會審查獲得之新品種數。"
                                                    ,"B.  有實體審查專利係指發明專利、設計專利。"
                                                    ,"C.  民國93年7月1日以前申請之新型專利。而民國93年7月1日以後申請之新型專利，已無實體審查制度，但經過技術評等且於技術報告中獲得代碼6等級者，視為有實體審查。"
                                                    ,"(2) 美國專利公告數合計："
                                                    ,"A.  以學校為申請人，在美國經美國專利商標局審查後公告之專利數。"
                                                    ,"B.  新品種在美國已列入專利申請範圍。"
                                                    ,"C.  美國公告之專利皆有實體審查。"
                                                    ,"(3) 其他國家有實體審查專利公告數與新品種數："
                                                    ,"A.  以學校為申請人，在其他國家經實體審查後公告之專利數及新品種數。"
                                                    ,"B.  本項係指在中華民國及美國以外地區申請並經實體審查後公告之專利數。"
                                                    ,"C.  如該國(中華民國及美國以外的其他國家)之專利或新品種之申請無實體審查者，不予列入計算。但若該國對此類專利或新品種，有類似於我國技術評等制度者，且其評等結果等同於我國技術報告獲得代碼6之等級，視為有實體審查。"
                                                    ,"2.  前揭僅計算以「學校」或「學校與廠商」為權利人所申請公告之專利或新品種，權利人若為「教師個人」或「廠商」，不列入計算。"
                                                    ,"六、已授權專利數及新品種數： "
                                                    ,"1.	已授權專利數及新品種數：係指有實際技術移轉或技術授權之專利與品種數目(以實際取得授權為主)，並以合約生效日為認列年度之標準。"
                                                    ,"2.  如單一合約內容中簽訂2件專利或品種的技術授權，授權數即列計為【2】件。"
                                                    ,"3.  在該年度學校為權利人(權利人為教師個人者不列入計算)之期間內，以合約為佐證資料而能證明該期間內有授權事實者，方可列計。"
                                                    ,"4.  該項專利或新品種為合作研究案之成果，其權利為學校與廠商所共有，且於合作研究案結束後，該廠商願意另外支付該項專利或新品種之衍生運用金(包括但不限於簽約金、授權金、權利金、衍生利益金、股權(優先認定市場公開價值，其次為面值)等)，則該項專利或新品種視為已授權。"
                                                    ,"5.  簽訂合約之內容須有技術移轉條款方可列計。"
                                                    ,"七、資料來源： 資料由【教育部高教司大學校院校務資料庫】之「研12.專利、新品種、授權件數表」、【教育部技職司技專校院校務資料庫】之「表14-4.專利、新品種、授權件數表」、「表1-12.教師專利/新品種資料表」、「表1-16.教師技術移轉或授權資料表」提供，並以每年3月統計前一年度資料為主。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專利、新品質、授權件數："
                                                    ,"1.	本表資料以專利公告日期為主，並區分【中華民國；美國；其他國家】等專利審查國家統計專利數及新品種數合計。"
                                                    ,"(1) 中華民國有實體審查專利公告數與新品種數："
                                                    ,"A.  以學校為申請人，經中華民國智慧財產局實體審查後公告之專利數與農委會審查獲得之新品種數。"
                                                    ,"B.  有實體審查專利係指發明專利、設計專利。"
                                                    ,"C.  民國93年7月1日以前申請之新型專利。而民國93年7月1日以後申請之新型專利，已無實體審查制度，但經過技術評等且於技術報告中獲得代碼6等級者，視為有實體審查。"
                                                    ,"(2) 美國專利公告數合計："
                                                    ,"A.  以學校為申請人，在美國經美國專利商標局審查後公告之專利數。"
                                                    ,"B.  新品種在美國已列入專利申請範圍。"
                                                    ,"C.  美國公告之專利皆有實體審查。"
                                                    ,"(3) 其他國家有實體審查專利公告數與新品種數："
                                                    ,"A.  以學校為申請人，在其他國家經實體審查後公告之專利數及新品種數。"
                                                    ,"B.  本項係指在中華民國及美國以外地區申請並經實體審查後公告之專利數。"
                                                    ,"C.  如該國(中華民國及美國以外的其他國家)之專利或新品種之申請無實體審查者，不予列入計算。但若該國對此類專利或新品種，有類似於我國技術評等制度者，且其評等結果等同於我國技術報告獲得代碼6之等級，視為有實體審查。"
                                                    ,"2.  前揭僅計算以「學校」或「學校與廠商」為權利人所申請公告之專利或新品種，權利人若為「教師個人」或「廠商」，不列入計算。"
                                                    ,"六、已授權專利數及新品種數： "
                                                    ,"1.  已授權專利數及新品種數：係指有實際技術移轉或技術授權之專利與品種數目(以實際取得授權為主)，並以授權合約簽定日期為認列年度之標準。"
                                                    ,"2.  如單一合約內容中簽訂2件專利或品種的技術授權，授權數即列計為【2】件。"
                                                    ,"3.  在該年度學校為權利人(權利人為教師個人者不列入計算)之期間內，以合約為佐證資料而能證明該期間內有授權事實者，方可列計。"
                                                    ,"4.  該項專利或新品種為合作研究案之成果，其權利為學校與廠商所共有，且於合作研究案結束後，該廠商願意另外支付該項專利或新品種之衍生運用金(包括但不限於簽約金、授權金、權利金、衍生利益金、股權(優先認定市場公開價值，其次為面值)等)，則該項專利或新品種視為已授權。"
                                                    ,"5.  簽訂合約之內容須有技術移轉條款方可列計。"
                                                    ,"七、資料來源：    資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年3月統計前一年度資料為主。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "中華民國有實體審查小計",  "中華民國有實體審查專利公告數",  "中華民國有實體審查新品種數", "美國專利公告數","其他國家有實體審查小計","其他國家有實體審查專利公告數","其他國家有實體審查新品種數", "已授權小計", "已授權專利公告數", "已授權新品種數"
                   };
                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "中華民國有實體審查專利公告數與新品種數", "美國專利公告數","其他國家有實體審查專利公告數與新品種數", "已授權專利公告數與新品種數"
                   };
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] columnList = { "YEAR", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Roc_Total", "Roc_Patent", "Roc_New_Item", "Us_Total", "Other_Total", "Other_Patent", "Other_New_Item", "Authorised_Total", "Authorised_Patent", "Authorised_New_Item", };
                return columnList;
            }
            else
            {
                string[] columnList = { "YEAR", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Roc_Total", "Us_Total", "Other_Total", "Authorised_Total" };
                return columnList;
            }
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研3.學校申請專利、新品種及授權件數-以「校」統計";
        }

        public override IEnumerable<SirdPatentAndAuthorizedCountRatioViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdPatentAndAuthorizedCountRatioViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdPatentAndAuthorizedCountRatioParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdPatentAndAuthorizedCountRatioParameterRequest>(Parameter);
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