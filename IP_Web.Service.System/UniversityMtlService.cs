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

        public List<UniversityMtlViewModel> GetPrivateUniversityList()
        {
            return GetUniversityList().Where(x => x.BUILD_TYPE.Equals("Private")).ToList();
        }

        public List<UniversityMtlViewModel> GetPublicUniversityList()
        {
            return GetUniversityList().Where(x => x.BUILD_TYPE.Equals("Public")).ToList();
        }

        public List<UniversityMtlViewModel> GetUniversityList()
        {
            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            var query = GetAll(x => x.ACTIVE.Equals("Y") && x.UNIVERSITY_STATE.Equals("Current") && allowedUniversityType.Contains(x.UNIVERSITY_TYPE))
                .OrderBy(x => x.STAT_UNIVERSITY_ID);
            return query.ToList();
        }

        public override IResult Validation(UniversityMtlViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}