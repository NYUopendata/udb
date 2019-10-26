using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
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
            var Query = GetAll().Where(x => x.ISCED_LEVEL.Equals(Level.ToString()));
            return Query.OrderBy(x => x.ISCED_ID).ToList();
        }

        public List<StatIscedViewModel> GetISCEDLevelList()
        {
            List<StatIscedViewModel> ISCEDBroadList = GetISCEDbyLevel(2);
            foreach (var item in ISCEDBroadList)
            {
                item.DetailedList = AddDetailedList(item.ISCED_PATH);
            }
            return ISCEDBroadList;
        }

        private List<StatIscedViewModel> AddDetailedList(string ParentId)
        {
            List<StatIscedViewModel> ChildList = GetAll().Where(x => x.ISCED_PARENT_ID.Equals(ParentId)).ToList();
            foreach (var SubItem in ChildList)
            {
                if (GetAll().Any(x => x.ISCED_PARENT_ID.Equals(SubItem.ISCED_PATH)))
                    SubItem.DetailedList = AddDetailedList(SubItem.ISCED_PATH);
            }
            return ChildList;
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