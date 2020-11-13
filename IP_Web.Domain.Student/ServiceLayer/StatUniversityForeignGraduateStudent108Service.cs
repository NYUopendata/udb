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
    public class StatUniversityForeignGraduateStudent108Service : ReadOnlyReportService<StatUniversityForeignGraduateStudentViewModel, OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW>
        , IStatUniversityForeignGraduateStudent108Service
    {
        public StatUniversityForeignGraduateStudent108Service(
            IStatUniversityForeignGraduateStudent108 statUniversityForeignGraduateStudent
        , StatUniversityForeignGraduateStudent108DefinitionCollection statUniversityForeignGraduateStudentDefinitionCollection
            ) : base(statUniversityForeignGraduateStudent, statUniversityForeignGraduateStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
                  ,"國家(地區)別(108.12新增)","國家(地區)區域別(108.12新增)"
                        , "畢業境外生總人數小計", "畢業境外生總人數男", "畢業境外生總人數女"
                        , "畢業外國學生小計", "畢業外國學生男", "畢業外國學生女"
                        , "畢業僑生小計", "畢業僑生男", "畢業僑生女"
                        , "畢業港澳生小計", "畢業港澳生男", "畢業港澳生女"
                        , "畢業大陸地區來臺學位生小計", "畢業大陸地區來臺學位生男", "畢業大陸地區來臺學位生女"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                          ,"NATION_CHT_NAME","AREA_CHT_NAME"
                    ,"D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        , "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                        , "D_14_COUNT", "D_15_COUNT", "D_16_COUNT"
                        , "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityForeignGraduateStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityForeignGraduateStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityForeignGraduateStudentParameterRequest>(Parameter);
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
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}