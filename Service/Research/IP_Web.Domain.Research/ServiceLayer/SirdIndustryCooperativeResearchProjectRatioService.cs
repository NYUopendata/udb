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
using IP_Web.Service.ReportBase.Interface;
using System;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Research.ServiceLayer
{
    public class SirdIndustryCooperativeResearchProjectRatioService : ReadOnlyReportService<SirdIndustryCooperativeResearchProjectRatioViewModel, OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW>
        , ISirdIndustryCooperativeResearchProjectRatioService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdIndustryCooperativeResearchProjectRatioViewModel> _currentStateSpecification;
        public SirdIndustryCooperativeResearchProjectRatioService(
            ISirdIndustryCooperativeResearchProjectRatio sirdIndustryCooperativeResearchProjectRatio
             , IReportDisplayFormService reportDisplayFormService
            , SirdIndustryCooperativeResearchProjectRatioDefinitionCollection sirdIndustryCooperativeResearchProjectRatioDefinitionCollection
            ) : base(sirdIndustryCooperativeResearchProjectRatio, sirdIndustryCooperativeResearchProjectRatioDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdIndustryCooperativeResearchProjectRatioViewModel>();
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_HEADER).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_HEADER).ToList();

            reportDisplayFormList.Insert(0, FormName);
            return reportDisplayFormList.ToArray();
        }
        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_COLUMN).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_COLUMN).ToList();

            return reportDisplayFormList.ToArray();
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override string MoneyUnit => "(單位：元)";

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
                .Where(_currentStateSpecification.IsSatisfiedBy)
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
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Ratio")), objectId, "承接計畫總經費佔全校總經費比率", "%");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Avg")), objectId, "專任教師每師平均承接計畫總經費", "元");
            return card;
        }
    }
}