using System.Web.Mvc;

namespace AdminLTE1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [Route]
        public ActionResult AnotherLink()
        {
            return View("Index");
        }
    }
}
