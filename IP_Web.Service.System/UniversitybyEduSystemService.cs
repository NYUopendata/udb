using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class UniversitybyEduSystemService : ServiceBase<UniversitybyEduSystemViewModel, OPENDATA_B_EDU_SCHOOL, UniversitybyEduSystem>, IUniversitybyEduSystemService
    {
        public UniversitybyEduSystemService() : this(new UniversitybyEduSystem())
        {
        }

        public UniversitybyEduSystemService(UniversitybyEduSystem obj) : base(obj)
        {
        }

        public override IResult Validation(UniversitybyEduSystemViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }

        public List<UniversitybyEduSystemViewModel> GetUniversitybyEduSystemList(string HEIP_SYSTEM_ID)
        {
            List<UniversitybyEduSystemViewModel> query = GetAll()
                .Where(x => x.HEIP_SYSTEM_ID.Equals(HEIP_SYSTEM_ID) && x.ACTIVE.Equals("Y")).OrderBy(x => x.UNIVERSITY_ID).ToList();

            query = query.Where(x => x.YEAR.Equals(query.Max(y => y.YEAR))).ToList();

            return query;
        }

        public List<UniversitybyEduSystemViewModel> GetUniversitybyEduSystemList()
        {
            throw new NotImplementedException();
        }
    }
}