using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StudbChineseDegreeDropOutStatusService : ReadOnlyReportService<StudbChineseDegreeDropOutStatusViewModel, OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW>
        , IStudbChineseDegreeDropOutStatusService
    {
        public StudbChineseDegreeDropOutStatusService(
            IStudbChineseDegreeDropOutStatus studbChineseDegreeDropOutStatus
        , StudbChineseDegreeDropOutStatusDefinitionCollection studbChineseDegreeDropOutStatusDefinitionCollection
            ) : base(studbChineseDegreeDropOutStatus, studbChineseDegreeDropOutStatusDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]{FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別(日間)"
                    , "該學年度至學期底總退學人數"
                    , "次學年度第1學期-原校在學", "次學年度第1學期-他校在學", "次學年度第1學期-未在學者"
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "SYSTEM_NAME"
                       ,"TOTAL_DROP_UP_BY_YEAR"
                       , "STUDY_IN_ORIGINAL_SCHOOL", "STUDY_IN_OTHER_SCHOOL","NOT_STUDY"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StudbChineseDegreeDropOutStatusViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StudbChineseDegreeDropOutStatusParameterRequest parameters = ParameterTranslate.Deserialize<StudbChineseDegreeDropOutStatusParameterRequest>(Parameter);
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
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.SYSTEM_ID.Equals(parameters.EduSystemId));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                   .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}