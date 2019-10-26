using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class SysComboBoxTypeService : ServiceBase<SysComboBoxTypeViewModel, SSYS_COMBOBOX_LIST_TYPE, SysComboBoxType>, ISysComboBoxTypeService
    {
        public SysComboBoxTypeService()
            : this(new SysComboBoxType())
        {
        }

        public SysComboBoxTypeService(SysComboBoxType rptgroup)
            : base(rptgroup)
        { }

        public override IResult Validation(SysComboBoxTypeViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}