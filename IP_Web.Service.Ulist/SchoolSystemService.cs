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
    public class SchoolSystemService : ServiceBase<SchoolSystemViewModel, SYS_B_DEP_DET, SchoolSystem, SYS_B_DEP_DET_LOG>, ISchoolSystemService
    {
        public SchoolSystemService()
            : this(new SchoolSystem(), new SchoolSystemLog())
        {
        }

        public SchoolSystemService(SchoolSystem obj, SchoolSystemLog log)
            : base(obj, log)
        { }

        public override IResult Validation(SchoolSystemViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}