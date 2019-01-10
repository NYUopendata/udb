using IP_Web.Damain.Service.Interface;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface IUniversitybyISCEDService : IService<UniversitybyISCEDViewModel, OPENDATA_B_CLASS_SCHOOL, IUniversitybyISCED>
    {
        List<UniversitybyISCEDViewModel> GetUniversitybyISCEDList(string ISCED_ID);
    }
}