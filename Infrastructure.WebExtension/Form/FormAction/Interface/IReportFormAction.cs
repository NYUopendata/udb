using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IReportFormAction<M> : IBaseFormAction<M>, IFilterFormAction<M>
    {
    }
}