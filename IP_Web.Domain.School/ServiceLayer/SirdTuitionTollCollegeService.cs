using IP_Web.DataAccess.Heip;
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
using Infrastructure.Helper.PageParameter;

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

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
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
            card.ReportName = "日間學士班以下學費、雜費收費基準-以「學院」統計";
            card.UnitOfMeasurement = "";
            return card;
        }
    }
}