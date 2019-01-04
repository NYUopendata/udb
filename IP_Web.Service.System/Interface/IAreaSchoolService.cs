using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface IAreaSchoolService : IService<UniversityByAreaViewModel, OPENDATA_B_AREA_SCHOOL, IAreaSchool>
    {      
        List<UniversityByAreaViewModel> GetAreaList();

		List<UniversityByAreaViewModel> GetUniversityListByCityId(string CityId);

	}
}