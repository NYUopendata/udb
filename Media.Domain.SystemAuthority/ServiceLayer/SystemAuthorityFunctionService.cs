using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.OpenData;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SystemAuthorityFunctionService : ReadOnlyReportBaseService<SystemAuthorityFunctionViewModel, OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW>, ISystemAuthorityFunctionService
	{
        public SystemAuthorityFunctionService() : base(new SystemAuthorityFunction())
        {
        }

        public override IEnumerable<SystemAuthorityFunctionViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest parameters
                    = ParameterTranslate.Deserialize<MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest>(Parameter);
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
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }
    }
}