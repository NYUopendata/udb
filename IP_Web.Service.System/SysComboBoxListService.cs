using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System
{
    public class SysComboBoxListService : ServiceBase<SysComboBoxListViewModel, SSYS_COMBOBOX_LIST, SysComboBoxList>, ISysComboBoxListService
    {
        public SysComboBoxListService()
            : this(new SysComboBoxList())
        {
        }

        public SysComboBoxListService(SysComboBoxList rptgroup)
            : base(rptgroup)
        { }

        public List<SysComboBoxListViewModel> GetDataTypeList(string DataType)
        {
            return GetAll(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals(DataType))
             .OrderBy(x => x.SORTING_CODE).ToList();
        }

        public override IResult Validation(SysComboBoxListViewModel entity)
        {
            Result Validationresult = new Result();
            if (Validationresult.InnerResults.Count == 0)
                Validationresult.Success = true;
            return Validationresult;
        }
    }
}