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
    public class DepartmentService : ServiceBase<DepartmentViewModel, SYS_B_DEPARTMENT, Department, SYS_B_DEPARTMENT_LOG>, IDepartmentService
    {
        public DepartmentService()
            : this(new Department(), new DepartmentLog())
        {
        }

        public DepartmentService(Department obj, DepartmentLog log)
            : base(obj, log)
        { }

        public override IResult Validation(DepartmentViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}