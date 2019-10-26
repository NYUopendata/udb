using IP_Web.DataAccess.IP;
using IP_Web.Domain;
using IP_Web.Service.Ulist.Interface;
using IP_Web.Service.Ulist.ViewModel;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.Ulist
{
    public class CollegeGroupService : ServiceBase<CollegeGroupViewModel, SYS_B_COLLEGE_GROUP, CollegeGroup, SYS_B_COLLEGE_GROUP_LOG>, ICollegeGroupService
    {
        public CollegeGroupService()
            : this(new CollegeGroup(), new CollegeGroupLog())
        {
        }

        public CollegeGroupService(CollegeGroup obj, CollegeGroupLog log)
            : base(obj, log)
        { }

        public override IResult Validation(CollegeGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}