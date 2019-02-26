using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    internal interface IUniversityService : IService<UniversityViewModel, SYS_B_UNIVERSITY, IUniversity>, IServiceLog<UniversityViewModel, SYS_B_UNIVERSITY_LOG>
    {
    }
}