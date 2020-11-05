using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StudbUniversityStudentSchoolAttendanceRateService : ReadOnlyReportService<StudbUniversityStudentSchoolAttendanceRateViewModel, OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW>
        , IStudbUniversityStudentSchoolAttendanceRateService
    {
        public StudbUniversityStudentSchoolAttendanceRateService(
           IStudbUniversityStudentSchoolAttendanceRate studbUniversityStudentSchoolAttendanceRate
      , StudbUniversityStudentSchoolAttendanceRateDefinitionCollection studbUniversityStudentSchoolAttendanceRateDefinitionCollection
            ) : base(studbUniversityStudentSchoolAttendanceRate, studbUniversityStudentSchoolAttendanceRateDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]{FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
                    , "前一學年度錄取1年級在學學生人數(A)"  , "當學年度2年級在學學生數(B)", "前一學年度學生就學穩定率(%)(C)(C=B/A)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                       ,"D_5_COUNT" , "D_6_COUNT", "D_7_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StudbUniversityStudentSchoolAttendanceRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StudbUniversityStudentSchoolAttendanceRateParameterRequest parameters = ParameterTranslate.Deserialize<StudbUniversityStudentSchoolAttendanceRateParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                   .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StudbUniversityStudentSchoolAttendanceRateViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.HEIP_SYSTEM_NAME }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ItemType = m.Key.HEIP_SYSTEM_NAME,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_7_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            StudbUniversityStudentSchoolAttendanceRateCardModel card = new StudbUniversityStudentSchoolAttendanceRateCardModel(sumList, objectId);
            card.ReportName = "學士班以下就學穩定率";
            card.UnitOfMeasurement = "%";
            string[] eduSystemList = { "二專(日間)", "二專(進修)", "五專", "學士班(日間)", "學士班(進修)" };
            foreach (var eduSystem in eduSystemList)
            {
                if(sumList.Any(x=>x.ItemType.Equals(eduSystem)))
                    card.AddSampleData(sumList.Where(x => x.ItemType.Contains(eduSystem)), objectId, eduSystem, "%");
            }
            return card;
        }
    }
}