using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdAssistancesForStudentService : ReadOnlyReportService<SirdAssistancesForStudentViewModel, OPENDATA_U_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW>, ISirdAssistancesForStudentService
    {
        public SirdAssistancesForStudentService(
            ISirdAssistancesForStudent sirdAssistancesForStudent
            , SirdAssistancesForStudentDefinitionCollection sirdAssistancesForStudentDefinitionCollection
            ) : base(sirdAssistancesForStudent, sirdAssistancesForStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
                        ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        , "在學學生數-小計"
                        , "在學學生數-男"
                        , "在學學生數-女"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-小計"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-男"
                        , "獲弱勢學生助學計畫補助之受惠學生人數-女"
                        , "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率(‰)"
                     };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "TOTAL", "MALE", "FEMALE"
                    , "VULNERABLE_TOTAL", "VULNERABLE_MALE", "VULNERABLE_FEMALE"
                    , "VULNERABLE_FINANCIAL_AD_RATE" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdAssistancesForStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdAssistancesForStudentViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "beneficiary",Total=m.Sum(x => x.VULNERABLE_TOTAL) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Ratio",Total=m.Sum(x => double.Parse(x.VULNERABLE_FINANCIAL_AD_RATE.ToString())) },
                }).ToList();
            SirdAssistancesForStudentCardModel card = new SirdAssistancesForStudentCardModel(sumList, objectId);
            card.ReportName = "獲弱勢學生助學計畫補助之受惠學生人數比率";
            card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("beneficiary")), objectId, "受惠人數", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Ratio")), objectId, "每千名學生獲弱勢學生助學計畫補助之受惠學生人數比率", "‰");
            return card;
        }
    }
}