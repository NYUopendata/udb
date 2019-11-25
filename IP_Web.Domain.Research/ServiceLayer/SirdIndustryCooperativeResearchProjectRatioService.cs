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
    public class SirdIndustryCooperativeResearchProjectRatioService : ReadOnlyReportService<SirdIndustryCooperativeResearchProjectRatioViewModel, OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW>
        , ISirdIndustryCooperativeResearchProjectRatioService
    {
        public SirdIndustryCooperativeResearchProjectRatioService(
            ISirdIndustryCooperativeResearchProjectRatio sirdIndustryCooperativeResearchProjectRatio
            , SirdIndustryCooperativeResearchProjectRatioDefinitionCollection sirdIndustryCooperativeResearchProjectRatioDefinitionCollection
            ) : base(sirdIndustryCooperativeResearchProjectRatio, sirdIndustryCooperativeResearchProjectRatioDefinitionCollection)
        {
        }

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
            card.IsFiscalYear = true;
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "全校總經費", "元");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Project")), objectId, "學校承接計畫經費", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Ratio")), objectId, "承接計畫總經費佔全校總經費比率", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Avg")), objectId, "專任教師每師平均承接計畫總經費", "元");
            return card;
        }
    }
}