using IP_Web.DataAccess.IP;
using IP_Web.Domain;
using IP_Web.Service.Ulist.Interface;
using IP_Web.Service.Ulist.ViewModel;
using System.Linq;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace IP_Web.Service.Ulist
{
    public class CollegeTeacherGroupService : ServiceBase<CollegeTeacherGroupViewModel, SYS_B_COL_TEA, CollegeTeacherGroup, SYS_B_COL_TEA_LOG>, ICollegeTeacherGroupService
    {
        public CollegeTeacherGroupService()
            : this(new CollegeTeacherGroup(), new CollegeTeacherGroupLog())
        {
        }

        public CollegeTeacherGroupService(CollegeTeacherGroup obj, CollegeTeacherGroupLog log)
            : base(obj, log)
        { }

        public override IResult Validation(CollegeTeacherGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}