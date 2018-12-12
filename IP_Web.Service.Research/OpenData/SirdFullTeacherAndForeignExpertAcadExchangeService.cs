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
    public class SirdFullTeacherAndForeignExpertAcadExchangeService : FilterService<SirdFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, SirdFullTeacherAndForeignExpertAcadExchange>, ISirdFullTeacherAndForeignExpertAcadExchangeService
    {
        public SirdFullTeacherAndForeignExpertAcadExchangeService()
            : this(new SirdFullTeacherAndForeignExpertAcadExchange())
        {
        }

        public SirdFullTeacherAndForeignExpertAcadExchangeService(SirdFullTeacherAndForeignExpertAcadExchange obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =
                        {
                            " "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、系所名稱：係指【學校系、所、學位學程之名稱】。"
                                                      ,"六、國家/地區別：包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
                                                      ,"七、境外學者來訪及專任教師參與學術交流之人次：1.	境外學者或學校內專任教師從事國際學術性交流：係指學校前一學年度學校邀請境外學者來訪；或學校內專任教師參與境內、境外國家(地區)之學校或機構舉辦之各類【國際學術研討會發表論文；國際學術合作；演講；研習活動；講學】等學術交流活動，不包括交換教師人數及博士後研究人數，並以學者實際參與「出席日期」為統計基準。"
                                                      ,"(1)  國際學術研討會發表論文：係指學校邀請境外學者參與學校舉辦國際學術研討會論文發表，且該研討會論文發表應具「對外公開徵稿」及有「審稿制度」，且至少3個「國家/地區(含)」以上(含臺灣地區)學者參與並發表論文，即可認定為國際學術研討會。若參與之境外人士為舉辦學校校內外籍師生者，則不可列入前揭國別(地區)數之計算。"
                                                      ,"(2) 國際學術合作：係指學校邀請境外學者參與學校之國際學術合作計畫，且該合作至少3個「國家/地區(含)」以上(含臺灣地區)參與者。"
                                                      ,"(3) 演講：係指學校邀請境外學者來校從事短期(3個月內)學術專題演講。"
                                                      ,"(4) 研習活動：係指學校邀請境外學者來校從事短期(3個月內)學術研習活動。"
                                                      ,"(5) 講學：係指由學校邀請境外學者來校進行非屬前4項之其他教育交流活動。"
													  //,"七、境外學者來訪人次：係指學校前一學年度邀請境外學者來訪從事【國際學術研討會發表論文；國際學術合作；演講；研習活動；講學】等學術交流活動，不包括交換教師人數及博士後研究人數，並請以學者實際參與「出席日期」為基準："
                                                      //,"(1)  國際學術研討會發表論文：係指學校邀請境外學者參與學校舉辦國際學術研討會論文發表，且該研討會論文發表應具「對外公開徵稿」及有「審稿制度」，且至少3個「國家/地區(含)」以上(含臺灣地區)學者參與並發表論文，即可認定為國際學術研討會。若參與之境外人士為舉辦學校校內外籍師生者，則不可列入前揭國別(地區)數之計算。"
                                                      //,"(2) 國際學術合作：係指學校邀請境外學者參與學校之國際學術合作計畫，且該合作至少3個「國家/地區(含)」以上(含臺灣地區)參與者。"
                                                      //,"(3) 演講：係指學校邀請境外學者來校從事短期(3個月內)學術專題演講。"
                                                      //,"(4) 研習活動：係指學校邀請境外學者來校從事短期(3個月內)學術研習活動。"
                                                      //,"(5) 講學：係指由學校邀請境外學者來校進行非屬前4項之其他教育交流活動。"
                                                      //,"八、專任教師參與人次：係指學校前一學年度專任教師參與境內、境外國家/地區之學校或機構舉辦之【國際學術研討會發表論文；國際學術合作；演講；研習活動；講學】等學術交流活動，並請以專任教師實際參與「出席日期」為基準："
                                                      //,"(1) 國際學術研討會發表論文：係指學校專任教師參與境內、境外學校或機構舉辦國際學術研討會論文發表，且該研討會論文發表應具「對外公開徵稿」及有「審稿制度」，且至少3個「國家/地區(含)」以上(含臺灣地區)學者參與並發表論文，即可認定為國際學術研討會。若參與之境外人士為舉辦學校校內外籍師生者，則不可列入前揭國別(地區)數之計算。"
                                                      //,"(2) 國際學術合作：係指學校專任教師參與國際學術合作計畫，且該合作至少3個「國家/地區(含)」以上(含臺灣地區)參與者。"
                                                      //,"(3) 演講：係指學校專任教師參與境內(不包含參與校內自辦)、境外學校或機構舉辦短期(3個月內)學術專題演講。"
                                                      //,"(4) 研習活動：係指學校專任教師參與境內(不包含參與校內自辦)、境外學校或機構舉辦短期(3個月內)學術研習活動。"
                                                      //,"(5) 講學：係指學校專任教師參與非屬前4項之境內(不包含參與校內自辦)、境外學校或機構之教育交流活動。"
                                                      ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研6.學校及專任教師學術交流活動情形表」、【教育部技職司技專校院校務資料庫】之「表6-4.教師交流人員名冊」提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所名稱"
                        ,"國家/地區別"
                        ,"境外學者來訪人次","專任教師參與人次"
					//, "境外學者來訪人次-國際學術研討會發表論文", "境外學者來訪人次-國際學術合作", "境外學者來訪人次-演講","境外學者來訪人次-研習活動","境外學者來訪人次-講學"
					//, "專任教師參與人次-國際學術研討會發表論文", "專任教師參與人次-國際學術合作", "專任教師參與人次-演講","專任教師參與人次-研習活動","專任教師參與人次-講學"
				};
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_NAME"
                        ,"AREA"
                        ,"D_3_COUNT","D_4_COUNT"
						//, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						//, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT"
						};
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "研6-1. 學校及專任教師學術交流活動情形表-以「系、所」統計";
        }

        public override IEnumerable<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdFullTeacherAndForeignExpertAcadExchangeParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdFullTeacherAndForeignExpertAcadExchangeParameterRequest>(Parameter);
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