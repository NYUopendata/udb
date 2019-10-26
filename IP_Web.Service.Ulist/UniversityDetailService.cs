using IP_Web.DataAccess.IP;
using IP_Web.Domain;
using IP_Web.Service.Ulist.Interface;
using IP_Web.Service.Ulist.ViewModel;
using System.Linq;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.Ulist
{
    public class UniversityDetailService : ServiceBase<UniversityDetailViewModel, SYS_B_UNIVERSITY_DETAIL, UniversityDetail, SYS_B_UNIVERSITY_DETAIL_LOG>, IUniversityDetailService
    {
        public UniversityDetailService()
            : this(new UniversityDetail(), new UniversityDetailLog())
        {
        }

        public UniversityDetailService(UniversityDetail rptgroup, UniversityDetailLog log) : base(rptgroup, log)
        { }

        public override IResult Validation(UniversityDetailViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}