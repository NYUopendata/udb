using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class AreaSchoolService : ServiceBase<AreaSchoolViewModel, OPENDATA_B_AREA_SCHOOL, AreaSchool>, IAreaSchoolService
	{
        public AreaSchoolService()
            : this(new AreaSchool())
        {
        }

        public AreaSchoolService(AreaSchool areaschool)
            : base(areaschool)
        { }

		public List<AreaSchoolViewModel> GetAreaList()
		{
			return GetUniversityList().Distinct().OrderBy(x => x.CITY_ID).ToList();
		}
	

        public List<AreaSchoolViewModel> GetUniversityList()
        {
            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            var query = GetAll(x => x.ACTIVE.Equals("Y") && x.UNIVERSITY_STATE.Equals("Current") && allowedUniversityType.Contains(x.UNIVERSITY_TYPE))
                .OrderBy(x => x.UNIVERSITY_ID);
            return query.ToList();
        }

        public override IResult Validation(AreaSchoolViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
	
	}
}