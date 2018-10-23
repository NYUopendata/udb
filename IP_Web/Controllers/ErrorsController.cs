using System;
using System.Web.Mvc;

namespace IP_Web.Controllers
{
    public class ErrorsController : Controller
    {
        //
        // GET: /Errors/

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