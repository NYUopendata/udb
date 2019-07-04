using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Models.Form.Interface
{
    public interface IFilterAction<TViewModel>
    {
        ActionResult Filter(string parameters);

        IPagination<TViewModel> FilterExecuted(string Parameter);

        IEnumerable<TViewModel> FilterExecuting(string Parameter);
    }
}