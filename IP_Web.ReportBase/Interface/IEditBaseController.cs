using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public interface IEditBaseController<M, T, E> : IBaseController<M, T, E>
    {
        M SetSystemValue(M obj, FormMode mode);
    }
}
