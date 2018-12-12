using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ViewModel;
using IP_Web.Service.School.OpenDataPageParameter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.School.OpenData
{
    public class StatLibaryBookInforMationFundingService : FilterService<StatLibaryBookInforMationFundingViewModel, OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW, StatLibaryBookInforMationFunding>, IStatLibaryBookInforMationFundingService
    {
        public StatLibaryBookInforMationFundingService()
            : this(new StatLibaryBookInforMationFunding())
        {
        }

        public StatLibaryBookInforMationFundingService(StatLibaryBookInforMationFunding obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items = {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、購買圖書經費："
                                                    ,"1.  購買圖書經費：包括全校購買圖書、非書資料、期刊...等館藏或購置電子資料庫之費用，並含分配給各系所之購買圖書資料費；其中國立大學經費以「年度」決算數計，私立大學校院以「學年度」決算數計。"
                                                    ,"2.  若學校教師因獲得某專案研究計畫經費，該經費所購置之圖書屬於計畫使用，非屬學校圖書財產且未列入學校圖書編目，故不可列計該圖書經費。"
                                                    ,"六、學生數：係指資料包含資料標準日(10月15日)在學且有學籍之本國籍學生、僑生、外國籍學生與陸生在內；休退學、選讀生、學分班、交換生(非學位生)、保留入學資格或無學籍學生則不列入計算。"
                                                    ,"七、近3學年度購買圖書經費之平均	：係指學校【近3學年度購買圖書經費之平均】。：係指學校【近3學年度購買圖書經費之平均】。"
                                                    ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校8. 購買圖書經費及捐贈圖書冊數統計表」、【教育部技職司技專校院校務資料庫】之「表5-2圖書館經費資源表」產出，並由【教育部統計處】彙整提供，公立學校決算經費換算為「學年度」計。"
                                                    ,"九、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items = {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、購買圖書經費："
                                                    ,"1.  購買圖書經費：包括全校購買圖書、非書資料、期刊...等館藏或購置電子資料庫之費用，並含分配給各系所之購買圖書資料費；其中國立大學經費以「年度」決算數計，私立大學校院以「學年度」決算數計。"
                                                    ,"2.  若學校教師因獲得某專案研究計畫經費，該經費所購置之圖書屬於計畫使用，非屬學校圖書財產且未列入學校圖書編目，故不可列計該圖書經費。"
                                                    ,"六、學生數：係指資料包含資料標準日(10月15日)在學且有學籍之本國籍學生、僑生、外國籍學生與陸生在內；休退學、選讀生、學分班、交換生(非學位生)、保留入學資格或無學籍學生則不列入計算。"
                                                    ,"七、近3年購買圖書經費之平均：係指學校【近3年購買圖書經費之平均】。"
                                                    ,"八、備註：	本表之各項金額數據以新臺幣「元」為統計單位。"
                                                    ,"九、資料來源：資料由【教育部統計處】提供，公立學校決算經費換算為「學年度」計。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"105學年度購買圖書經費","105學年度學生數","105學年度每生平均圖書經費"
                        ,"104學年度購買圖書經費","104學年度學生數","104學年度每生平均圖書經費"
                        ,"103學年度購買圖書經費","103學年度學生數","103學年度每生平均圖書經費"
                        ,"近3學年度購買圖書經費之平均"
                };
                return sheet_header;
            }
            else
            {
                string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"104學年度購買圖書經費","104學年度學生數","104學年度每生平均圖書經費"
                        ,"103學年度購買圖書經費","103學年度學生數","103學年度每生平均圖書經費"
                        ,"102學年度購買圖書經費","102學年度學生數","102學年度每生平均圖書經費"
                        ,"近3年購買圖書經費之平均"
                };
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        , "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                        , "D_14_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校6.近3學年度學校購買圖書資料費及其每生平均經費-以「校」統計";
        }

        public override IEnumerable<StatLibaryBookInforMationFundingViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatLibaryBookInforMationFundingViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatLibaryBookInforMationFundingParameterRequest parameters = ParameterTranslate.Deserialize<StatLibaryBookInforMationFundingParameterRequest>(Parameter);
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