using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface ICollegeService : IService<CollegeViewModel, SYS_B_COLLEGE, ICollege>, IServiceLog<CollegeViewModel, SYS_B_COLLEGE_LOG>
    {
    }
}