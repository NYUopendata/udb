using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IUniversityAreaService : IService<UniversityAreaViewModel, SYS_B_UNIVERSITY_AREA, IUniversityArea>, IServiceLog<UniversityAreaViewModel, SYS_B_UNIVERSITY_AREA_LOG>
    {
    }
}