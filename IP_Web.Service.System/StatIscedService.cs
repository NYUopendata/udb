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
    public class StatIscedService : ServiceBase<StatIscedViewModel, STAT_ISCED, StatIsced>, IStatIscedService
    {
        public StatIscedService() : this(new StatIsced())
        {
        }

        public StatIscedService(StatIsced obj) : base(obj)
        {
        }

        public List<StatIscedViewModel> GetISCEDbyLevel(int Level)
        {
            var Query = GetAll().Where(x => x.ISCED_LEVEL.Equals(Level.ToString()))
                .Select(x => new StatIscedViewModel { ISCED_ID = x.ISCED_ID, CHT_NAME = x.CHT_NAME, COMMENT = x.COMMENT }).Distinct();
            return Query.ToList();
        }

        public override IResult Validation(StatIscedViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}