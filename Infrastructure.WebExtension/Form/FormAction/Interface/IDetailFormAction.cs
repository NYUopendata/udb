using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IDetailFormAction
    {
        ActionResult List(string key);

        ActionResult Index(string key, int? PageIndex);

        ActionResult DetailRead(string key, int PageIndex);
    }
}