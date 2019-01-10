using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface IUniversitybyEduSystemService : IService<UniversitybyEduSystemViewModel, OPENDATA_B_EDU_SCHOOL, IUniversitybyEduSystem>
    {
        List<UniversitybyEduSystemViewModel> GetUniversitybyEduSystemList();

        List<UniversitybyEduSystemViewModel> GetUniversitybyEduSystemList(string HEIP_SYSTEM_ID);
    }
}