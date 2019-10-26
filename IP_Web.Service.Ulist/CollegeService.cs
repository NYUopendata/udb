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
    public class CollegeService : ServiceBase<CollegeViewModel, SYS_B_COLLEGE, College, SYS_B_COLLEGE_LOG>, ICollegeService
    {
        public CollegeService()
            : this(new College(), new CollegeLog())
        {
        }

        public CollegeService(College obj, CollegeLog log)
            : base(obj, log)
        { }

        public override IResult Validation(CollegeViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}