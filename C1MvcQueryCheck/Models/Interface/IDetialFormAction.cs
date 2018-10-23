using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Models.Interface
{
    public interface IDetialFormAction
    {
        ActionResult List(string key);

        ActionResult Index(string key, int? PageIndex);

        ActionResult DetailRead(string key, int PageIndex);
    }
}
