using IP_Web.DataAccess;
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
    public class ComboBoxService : BaseService<SSYS_COMBOBOX_LIST, ComboBoxViewModel>
    {
        public ComboBoxService(IBaseRepository<SSYS_COMBOBOX_LIST> respository)
            : base(respository)
        {
            base.Repository = respository;
            base.ServiceName = "ComboBox";
        }
    }
}
