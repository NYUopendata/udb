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
    public class StatUniversityPartTimeTeacherService : FilterService<StatUniversityPartTimeTeacherViewModel, OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, StatUniversityPartTimeTeacher>, IStatUniversityPartTimeTeacherService
    {
        public StatUniversityPartTimeTeacherService()
            : this(new StatUniversityPartTimeTeacher())
        {
        }

        public StatUniversityPartTimeTeacherService(StatUniversityPartTimeTeacher obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、兼任教師數："
                                                    ,"1.	兼任教師：係指學校依據「教師法」、「教育人員任用條例」及下列條件之一者，且依學校程序完成聘任之【男、女】兼任教師。"
                                                    ,"(1) 公立大專院校：依「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」進用之兼任教師、兼任專業技術人員或兼任專業及技術教師，且依學校程序完成聘任。"
                                                    ,"(2) 私立大專院校：僅從事發給學分或授予學位之課程教學，且為「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」所稱之兼任教師、兼任專業技術人員或兼任專業及技術教師。"
                                                    ,"2.	各職級兼任教師數：係指學校依相關規定「聘任」之兼任【教授、副教授、助理教授、講師、其他教師】等職級之【男、女】教師人數，包括學校聘任之境內、外兼任教師數。"
                                                    ,"3.  其他教師：係指學校軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。"
                                                    ,"4.	本表資料不包括僅授課於「附設進修學院及附設進修專校」之兼任教師。"
                                                    , "六、兼任助理教授以上人數：係指學校依相關規定聘任之兼任【教授、副教授、助理教授】之教師人數加總。"
                                                    ,"七、兼任講師以上人數：係指學校依相關規定聘任之兼任【教授、副教授、助理教授、講師】之教師人數加總。"
                                                    ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教1. 專兼任教師明細表」、【教育部技職司技專校院校務資料庫】之「表1-1教師基本資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、兼任教師數："
                                                    ,"1.	兼任教師：係指學校依據「教師法」、「教育人員任用條例」及下列條件之一者，且依學校程序完成聘任之【男、女】兼任教師。"
                                                    ,"(1) 公立大專院校：依「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」進用之兼任教師、兼任專業技術人員或兼任專業及技術教師，且依學校程序完成聘任。"
                                                    ,"(2) 私立大專院校：僅從事發給學分或授予學位之課程教學，且為「專科以上學校兼任教師聘任辦法」、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」所稱之兼任教師、兼任專業技術人員或兼任專業及技術教師。"
                                                    ,"2.	各職級兼任教師數：係指學校依相關規定「聘任」之兼任【教授、副教授、助理教授、講師、其他教師】等職級之【男、女】教師人數。"
                                                    ,"3.  其他教師：係指學校軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。"
                                                    , "六、兼任助理教授以上人數：係指學校依相關規定聘任之兼任【教授、副教授、助理教授】之教師人數加總。"
                                                    ,"七、兼任講師以上人數：係指學校依相關規定聘任之兼任【教授、副教授、助理教授、講師】之教師人數加總。"
                                                    ,"八、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        , "教師總數", "教師總數男" , "教師總數女"
                        , "教授男","教授女","副教授男","副教授女","助理教授男","助理教授女","講師男","講師女","其他教師男","其他教師女"
                        ,"兼任助理教授以上總人數","兼任助理教授以上總人數男","兼任助理教授以上總人數女"
                        ,"兼任講師以上總人數","兼任講師以上總人數男","兼任講師以上總人數女"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                                          ,"D_5_COUNT","D_6_COUNT","D_7_COUNT"
                                          ,"D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT","D_14_COUNT","D_15_COUNT","D_16_COUNT","D_17_COUNT"
                                          ,"D_18_COUNT","D_19_COUNT","D_20_COUNT"
                                          ,"D_21_COUNT","D_22_COUNT","D_23_COUNT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教2-2.兼任教師數-以「校」統計";
        }

        public override IEnumerable<StatUniversityPartTimeTeacherViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<StatUniversityPartTimeTeacherViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityPartTimeTeacherParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityPartTimeTeacherParameterRequest>(Parameter);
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
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}