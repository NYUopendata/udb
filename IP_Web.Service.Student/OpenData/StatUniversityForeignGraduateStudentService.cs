using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Student.OpenData.PageParameter;
using IP_Web.ReportBase.PageParameter;
using System.Web;

namespace IP_Web.Service.Student.OpenData
{
    public class StatUniversityForeignGraduateStudentService : FilterService<StatUniversityForeignGraduateStudentViewModel, OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, StatUniversityForeignGraduateStudent>, IStatUniversityForeignGraduateStudentService
    {
        public StatUniversityForeignGraduateStudentService()
            : this(new StatUniversityForeignGraduateStudent())
        {
        }

        public StatUniversityForeignGraduateStudentService(StatUniversityForeignGraduateStudent obj)
            : base(obj)
        { }

        //public override StatGraduateStudentViewModel GetSingle(string pk)
        //{
        //    StatGraduateStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //    return model;
        //}

        public override IEnumerable<StatUniversityForeignGraduateStudentViewModel> FilterExecuting(string Parameter)
        {
            StatUniversityForeignGraduateStudentParameterRequest parameters = null;
            IEnumerable<StatUniversityForeignGraduateStudentViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<StatUniversityForeignGraduateStudentParameterRequest>(Parameter);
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
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE); ;
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、學制班別(日間)：係指【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "六、境外畢業生總人數：係指前一學年度之「外國學生」、「僑生」、「港澳地區」及「大陸地區」之畢業【男、女】學生人數。"
                                                      , "七、畢業外國學生：係指前一學年度之外國學生畢業【男、女】學生人數。"
                                                      , "八、畢業僑生：係指前一學年度之僑生畢業【男、女】學生人數。"
                                                      , "九、畢業港澳地區學生：係指前一學年度之港澳地區畢業【男、女】學生人數。"
                                                      , "十、畢業大陸地區學生：係指前一學年度之大陸地區畢業【男、女】學生人數。"
                                                      , "十一、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日，其中外國學生（含雙聯學制生）、僑生、港澳生資料由「全國大專校院境外生資料管理資訊系統」產出；大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
                        , "境外畢業生總人數小計", "境外畢業生總人數男", "境外畢業生總人數女"
                        , "畢業外國學生小計", "畢業外國學生男", "畢業外國學生女"
                        , "畢業生僑生小計", "畢業生僑生男", "畢業生僑生女"
                        , "畢業港澳地區學生小計", "畢業港澳地區學生男", "畢業港澳地區學生女"
                        , "畢業大陸地區學生小計", "畢業大陸地區學生男", "畢業大陸地區學生女"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                        ,"D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        , "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                        , "D_14_COUNT", "D_15_COUNT", "D_16_COUNT"
                        , "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
            };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學3-6.境外畢業生數-以「校(含學制班別)」統計";
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}