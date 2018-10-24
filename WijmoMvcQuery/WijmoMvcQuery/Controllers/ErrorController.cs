using System;
using System.Web.Mvc;

namespace WijmoMvcQuery.Controllers
{
    //[RequireHttps]
    public class ErrorController : Controller
    {
        public ActionResult Index(int status, Exception error)
        {
            Response.StatusCode = status;
            return View(status);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}