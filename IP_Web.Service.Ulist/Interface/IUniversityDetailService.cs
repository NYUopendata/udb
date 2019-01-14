using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Ulist.ViewModel;

namespace IP_Web.Service.Ulist.Interface
{
    public interface IUniversityDetailService : IService<UniversityDetailViewModel, SYS_B_UNIVERSITY_DETAIL, IUniversityDetail>, IServiceLog<UniversityDetailViewModel, SYS_B_UNIVERSITY_DETAIL_LOG>
    {
    }
}