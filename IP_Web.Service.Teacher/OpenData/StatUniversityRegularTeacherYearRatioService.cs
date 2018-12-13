using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Teacher.PageParameter;
using IP_Web.ReportBase.PageParameter;
using System.Web;

namespace IP_Web.Service.Teacher.OpenData
{
    public class StatUniversityRegularTeacherYearRatioService : FilterService<StatUniversityRegularTeacherYearRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, StatUniversityRegularTeacherYearRatio>, IStatUniversityRegularTeacherYearRatioService
    {
        public StatUniversityRegularTeacherYearRatioService()
            : this(new StatUniversityRegularTeacherYearRatio())
        {
        }

        public StatUniversityRegularTeacherYearRatioService(StatUniversityRegularTeacherYearRatio obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專任教師人數："
                                                    ,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間之專任教師。"
                                                    ,"2.	本表資料不包括僅授課於「附設進修學院及附設進修專校」之專任教師。"
                                                    , "六、專任教師人數增減比率：係指學校當學年專任教師人數與前一學年專任教師人數之差數占前一學年專任教師人數比率。例：學校105學年專任教師數增減比率＝(105學年專任教師人數－104學年專任教師人數) / 104學年專任教師人數。"
                                                    ,"七、備註："
                                                    ,"大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。"
                                                    ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教1. 專兼任教師明細表」、【教育部技職司技專校院校務資料庫】之「表1-1教師基本資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、專任教師人數："
                                                    ,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
                                                    ,"2.  專任教師人數資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                                                    , "六、專任教師人數增減比率：係指學校當學年專任教師人數與前一學年專任教師人數之差數占前一學年專任教師人數比率。例：學校105學年專任教師數增減比率＝(105學年專任教師人數－104學年專任教師人數) / 104學年專任教師人數。"
                                                    ,"七、備註："
                                                    ,"1.	國立屏東大學於103年8月1日由原國立屏東教育大學及國立屏東商業技術學院合併成立，該校102學年度專任教師人數由原國立屏東教育大學及國立屏東商業技術學院等2校之相加數為計算基準。"
                                                    ,"2.  康寧大學於104年8月1日與康寧醫護管理暨專科學校合併，該校102學年度及103學年度專任教師人數為原康寧大學與康寧醫護管理暨專科學校等2校之相加數為計算基準。"
                                                    ,"3.  中信金融管理學院於104年6月16日由原興國管理學院改名成立，尚無102學年度及103學年度學校專任教師人數資料。"
                                                    ,"4.  法鼓文理學院於103年8月1日由原法鼓佛教學院與法鼓人文社會學院合併更名成立，尚無102學年度學校專任教師人數資料。"
                                                    ,"八、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
			int Year = 0;
			if (IsAuthenticated)
			{
				//GetAllbyMemory 異常 會抓到106年度
				//Year = FilterExecuting(null).FirstOrDefault().YEAR;
				Year = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N")).FirstOrDefault().YEAR;
				
			}
			else
			{
				 Year = GetAllbyMemory(ExportSheetFormName(IsAuthenticated), (x => x.ACTIVE.Equals("Y"))).FirstOrDefault().YEAR;
			}			

			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,string.Format("專任教師數{0}學年度",Year)
						,string.Format("專任教師數{0}學年度",Year-1)
						,string.Format("專任教師數{0}學年度",Year-2)
						,string.Format("專任教師數{0}學年度",Year-3)
						,string.Format("專任教師增減比率(%) {0}學年度",Year)
						,string.Format("專任教師增減比率(%) {0}學年度",Year-1)
						,string.Format("專任教師增減比率(%) {0}學年度",Year-2)
				};
			return sheet_header;



		}

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                                          ,"CURRENT_TEACHER_COUNT","NEARLY_1_TEACHER_COUNT","NEARLY_2_TEACHER_COUNT","NEARLY_3_TEACHER_COUNT"
                                          ,"CURRENT_GROWTH_RATE","NEARLY_1_GROWTH_RATE","NEARLY_2_GROWTH_RATE"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教6.近3學年度專任教師數增減比率-以「校」統計";
        }

        public override IEnumerable<StatUniversityRegularTeacherYearRatioViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatUniversityRegularTeacherYearRatioViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityRegularTeacherYearRatioParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityRegularTeacherYearRatioParameterRequest>(Parameter);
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