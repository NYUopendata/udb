using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ulist.Controllers {
    public class HomeController : Controller {
        public ActionResult Index() {
            return View();
        }
    }
}