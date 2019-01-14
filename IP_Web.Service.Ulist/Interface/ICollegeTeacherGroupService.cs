using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface ICollegeTeacherGroupService : IService<CollegeTeacherGroupViewModel, SYS_B_COL_TEA, ICollegeTeacherGroup>, IServiceLog<CollegeTeacherGroupViewModel, SYS_B_COL_TEA_LOG>
    {
    }
}