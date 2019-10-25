using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;

using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversitySuspendStudentService : ReadOnlyReportService<StatUniversitySuspendStudentViewModel, OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW>, IStatUniversitySuspendStudentService
    {
        public StatUniversitySuspendStudentService(
            IStatUniversitySuspendStudent statUniversitySuspendStudent
        , StatUniversitySuspendStudentDefinitionCollection statUniversitySuspendStudentDefinitionCollection
            ) : base(statUniversitySuspendStudent, statUniversitySuspendStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]{FormName,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別", "性別"
                    , "在學學生數","學期內新辦理休學人數小計","因病學期內新辦理休學人數","因經濟困難學期內新辦理休學人數"
                    ,"因學業成績學期內新辦理休學人數" ,"因志趣不合學期內新辦理休學人數","因工作需求學期內新辦理休學人數"
                    ,"因懷孕學期內新辦理休學人數","因育嬰學期內新辦理休學人數"
                    ,"因兵役學期內新辦理休學人數","因出國學期內新辦理休學人數","因論文學期內新辦理休學人數","因適應不良學期內新辦理休學人數","因家人傷病學期內新辦理休學人數","因考試訓練學期內新辦理休學人數"
                    ,"其他學期內新辦理休學人數"
                ,"至學期底總休學人數小計","因病至學期底總休學人數","因經濟困難至學期底總休學人數"
                ,"因學業成績至學期底總休學人數","因志趣不合至學期底總休學人數","因工作需求至學期底總休學人數"
                ,"因懷孕至學期底總休學人數","因育嬰至學期底總休學人數"
                ,"因兵役至學期底總休學人數","因出國至學期底總休學人數","因論文至學期底總休學人數","因適應不良至學期底總休學人數","因家人傷病至學期底總休學人數","因考試訓練至學期底總休學人數"
                ,"其他至學期底總休學人數"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = {  "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                       , "HEIP_SYSTEM_NAME", "GENDER_NAME"
                        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
                          , "D_13_COUNT", "D_14_COUNT", "D_15_COUNT"
                          ,"D_26_COUNT","D_27_COUNT","D_28_COUNT","D_29_COUNT","D_30_COUNT","D_31_COUNT"
                          , "D_16_COUNT"
                          , "D_17_COUNT", "D_18_COUNT", "D_19_COUNT", "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT"
                          ,"D_32_COUNT","D_33_COUNT","D_34_COUNT","D_35_COUNT","D_36_COUNT","D_37_COUNT"
                          , "D_25_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversitySuspendStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversitySuspendStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversitySuspendStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    AddCondition(x => parameters.Gender.Contains(x.GENDER_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenByDescending(x => x.GENDER_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}