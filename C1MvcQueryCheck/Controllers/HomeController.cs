using C1MvcQueryCheck.Models;
using C1MvcQueryCheck.Models.ActionFilter;
using IP_Web.Domain.System;
using IP_Web.Extension.UI.MenuList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
namespace C1MvcQueryCheck.Controllers
{
    public static class UserExtended
    {
        public static string GetGroupID(this IPrincipal user)
        {
            var claim = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.GroupSid);
            return claim == null ? "" : claim.Value;
        }

        public static string GetUserKey(this IPrincipal user)
        {
            var claim = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.PrimarySid);
            return claim == null ? "" : claim.Value;
        }




    }
    [CreateMenu]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            //ViewData["MenuModel"] = UserExtended.CreateMenuListModel(User.GetGroupID());
            //var GroupList = (from ca in db.GroupList 
            //                 join c in db.UserGroup on ca.USER_GROUP_KEY equals c.USER_GROUP_KEY
            //                 join u in db.User on ca.USER_KEY equals u.USER_KEY
            //                 where u.USER_KEY == "") select user;
            //var GroupList = (from ca in db.GroupList 
            //                 join c in db.UserGroup on ca.USER_GROUP_KEY equals c.USER_GROUP_KEY
            //                 join u in db.User on ca.USER_KEY equals u.USER_KEY
            //                 join u1 in db.User on ca.TRX_USER_KEY equals u1.USER_KEY
            //                 where u.USER_NAME == User.Identity.Name 
            //                 select new
            //                 {
            //                     ca.USER_USER_GROUP_KEY,
            //                     ca.USER_USER_GROUP_SERIAL_KEY,
            //                     USER_KEY = u.USER_NAME,
            //                     USER_GROUP_KEY = c.USER_GROUP_ID,
            //                     ca.ACTIVE,
            //                     ca.TRX_DATE,
            //                     TRX_USER_KEY = u1.USER_NAME,
            //                     ca.TRX_USER_SERIAL_KEY
            //                 }).ToList();

            //if (GroupList.Count>0)
            //    ViewBag.USER_GROUP_ID = GroupList[0].USER_GROUP_KEY;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}