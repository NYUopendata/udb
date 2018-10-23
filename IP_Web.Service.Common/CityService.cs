using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Service.Base.BaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common
{
    public class CityService : BaseService<SSYS_COMBOBOX_LIST, ComboBoxViewModel>
    {
        public CityService(IBaseRepository<SSYS_COMBOBOX_LIST> respository)
            : base(respository)
        {
            base.Repository = respository;
            base.ServiceName = "City";
        }

        public override IList<SSYS_COMBOBOX_LIST> Select(System.Linq.Expressions.Expression<Func<SSYS_COMBOBOX_LIST, bool>> predicate = null, System.Linq.Expressions.Expression<Func<SSYS_COMBOBOX_LIST, string>> orderBy = null, string includeProperties = "")
        {
            return base.Select(x => x.DATA_TYPE == "CITY" && x.ACTIVE == "Y");
        }
    }
}