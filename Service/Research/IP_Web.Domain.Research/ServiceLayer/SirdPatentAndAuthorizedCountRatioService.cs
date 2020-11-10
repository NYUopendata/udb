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
    public class SirdPatentAndAuthorizedCountRatioService : ReadOnlyReportService<SirdPatentAndAuthorizedCountRatioViewModel, OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW>, ISirdPatentAndAuthorizedCountRatioService
    {
        public SirdPatentAndAuthorizedCountRatioService(
            ISirdPatentAndAuthorizedCountRatio sirdPatentAndAuthorizedCountRatio
            , SirdPatentAndAuthorizedCountRatioDefinitionCollection sirdPatentAndAuthorizedCountRatioDefinitionCollection
            ) : base(sirdPatentAndAuthorizedCountRatio, sirdPatentAndAuthorizedCountRatioDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  { FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "中華民國有實體審查小計",  "中華民國有實體審查專利公告數",  "中華民國有實體審查新品種數", "美國專利公告數","其他國家有實體審查小計","其他國家有實體審查專利公告數","其他國家有實體審查新品種數", "已授權小計", "已授權專利公告數", "已授權新品種數"
                   };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Roc_Total", "Roc_Patent", "Roc_New_Item", "Us_Total", "Other_Total", "Other_Patent", "Other_New_Item", "Authorised_Total", "Authorised_Patent", "Authorised_New_Item", };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdPatentAndAuthorizedCountRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdPatentAndAuthorizedCountRatioParameterRequest parameters =
              ParameterTranslate.Deserialize<SirdPatentAndAuthorizedCountRatioParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdPatentAndAuthorizedCountRatioViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Roc",Total=m.Sum(x => x.Roc_Total) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "US",Total=m.Sum(x => x.Us_Total) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Other",Total=m.Sum(x => x.Other_Total) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Authorized",Total=m.Sum(x => x.Authorised_Total) },
                }).ToList();

            SirdPatentAndAuthorizedCountRatioCardModel card = new SirdPatentAndAuthorizedCountRatioCardModel(sumList, objectId);
            card.ReportName = "學校申請專利、新品種及授權件數";
            card.UnitOfMeasurement = "件數";
            card.IsFiscalYear = true;
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Roc")), objectId, "中華民國有實體審查", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("US")), objectId, "美國專利公告數", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Other")), objectId, "其他國家有實體審查", "件");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Authorized")), objectId, "已授權", "件");
            return card;
        }
    }
}