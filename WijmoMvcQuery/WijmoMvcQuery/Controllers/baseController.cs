using System.Web.Mvc;
using WijmoMvcQuery.Models;

namespace WijmoMvcQuery.Controllers
{
    public class baseController : Controller
    {
        private QueryEntities db = new QueryEntities();

        // GET: base
        public ActionResult Index()
        {
            return View();
        }
    }
}