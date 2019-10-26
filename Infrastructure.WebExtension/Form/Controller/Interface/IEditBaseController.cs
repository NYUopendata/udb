using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.Controller.Interface
{
    public interface IEditBaseController<M, T> : IBaseController<M, T>
    {
        M SetSystemValue(M obj, FormMode mode);
    }
}