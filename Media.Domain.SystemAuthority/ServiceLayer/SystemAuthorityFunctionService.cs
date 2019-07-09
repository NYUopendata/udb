using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.OpenData;
using System.Collections.Generic;
using System.Linq;
using Media.Domain.SystemAuthority.ServiceLayer.ViewModel;
using Media.Domain.SystemAuthority.ServiceLayer.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;

namespace Media.Domain.SystemAuthority
{
    public class SystemAuthorityFunctionService : ReadOnlyReportBaseService<SystemAuthorityFunctionViewModel, B_Function_Data>, ISystemAuthorityFunctionService
	{
        public SystemAuthorityFunctionService() : base(new SystemAuthorityFunction())
        {
        }

        public override IEnumerable<SystemAuthorityFunctionViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
          
            //if (!string.IsNullOrEmpty(Parameter))
            //{
            //    MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest parameters
            //        = ParameterTranslate.Deserialize<MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest>(Parameter);
            //    if (parameters.Year != null && parameters.Year.Length > 0)
            //        AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
            //    if (parameters.BuildType != null && parameters.BuildType.Length > 0)
            //        AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
            //    if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
            //        AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
            //    if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
            //        AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
            //    if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
            //        AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            //}
            //_FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }
    }
}