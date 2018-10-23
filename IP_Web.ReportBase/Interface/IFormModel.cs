using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public interface IFormModel<T> : IFormData<T>, IEditFormInfo, IFormDataRequest
    {

    }
}
