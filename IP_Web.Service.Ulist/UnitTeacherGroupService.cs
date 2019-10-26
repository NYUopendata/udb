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
    public class UnitTeacherGroupService : ServiceBase<UnitTeacherGroupViewModel, SYS_B_UNI_TEA, UnitTeacherGroup, SYS_B_UNI_TEA_LOG>, IUnitTeacherGroupService
    {
        public UnitTeacherGroupService()
            : this(new UnitTeacherGroup(), new UnitTeacherGroupLog())
        {
        }

        public UnitTeacherGroupService(UnitTeacherGroup obj, UnitTeacherGroupLog log)
            : base(obj, log)
        { }

        public override IResult Validation(UnitTeacherGroupViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}