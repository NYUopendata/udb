using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class UniversityMtlService : ServiceBase<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, UniversityMtl, SBRD_UNIVERSITY_MTL_LOG>, IUniversityMtlService
    {
        public UniversityMtlService()
            : this(new UniversityMtl(), new UniversityMtlLog())
        {

        }
        public UniversityMtlService(UniversityMtl universityMtl, UniversityMtlLog universityMtllog)
            : base(universityMtl, universityMtllog)
        { }

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override IResult Validation(UniversityMtlViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}
