using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class SystemLogErrorMessageController : ReadOnlyBaseController
	{
        // GET: SystemLogErrorMessage
        public ActionResult Index()
        {
            return View();
        }
    }
}