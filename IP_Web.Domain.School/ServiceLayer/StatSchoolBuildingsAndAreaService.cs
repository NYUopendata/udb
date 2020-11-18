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
    public class StatSchoolBuildingsAndAreaService : ReadOnlyReportService<StatSchoolBuildingsAndAreaViewModel, OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW>, IStatSchoolBuildingsAndAreaService
    {
        public StatSchoolBuildingsAndAreaService(
            IStatSchoolBuildingsAndArea statSchoolBuildingsAndArea
            , StatSchoolBuildingsAndAreaDefinitionCollection statSchoolBuildingsAndAreaDefinitionCollection
            ) : base(statSchoolBuildingsAndArea, statSchoolBuildingsAndAreaDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"縣市別"
                        ,"校舍總樓地板面積","校地面積總計"
                        ,"可使用校地小計","可使用校地校舍基地","可使用校地露天運動場地","可使用校地其他校地"
                        ,"無法使用校地"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,"CITY"
                        , "DORM_FLOOR_AREA", "SCHOOL_SPACE_AREA"
                        , "TOTAL_SCHOOL_SPACE", "DORM_SCHOOL_SPACE", "SPORT_SCHOOL_SPACE", "OTHER_SCHOOL_SPACE"
                        , "UNABLE_SCHOOL_SPACE"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatSchoolBuildingsAndAreaViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatSchoolBuildingsAndAreaParameterRequest parameters = ParameterTranslate.Deserialize<StatSchoolBuildingsAndAreaParameterRequest>(Parameter);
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
                if (parameters.County != null && parameters.County.Length > 0)
                    AddCondition(x => parameters.County.Contains(x.CITY_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatSchoolBuildingsAndAreaViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "TotalSpace",Total=m.Sum(x => double.Parse(x.SCHOOL_SPACE_AREA.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "FloorSpace",Total=m.Sum(x => double.Parse(x.DORM_FLOOR_AREA.ToString())) },
                }).ToList().OrderBy(p => p.Total);
            StatSchoolBuildingsAndAreaCardModel card = new StatSchoolBuildingsAndAreaCardModel(sumList, objectId);
            card.ReportName = "校舍及校地面積";
            card.UnitOfMeasurement = "平方公尺";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("FloorSpace")), objectId, "校舍總樓地板面積", "平方公尺");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("TotalSpace")), objectId, "校地面積", "平方公尺");
            return card;
        }
    }
}