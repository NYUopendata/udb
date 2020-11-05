using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Research.ServiceLayer.PageParameter;
using IP_Web.Domain.Research.ServiceLayer.ToruCard;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdIndustryCooperativeResearchProjectService : ReadOnlyReportService<SirdIndustryCooperativeResearchProjectViewModel, OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW>
        , ISirdIndustryCooperativeResearchProjectService
    {
        public SirdIndustryCooperativeResearchProjectService(
            ISirdIndustryCooperativeResearchProject sirdIndustryCooperativeResearchProject
            , SirdIndustryCooperativeResearchProjectDefinitionCollection sirdIndustryCooperativeResearchProjectDefinitionCollection
            ) : base(sirdIndustryCooperativeResearchProject, sirdIndustryCooperativeResearchProjectDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  { FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數", "學校承接產學合作計畫經費小計", "政府部門資助"
                    , "企業部門資助", "其他單位資助","專任教師每師平均承接產學合作計畫經費" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        private SirdIndustryCooperativeResearchProjectParameterRequest parameters;

        public override IEnumerable<SirdIndustryCooperativeResearchProjectViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.ACTIVE != "-");
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdIndustryCooperativeResearchProjectParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdIndustryCooperativeResearchProjectViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_10_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            SirdIndustryCooperativeResearchProjectCardModel card = new SirdIndustryCooperativeResearchProjectCardModel(sumList, objectId);
            card.ReportName = "產學合作計畫經費";
            card.UnitOfMeasurement = "元";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList, objectId, "專任教師每師平均承接產學合作計畫經費", "元");
            return card;
        }
    }
}