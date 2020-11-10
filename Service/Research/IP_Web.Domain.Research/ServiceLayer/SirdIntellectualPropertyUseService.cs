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
    public class SirdIntellectualPropertyUseService : ReadOnlyReportService<SirdIntellectualPropertyUseViewModel, OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW>, ISirdIntellectualPropertyUseService
    {
        public SirdIntellectualPropertyUseService(
            ISirdIntellectualPropertyUse sirdIntellectualPropertyUse
            , SirdIntellectualPropertyUseDefinitionCollection sirdIntellectualPropertyUseDefinitionCollection
            ) : base(sirdIntellectualPropertyUse, sirdIntellectualPropertyUseDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  { FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "須繳交科發基金之現金金額(單位：元)-科技部", "須繳交科發基金之現金金額(單位：元)-經濟部", "須繳交科發基金之現金金額(單位：元)-中研院","須繳交科發基金之現金金額(單位：元)-其他部會"
                    , "不須繳交科發基金之現金金額(單位：元)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Tech_Dollar", "Economic_Dollar", "Research_Total", "Other_Total", "Non_Total" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdIntellectualPropertyUseViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdIntellectualPropertyUseParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdIntellectualPropertyUseParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdIntellectualPropertyUseViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ShouldPay",Total=m.Sum(x => double.Parse((x.Tech_Dollar+x.Economic_Dollar +x.Research_Total + x.Other_Total).ToString()) )},
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "NoNeedToPay",Total=m.Sum(x => double.Parse(x.Non_Total.ToString())) },
                }).ToList();

            SirdIntellectualPropertyUseCardModel card = new SirdIntellectualPropertyUseCardModel(sumList, objectId);
            card.ReportName = "學校各種智慧財產權衍生運用總金額";
            card.UnitOfMeasurement = "元";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("ShouldPay")), objectId, "須繳交科發基金之金額", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("NoNeedToPay")), objectId, "不須繳交科發基金之金額", "元");
            return card;
        }
    }
}