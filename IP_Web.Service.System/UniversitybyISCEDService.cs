using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class UniversitybyISCEDService : ServiceBase<UniversitybyISCEDViewModel, OPENDATA_B_CLASS_SCHOOL, UniversitybyISCED>, IUniversitybyISCEDService
	{
        public UniversitybyISCEDService() : this(new UniversitybyISCED())
        {
        }

        public UniversitybyISCEDService(UniversitybyISCED obj) : base(obj)
        {
        }
		      
        public override IResult Validation(UniversitybyISCEDViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }



		public List<UniversitybyISCEDViewModel> GetUniversitybyISCEDList(string ISCED_ID)
		{
			List<UniversitybyISCEDViewModel> query = GetAll()
			.Where(x => x.ISCED_ID.Contains(ISCED_ID) && x.ACTIVE.Equals("Y")).OrderBy(x => x.UNIVERSITY_ID).ToList();

			query = query.Where(x => x.YEAR.Equals(query.Max(y => y.YEAR)))
				.DistinctBy(y=>new { y.UNIVERSITY_KEY ,y.UNIVERSITY_ID,y.UNIVERSITY_TYPE_ID,y.BUILD_TYPE_ID}).ToList();

			return query;
		}

		public List<UniversitybyISCEDViewModel> GetUniversitybyISCEDList()
		{
			throw new NotImplementedException();
		}
	}
}