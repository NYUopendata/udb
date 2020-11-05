using IP_Web.DataAccess.Heip;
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
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdRegularTeacherSurveyProjectFundsService : ReadOnlyReportService<SirdRegularTeacherSurveyProjectFundsViewModel, OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW>
        , ISirdRegularTeacherSurveyProjectFundsService
    {
        public SirdRegularTeacherSurveyProjectFundsService(
            ISirdRegularTeacherSurveyProjectFunds sirdRegularTeacherSurveyProjectFunds
            , SirdRegularTeacherSurveyProjectFundsDefinitionCollection sirdRegularTeacherSurveyProjectFundsDefinitionCollection
            ) : base(sirdRegularTeacherSurveyProjectFunds, sirdRegularTeacherSurveyProjectFundsDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  { FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數", "學校承接「學術研究」計畫經費(單位：元)-小計", "學校承接「學術研究」計畫經費(單位：元)-政府部門資助"
                    , "學校承接「學術研究」計畫經費(單位：元)-企業部門資助", "學校承接「學術研究」計畫經費(單位：元)-其他單位資助","學校承接「學術研究」計畫經費(單位：元)-學校自籌經費","專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費(單位：元)","專任教師每師平均-承接學校自籌補助學術研究計畫經費(單位：元)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Teacher_Count", "Detials_Total", "Gov_Total", "Ent_Total", "Other_Total", "Sch_Dollar", "Geo_Each_Teacher", "S_Each_Teacher" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdRegularTeacherSurveyProjectFundsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRegularTeacherSurveyProjectFundsParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdRegularTeacherSurveyProjectFundsParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdRegularTeacherSurveyProjectFundsViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Geo",Total=m.Sum(x => double.Parse((x.Geo_Each_Teacher).ToString()) )},
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Self",Total=m.Sum(x => double.Parse((x.S_Each_Teacher).ToString()) )},
            }).ToList().OrderBy(p => p.Total);
            SirdRegularTeacherSurveyProjectFundsCardModel card = new SirdRegularTeacherSurveyProjectFundsCardModel(sumList, objectId);
            card.ReportName = "專任教師獲資助學術研究計畫經費";
            card.UnitOfMeasurement = "元";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Geo")), objectId, "每師承接政府、企業及其他部門資助學術研究計畫經費", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Self")), objectId, "每師承接學校自籌補助學術研究計畫經費", "元");
            return card;
        }
    }
}