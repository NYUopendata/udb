using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer.PageParameter;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Research.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdIndustryCooperativeResearchProjectRatioService : ReadOnlyReportService<SirdIndustryCooperativeResearchProjectRatioViewModel, OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW>
        , ISirdIndustryCooperativeResearchProjectRatioService
    {
        public SirdIndustryCooperativeResearchProjectRatioService(
            ISirdIndustryCooperativeResearchProjectRatio sirdIndustryCooperativeResearchProjectRatio
            , SirdIndustryCooperativeResearchProjectRatioDefinitionCollection sirdIndustryCooperativeResearchProjectRatioDefinitionCollection
            ) : base(sirdIndustryCooperativeResearchProjectRatio, sirdIndustryCooperativeResearchProjectRatioDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items = {" "
        //                                            , "統計說明"
        //                                            , "一、年度[歷史資料]：係指【年度】為篩選條件。"
        //                                            , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                            , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "四、學校名稱：係指【學校校名】。"
        //                                            , "五、專任教師數	："
        //                                            ,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"
        //                                            ,"2.	專任教師數以每年10月15日為資料統計基準日。例：學校承接計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"
        //                                            ,"六、全校總經費：   係指統計每年1月1日至每年12月31日學校各式收入之總和，以「財務報表－收入明細表」之總計為準(例如：學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及捐贈收入、作業收益、財務收入、其他收入)。"
        //                                            , "七、學校承接計畫經費-政府部門資助："
        //                                            ,"1.	學校承接計畫：包括產學合作計畫、產學合作基礎/環境建構之補助計畫、學術研究計畫、委訓計畫及其他計畫等項。"
        //                                            ,"2.  政府部門資助計畫經費：係指學校承接計畫之經費來源為中央政府或地方政府，政府部門包含由行政院科技部所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農委會、科技部…等。"
        //                                            ,"3.  經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。"
        //                                            ,"八、學校承接計畫經費-企業部門資助："
        //                                            ,"1. 係指學校承接計畫之經費來源為企業部門，而企業部門包括國營與民營企業。"
        //                                            ,"2.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。"
        //                                            ,"九、其他單位資助："
        //                                            ,"1.係指學校承接計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"
        //                                            ,"2.經費：係指為每年3月統計學校前一年度承接其他部門資助之計畫經費。"
        //                                            ,"十、承接計畫總經費佔全校總經費比率：	係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】占【全校總經費】之比率。"
        //                                            ,"十一、專任教師每師平均承接計畫總經費： 係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】除以【全校專任教師數】。"
        //                                            ,"十一、專任教師每師平均承接計畫總經費： 係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】除以【全校專任教師數】。"
        //                                            ,"十二、資料來源： 資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校承接產學計畫經費表」、【教育部技職司技專校院校務資料庫】之「表14-1學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"
        //                                            ,"十三、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  { FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數","全校總經費(單位：元)", "學校承接計畫經費(單位：元)-小計", "學校承接計畫經費(單位：元)-政府部門資助"
                    , "學校承接計畫經費(單位：元)-企業部門資助", "學校承接計畫經費(單位：元)-其他單位資助","承接計畫總經費佔全校總經費比率(%)","專任教師每師平均承接計畫總經費(單位：元)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "TEACHER_COUNT", "TOTAL_FUNDS", "SUBTTOTAL", "GOVERNMENT", "ENTERPRISE", "OTHER", "FUNDS_RATIO", "TEACHER_AVG_TOTAL_FUNDS" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdIndustryCooperativeResearchProjectRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdIndustryCooperativeResearchProjectRatioParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdIndustryCooperativeResearchProjectRatioParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdIndustryCooperativeResearchProjectRatioViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x =>double.Parse( x.TOTAL_FUNDS.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Project",Total=m.Sum(x => double.Parse( x.SUBTTOTAL.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Ratio",Total=m.Sum(x => double.Parse( x.FUNDS_RATIO.ToString())) },
                        new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Avg",Total=m.Sum(x => double.Parse( x.TEACHER_AVG_TOTAL_FUNDS.ToString())) },
                }).ToList();
            SirdIndustryCooperativeResearchProjectRatioCardModel card = new SirdIndustryCooperativeResearchProjectRatioCardModel(sumList, objectId);
            card.ReportName = "學校承接各單位資助計畫經費";
            card.UnitOfMeasurement = "元";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "全校總經費", "元");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Project")), objectId, "學校承接計畫經費", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Ratio")), objectId, "承接計畫總經費佔全校總經費比率", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Avg")), objectId, "專任教師每師平均承接計畫總經費", "元");
            return card;
        }
    }
}