using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversityDropOutStudentService : ReadOnlyReportService<StatUniversityDropOutStudentViewModel, OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW>, IStatUniversityDropOutStudentService
    {
        public StatUniversityDropOutStudentService(
            IStatUniversityDropOutStudent statUniversityDropOutStudent
        , StatUniversityDropOutStudentDefinitionCollection statUniversityDropOutStudentDefinitionCollection
            ) : base(statUniversityDropOutStudent, statUniversityDropOutStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
                    ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別", "性別", "在學學生數"
                  , "退學人數小計"
                    ,"因學業成績退學人數","因操行成績退學人數","因志趣不合退學人數"
                    ,"因逾期未註冊退學人數","因休學逾期未復學退學人數","因懷孕退學人數"
                    ,"因育嬰退學人數","因病退學人數","因工作需求退學人數"
                    ,"因經濟困難退學人數","因生涯規劃退學人數"
                    ,"其他(不含死亡)退學人數" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = {"YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "HEIP_SYSTEM_NAME", "GENDER_NAME"
                        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
                         , "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT"
                         ,"D_19_COUNT","D_20_COUNT"
                         , "D_18_COUNT"};
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityDropOutStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatDropOutStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatDropOutStudentParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    AddCondition(x => parameters.Gender.Contains(x.GENDER_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenByDescending(x => x.GENDER_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}