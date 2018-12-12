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
    public class SirdRegularResearchersService : FilterService<SirdRegularResearchersViewModel, OPENDATA_T_SIRD_REGULAR_RESEARCHERS_REPORT_VIEW, SirdRegularResearchers>, ISirdRegularResearchersService
    {
        public SirdRegularResearchersService()
            : this(new SirdRegularResearchers())
        {
        }

        public SirdRegularResearchersService(SirdRegularResearchers obj)
            : base(obj)
        { }

        //     public override SirdRegularResearchersViewModel GetSingle(string pk)
        //     {
        //SirdRegularResearchersViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //         return model;
        //     }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = { " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                      , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "五、學校名稱：係指【學校校名】。"
                                                      , "六、單位名稱：係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。"
                                                      , "七、國籍/地區別：係指專任研究人員及博士後研究人員所屬國籍或地區別。"
                                                      , "八、等級：係指依【研究員；副研究員；助理研究員；研究助理；博士後研究】等類別統計。"
                                                      ,"1.研究人員：依據「大學研究人員聘任辦法」之規定，係指在大學本職為從事研究工作之專任人員。"
                                                      ,"(1) 研究員應具下列資格之一： "
                                                      ,"a.  任大學副研究員3年以上成績優良，並有重要研究成果或專門著作者。"
                                                      ,"b.  具有博士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作8年以上，並有重要研究成果或專門著作者。"
                                                      ,"(2) 副研究員應具有下列資格之一："
                                                      ,"a.  任大學助理研究員3年以上，成績優良，並有重要研究成果或專門著作者。"
                                                      ,"b.  具有博士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作4年以上，並有重要研究成果或專門著作者。"
                                                      ,"(3) 助理研究員應具下列資格之一："
                                                      ,"a.  任大學研究助理3年以上，成績優良，並有重要研究成果或專門著作者。"
                                                      ,"b.  具有博士學位或其同等學歷證書，成績優良，並有專門著作者。"
                                                      ,"c.  具有碩士學位或其同等學歷證書，曾在大學或研究機構從事相關之研究工作4年以上，並有重要研究成果或專門著作者。"
                                                      ,"(4) 研究助理應具下列資格之一："
                                                      ,"a.  具有碩士學位或其同等學歷證書，成績優良，並有專門著作者。"
                                                      ,"b.  具有學士學位後，曾在大學或研究機構從事相關之研究工作六年以上，並有研究成果或專門著作者。"
                                                      ,"2.博士後研究係指具博士學位，經學校聘用之編制外全時間能獨立進行或主持研究計畫者。"
                                                      , "九、國籍：係指教師所屬國籍為「本國籍」或「外國籍」。"
                                                      , "十、是否支領彈性薪資：係指學校研究人員是否符合【延攬及留住大專校院特殊優秀人才實施彈性薪資方案】規定支領彈性薪資，以下為統計「是」者，彈性薪資之來源為何：(1)國立大學校務基金5項自籌收入及學雜費收入/私立大學自籌款。(2)邁向頂尖大學計畫。(3)獎勵大學教學卓越計畫。(4)行政院科技部「補助大專校院獎勵特殊優秀人才措施」專款經費。(5)教育部編列經費，即為依照「教育部補助未獲發展國際一流大學及頂尖研究中心計畫或獎勵大學教學卓越計畫之大專院校實施特殊優秀人才彈性薪資申請方案審查作業原則」之專款經費。"
                                                       ,"十一、資料來源：資料由【教育部高教司大學校院校務資料庫】之「職5.專任研究人員及博士後研究人員統計表」、【教育部技職司技專校院校務資料庫】之「表1-15.公私立大專校院專任研究人員」提供，以每年3月15日、10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "單位名稱", "國籍/地區別", "等級", "有支領彈性薪資之專任研究人員及博士後研究人員數-男", "有支領彈性薪資之專任研究人員及博士後研究人員數-女", "無支領彈性薪資之專任研究人員及博士後研究人員數-小計", "有支領彈性薪資之專任研究人員及博士後研究人員數-男", "無支領彈性薪資之專任研究人員及博士後研究人員數-女", "無支領彈性薪資之專任研究人員及博士後研究人員數-小計" };

            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教16-1. 專任研究人員及博士後研究人員表-以「系、所」統計";
        }

        public override IEnumerable<SirdRegularResearchersViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdRegularResearchersViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRegularResearchersParameterRequest parameters = ParameterTranslate.Deserialize<SirdRegularResearchersParameterRequest>(Parameter);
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
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
                .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}