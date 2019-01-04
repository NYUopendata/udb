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
    public class EduSystemService : ServiceBase<EduSystemViewModel, SYS_HEIP_EDU_SYSTEM, EduSystem>, IEduSystemService
	{
        public EduSystemService() : this(new EduSystem())
        {
        }

        public EduSystemService(EduSystem obj) : base(obj)
        {
        }
		      
        public override IResult Validation(EduSystemViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

		public List<EduSystemViewModel> GetEduSystemList()
		{	
			var EDU_SYSTEM = GetAll().Select(x => new EduSystemViewModel
			{
				HEIP_EDU_SYSTEM = x.HEIP_EDU_SYSTEM,
				HEIP_EDU_SYSTEM_NAME = x.HEIP_EDU_SYSTEM_NAME,
				LEVEL = x.LEVEL
			}).Distinct().ToList();
			List<EduSystemViewModel> EDU_SYSTEMList = EDU_SYSTEM.Select(x => new EduSystemViewModel
			{
				HEIP_EDU_SYSTEM = x.HEIP_EDU_SYSTEM,
				HEIP_EDU_SYSTEM_NAME = x.HEIP_EDU_SYSTEM_NAME,
				LEVEL = x.LEVEL
			}).ToList();
			return EDU_SYSTEMList;			 

		}

		public List<EduSystemViewModel> GetUniversitybyEduSystemList(string HEIP_SYSTEM_ID)
		{
			List<EduSystemViewModel> query = GetAll(x => x.ACTIVE.Equals("Y"))
				.Where(x => x.HEIP_EDU_SYSTEM.Equals(HEIP_SYSTEM_ID)).ToList();
			return query;
		}
	}
}