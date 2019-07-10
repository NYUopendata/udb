using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using System.Collections.Generic;
using System.Linq;
using MediaLiteracyBackend.DataAccess.MLEN.Record;
using Media.Domain.SystemLog.ServiceLayer.ViewModel;
using Media.Domain.SystemLog.MLEN;
using Media.Domain.SystemLog.ServiceLayer.PageParameter;
using Media.Domain.SystemLog.ServiceLayer.Interface;

namespace Media.Domain.SystemLog.ServiceLayer
{
    public class SystemLogErrorMessageService : ReadOnlyReportBaseService<SystemLogErrorMessageViewModel, S_Log_Error>, ISystemLogErrorMessageService
	{
        public SystemLogErrorMessageService() : base(new SystemLogErrorMessage())
        {
        }

		//public override IEnumerable<SystemLogErrorMessageViewModel> GetAll()
		//{
		//	var resultTable = (from s in GetAll()
							   
		//					   select s).ToList();
		//	return resultTable;
		//}

		public override IEnumerable<SystemLogErrorMessageViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
			//        if (!string.IsNullOrEmpty(Parameter))
			//        {
			//SystemLogErrorMessageParameterRequest parameters
			//                = ParameterTranslate.Deserialize<SystemLogErrorMessageParameterRequest>(Parameter);
			//            if (parameters.Year != null && parameters.Year.Length > 0)
			//                AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
			//            if (parameters.BuildType != null && parameters.BuildType.Length > 0)
			//                AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
			//            if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
			//                AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
			//            if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
			//                AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
			//            if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
			//                AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
			//        }
			//        _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
			_FilterResult = GetAll().ToList();

			return _FilterResult;
        }

	
	}
}