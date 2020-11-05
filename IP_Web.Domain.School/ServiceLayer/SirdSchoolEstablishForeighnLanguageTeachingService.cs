using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdSchoolEstablishForeighnLanguageTeachingService : ReadOnlyReportService<SirdSchoolEstablishForeighnLanguageTeachingViewModel, OPENDATA_U_SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_TEACHING_STASTIC_VIEW>, ISirdSchoolEstablishForeighnLanguageTeachingService
    {
        public SirdSchoolEstablishForeighnLanguageTeachingService(
            ISirdSchoolEstablishForeighnLanguageTeaching sirdSchoolEstablishForeighnLanguageTeaching
        , SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection DefinitionCollection
            ) : base(sirdSchoolEstablishForeighnLanguageTeaching, DefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]   {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
             , "單位代碼", "單位名稱", "學制班別", "授課語言"
               , "修習全外語院、系所、學位學程之學生人數-本國學生數-小計", "修習全外語院、系所、學位學程之學生人數-本國學生數-男" , "修習全外語院、系所、學位學程之學生人數-本國學生數-女"
                  , "修習全外語院、系所、學位學程之學生人數-境外學生數-小計", "修習全外語院、系所、學位學程之學生人數-境外學生數-男" , "修習全外語院、系所、學位學程之學生人數-境外學生數-女"
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    ,"ISCED_ID", "ISCED_NAME", "SYSTEM_NAME", "TEACHING_LANGUAGE"
                    , "DOMESTIC_STUDENT_COUNT", "DOMESTIC_STUDENT_MALE_COUNT","DOMESTIC_STUDENT_FEMALE_COUNT"
                    , "FOREIGN_STUDENT_COUNT", "FOREIGN_STUDENT_MALE_COUNT","FOREIGN_STUDENT_FEMALE_COUNT"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdSchoolEstablishForeighnLanguageTeachingViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSchoolEstablishForeighnLanguageTeachingParameterRequest parameters = ParameterTranslate.Deserialize<SirdSchoolEstablishForeighnLanguageTeachingParameterRequest>(Parameter);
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
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdSchoolEstablishForeighnLanguageTeachingViewModel> source, string objectId)
        {
            throw new System.NotImplementedException();
        }
    }
}