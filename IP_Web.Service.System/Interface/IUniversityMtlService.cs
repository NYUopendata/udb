using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System.Collections.Generic;

namespace IP_Web.Service.System.Interface
{
    public interface IUniversityMtlService : IService<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, IUniversityMtl>
    {
        List<UniversityMtlViewModel> GetCurrentUniversityList();

		List<UniversityMtlViewModel> GetUniversityList();

		List<UniversityMtlViewModel> GetPublicUniversityList();

        List<UniversityMtlViewModel> GetPrivateUniversityList();

		List<UniversityMtlViewModel> GetPrivateCurrentUniversityList();

		List<UniversityMtlViewModel> GetUniversityList(string KeyWord);
    }
}