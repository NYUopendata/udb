using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatForeignStudentGroupByIdentityService : ReadOnlyReportService<StatForeignStudentGroupByIdentityViewModel, OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW>
        , IStatForeignStudentGroupByIdentityService
    {
        public StatForeignStudentGroupByIdentityService(
            IStatForeignStudentGroupByIdentity statForeignStudentGroupByIdentity
        , StatForeignStudentGroupByIdentityDefinitionCollection DefinitionCollection
            ) : base(statForeignStudentGroupByIdentity, DefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別(日間)"
                        , "國家(地區)別", "國家(地區)區域別"                       
                        , "境外學位生總人數(A)(A=B+C+D+E)小計", "境外學生總人數(A)(A=B+C+D+E)男", "境外學生總人數(A)(A=B+C+D+E)女"
                        , "外國學生(B)小計", "外國學生(B)男", "外國學生(B)女"
                        , "僑生(C)小計", "僑生(C)男", "僑生(C)女"
                        , "港澳生(D)小計", "港澳生(D)男", "港澳生(D)女"
                        , "大陸地區來臺學位生(E)小計", "大陸地區來臺學位生(E)男", "大陸地區來臺學位生(E)女"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "SYSTEM_NAME"
                        ,"NATION_CHT_NAME", "AREA_CHT_NAME"
                        , "TOTAL", "TOTAL_MALE", "TOTAL_FEMALE"
                        , "FOREIGN_TOTAL", "FOREIGN_MALE", "FOREIGN_FEMALE"
                        , "OVERSEA_TOTAL", "OVERSEA_MALE", "OVERSEA_FEMALE"
                        , "HK_TOTAL", "HK_MALE", "HK_FEMALE"
                        ,"CHINA_TOTAL","CHINA_MALE","CHINA_FEMALE"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatForeignStudentGroupByIdentityViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatForeignStudentGroupByIdentityParameterRequest parameters = ParameterTranslate.Deserialize<StatForeignStudentGroupByIdentityParameterRequest>(Parameter);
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
                    AddCondition(x => x.SYSTEM_ID.Equals(parameters.EduSystemId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}