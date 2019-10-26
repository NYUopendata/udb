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
    public class UniversityAreaService : ServiceBase<UniversityAreaViewModel, SYS_B_UNIVERSITY_AREA, UniversityArea, SYS_B_UNIVERSITY_AREA_LOG>, IUniversityAreaService
    {
        public UniversityAreaService()
            : this(new UniversityArea(), new UniversityAreaLog())
        {
        }

        public UniversityAreaService(UniversityArea obj, UniversityAreaLog log)
            : base(obj, log)
        { }

        public override IResult Validation(UniversityAreaViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}