using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.System
{
    public class DefaultController : Controller
    {
        // GET: Backend/Default
        public ActionResult Index()
        {
            return View();
        }
    }
}