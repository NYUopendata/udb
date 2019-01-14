using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface ICollegeGroupService : IService<CollegeGroupViewModel, SYS_B_COLLEGE_GROUP, ICollegeGroup>, IServiceLog<CollegeGroupViewModel, SYS_B_COLLEGE_GROUP_LOG>
    {
    }
}