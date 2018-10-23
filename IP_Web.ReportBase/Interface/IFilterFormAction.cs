using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IP_Web.ReportBase.Interface
{
    public interface IFilterFormAction<M>
    {
        ActionResult Filter(string parameters);

        IPagination<M> FilterExecuted(string Parameter);

        IEnumerable<M> FilterExecuting(string Parameter);
    }
}
