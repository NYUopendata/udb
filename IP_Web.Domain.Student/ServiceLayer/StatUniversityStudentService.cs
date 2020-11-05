using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversityStudentService : ReadOnlyReportService<StatUniversityStudentViewModel, OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW>, IStatUniversityStudentService
    {
        public StatUniversityStudentService(
            IStatUniversityStudent statUniversityStudent
        , StatUniversityStudentDefinitionCollection statUniversityStudentDefinitionCollection
            ) : base(statUniversityStudent, statUniversityStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
            , "在學學生數小計", "在學學生數男", "在學學生數女" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityStudentParameterRequest>(Parameter);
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
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));

                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatUniversityStudentViewModel> source, string objectId)
        {
            var sumList = source
                          .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                          .SelectMany(m => new List<OpenDataSampleData>()
                          {
                                                  new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.D_6_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Male",Total=m.Sum(x => x.D_7_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Female",Total=m.Sum(x => x.D_8_COUNT) },
                          })
                          .ToList().OrderBy(p => p.Total);

            StatStudentCardModel card = new StatStudentCardModel(sumList, objectId);
            card.ReportName = "在學學生數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "總計", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Male")), objectId, "男生", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Female")), objectId, "女生", "人");
            //string[] eduSystemList = sumList.Select(x => x.ItemType).Distinct().ToArray();
            //foreach (string eduSystem in eduSystemList)
            //{
            //    card.AddSampleData(sumList.Where(x => x.ItemType.Equals(eduSystem)), objectId, eduSystem, "人");
            //}

            return card;
        }
    }
}