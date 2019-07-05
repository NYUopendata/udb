using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            string test = "123";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

		public ActionResult Login()
		{
			return View();
		}

		public ActionResult Error()
		{
			return View();
		}
		
		public ActionResult Register()
		{
			return View();
		}

		public ActionResult ForgotPassword()
		{
			return View();
		}
    }
}