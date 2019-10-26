using Infrastructure.UI.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IFilterFormAction<M>
    {
        ActionResult Filter(string parameters);

        IPagination<M> FilterExecuted(string Parameter);

        IEnumerable<M> FilterExecuting(string Parameter);
    }
}