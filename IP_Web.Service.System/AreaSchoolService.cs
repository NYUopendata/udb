using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class AreaSchoolService : ServiceBase<UniversityByAreaViewModel, OPENDATA_B_AREA_SCHOOL, AreaSchool>, IAreaSchoolService
    {
        public AreaSchoolService()
            : this(new AreaSchool())
        {
        }

        public AreaSchoolService(AreaSchool areaschool)
            : base(areaschool)
        { }

        public List<UniversityByAreaViewModel> GetAreaList()
        {
            ISysComboBoxListService AreaComboBox = new SysComboBoxListService();

            var Area = AreaComboBox.GetDataTypeList("CITY");

            List<UniversityByAreaViewModel> AreaList = Area.Select(x => new UniversityByAreaViewModel
            {
                CITY_ID = x.DATA_ID,
                CITY_NAME = x.DATA_NAME
            }).ToList();
            return AreaList;
        }

        public List<UniversityByAreaViewModel> GetUniversityListByCityId(string CityId)
        {
            List<UniversityByAreaViewModel> query = GetAll(x => x.ACTIVE.Equals("Y") && x.UNIVERSITY_STATE.Equals("Current"))
                .Where(x => x.CITY_ID.Equals(CityId)).OrderBy(x => x.UNIVERSITY_ID).ToList();
            return query;
        }

        public override IResult Validation(UniversityByAreaViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}