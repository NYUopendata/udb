using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdGraudatedMasterAndDoctorateThesisService : ReadOnlyReportService<SirdGraudatedMasterAndDoctorateThesisViewModel, OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW>
        , ISirdGraudatedMasterAndDoctorateThesisService
    {
        public SirdGraudatedMasterAndDoctorateThesisService(
            ISirdGraudatedMasterAndDoctorateThesis sirdGraudatedMasterAndDoctorateThesis
        , SirdGraudatedMasterAndDoctorateThesisDefinitionCollection sirdGraudatedMasterAndDoctorateThesisDefinitionCollection
            ) : base(sirdGraudatedMasterAndDoctorateThesis, sirdGraudatedMasterAndDoctorateThesisDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  {FormName, "學年度", "設立別", "學校類別", "學校名稱", "學院名稱", "系所名稱", "學制班別", "學籍分組",
                "畢業總人數", "課程必修或畢業條件", "自主修讀", "無修讀",  "修習比率", "公開件數", "延後公開件數", "不公開件數", "延後及不公開比率",
                "符合各學位考試委員職級之教師或院士", "有博士學位且學術有成就", "屬稀少或特殊性考試委員", "遴聘稀少或特殊條件之考試委員人次比率"
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_NAME", "COLLEGE_NAME", "DEPARTMENT_NAME", "EDU_SYSTEM_NAME", "GROUPING",
                "GRAUDATED_COUNT", "COMPULSORY_COUNT", "ELECTIVE_COUNT", "NONE_STUDY_COUNT", "STUDY_RATE", "OPEN_COUNT", "DELAY_COUNT", "HIDE_COUNT",
                "DELAY_AND_HIDE_RATE", "MEET_RANK_COUNT", "DOCTOR_COUNT", "SPECIAL_COUNT", "SPECIAL_RATE"};
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdGraudatedMasterAndDoctorateThesisViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdGraudatedMasterAndDoctorateThesisParameterRequest parameters = ParameterTranslate.Deserialize<SirdGraudatedMasterAndDoctorateThesisParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0 )
                    AddCondition(x => parameters.EduSystem.Contains(x.EDU_SYSTEM_ID));
                if (!string.IsNullOrEmpty(parameters.CollegeName))
                    AddCondition(x => x.COLLEGE_NAME.Contains(parameters.CollegeName));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.DEPARTMENT_NAME.Contains(parameters.DepartmentName));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }
    }
}