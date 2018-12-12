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
    public class SirdUniversityRegularResearchersService : FilterService<SirdUniversityRegularResearchersViewModel, OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW, SirdUniversityRegularResearchers>, ISirdUniversityRegularResearchersService
    {
        public SirdUniversityRegularResearchersService()
            : this(new SirdUniversityRegularResearchers())
        {
        }

        public SirdUniversityRegularResearchersService(SirdUniversityRegularResearchers obj)
            : base(obj)
        { }

        //     public override SirdUniversityRegularResearchersViewModel GetSingle(string pk)
        //     {
        //SirdUniversityRegularResearchersViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //         return model;
        //     }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {  " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、國家(地區)區域別：係指該研究人員所屬國籍之國家(地區)區域別，包括【中華民國；東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
                                                      ,"七、各等級專任研究人員數及博士後研究人員數：係指依【研究員；副研究員；助理研究員；研究助理；博士後研究】等類別統計。"
                                                      ,"1.研究人員：依據「大學研究人員聘任辦法」之規定，係指在大學本職為從事研究工作之專任人員。"
                                                      ,"(1) 研究員應具下列資格之一： "
                                                      ,"A.  任大學副研究員3年以上成績優良，並有重要研究成果或專門著作者。"
                                                      ,"B.  具有博士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作8年以上，並有重要研究成果或專門著作者。"
                                                      ,"(2) 副研究員應具有下列資格之一："
                                                      ,"A.  任大學助理研究員3年以上，成績優良，並有重要研究成果或專門著作者。"
                                                      ,"B.  具有博士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作4年以上，並有重要研究成果或專門著作者。"
                                                      ,"(3) 助理研究員應具下列資格之一："
                                                      ,"A.  任大學研究助理3年以上，成績優良，並有重要研究成果或專門著作者。"
                                                      ,"B.  具有博士學位或其同等學歷證書，成績優良，並有專門著作者。"
                                                      ,"C.  具有碩士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作4年以上，並有重要研究成果或專門著作者。"
                                                      ,"(4) 研究助理應具下列資格之一："
                                                      ,"A.  具有碩士學位或其同等學歷證書，成績優良，並有專門著作者。"
                                                      ,"B.  具有學士學位後，曾在大學或研究機構從事相關之研究工作六年以上，並有研究成果或專門著作者。"
                                                      ,"2.博士後研究係指具博士學位，經學校聘用之編制外全時間能獨立進行或主持研究計畫者。"
                                                      , "八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「職5.專任研究人員及博士後研究人員統計表」、【教育部技職司技專校院校務資料庫】之「表1-15.公私立大專校院專任研究人員」提供，以每年3月15日、10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "國家(地區)區域別", "各等級 專任研究人員數-研究員", "各等級 專任研究人員數-副研究員", "各等級 專任研究人員數-助理研究員", "各等級 專任研究人員數-研究助理", "博士後研究人員數" };

            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "AREA", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教16-2. 專任研究人員及博士後研究人員表-以「校」統計";
        }

        public override IEnumerable<SirdUniversityRegularResearchersViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdUniversityRegularResearchersViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityRegularResearchersParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityRegularResearchersParameterRequest>(Parameter);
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
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                                .ThenBy(x => x.AREA);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}