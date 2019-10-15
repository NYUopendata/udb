using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdTuitionTollCollegeService : ReadOnlyReportService<SirdTuitionTollCollegeViewModel, OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW>, ISirdTuitionTollCollegeService
    {
        public SirdTuitionTollCollegeService(
            ISirdTuitionTollCollege sirdTuitionTollCollege
            , SirdTuitionTollCollegeDefinitionCollection sirdTuitionTollCollegeDefinitionCollection
            ) : base(sirdTuitionTollCollege, sirdTuitionTollCollegeDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items = {" "
        //                                            , "統計說明"
        //                                            , "一、學年度：係指【學年度】為篩選條件。"
        //                                            , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                            , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "四、學校名稱：係指【學校校名】。"
        //                                            , "五、日間學制學士班："
        //                                            ,"1.  日間【學士班】，包括大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                            ,"2.  本表資料僅呈現學校【醫學系、牙醫學系、醫學院、工學院、理農學院、商學院、文法學院以及其他】等分類之學雜費收費基準。"
        //                                            , "六、日間學制副學士："
        //                                            ,"1.  日間【副學士】，包括日間二專、五專等學制班別。"
        //                                            ,"2.  本表資料僅呈現學校【工業類、商管類、醫護類、其他】等分類之學雜費收費基準。"
        //                                            ,"七、資料來源：資料由【教育部高教司】、【教育部技職司】提供，以每年10月15日為統計基準日。"
        //                                            ,"八、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"日間學制學士班學雜費收費基準(單位：元)-醫學系"
                        ,"日間學制學士班學雜費收費基準(單位：元)-牙醫學系"
                        ,"日間學制學士班學雜費收費基準(單位：元)-醫學院"
                        ,"日間學制學士班學雜費收費基準(單位：元)-工學院"
                        ,"日間學制學士班學雜費收費基準(單位：元)-理農學院"
                        ,"日間學制學士班學雜費收費基準(單位：元)-商學院"
                        ,"日間學制學士班學雜費收費基準(單位：元)-文法學院"
                        ,"日間學制學士班學雜費收費基準(單位：元)-其他"
                        ,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-工業類"
                        ,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-商管類"
                        ,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-醫護類"
                        ,"日間學制副學士學雜費收費基準(五專後2年、二專)(單位：元)-其他"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdTuitionTollCollegeViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdTuitionTollCollegeParameterRequest parameters = ParameterTranslate.Deserialize<SirdTuitionTollCollegeParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdTuitionTollCollegeViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                //Total = m.Sum(x => m.FirstOrDefault().D_5_COUNT)
                //card.MiscellaneousCharge = FilterCard.FirstOrDefault().D_6_COUNT;
            }).ToList().OrderBy(p => p.Total);

            SirdTuitionTollCollegeCardModel card = new SirdTuitionTollCollegeCardModel(sumList, objectId);
            card.ReportName = "日間學士班以下學費、雜費收費基準";
            card.UnitOfMeasurement = "";
            return card;
        }
    }
}