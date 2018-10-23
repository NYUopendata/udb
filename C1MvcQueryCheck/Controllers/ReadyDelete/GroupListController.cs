using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace C1MvcQueryCheck.Controllers
{
  //  [Authorize]
  //  public class GroupListController : Controller
  //  {
  //      private ProjectEntities db = new ProjectEntities();
  //      // GET: GroupList
  //      public ActionResult Index(string USER_GROUP_KEY,int Page=1)
  //      {
  //          ViewBag.USER_GROUP_KEY = USER_GROUP_KEY;
  //          List<SYS_B_USER_USER_GROUP> Groups=Read_Source(USER_GROUP_KEY);
  //          var Group = Groups.OrderBy(p => p.USER_KEY).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
  //          IPPager customPager = new IPPager { PageIndex = 1, PageSize = PagerExtension.PageSize, ItemTotalCount = Groups.Count() };
  //          ViewData["Filter"] = USER_GROUP_KEY;
  //          ViewData["customPager"] = customPager;
  //          ViewData["page"] = Page;
  //          ViewData["pageSize"] = PagerExtension.PageSize;

  //          return PartialView("_Index", Group.ToList());
  //      }

  //      public List<SYS_B_USER_USER_GROUP> Read_Source(string USER_GROUP_KEY)
  //      {
  //          var GroupList = (from ca in db.GroupList 
  //                           join c in db.UserGroup on ca.USER_GROUP_KEY equals c.USER_GROUP_KEY
  //                           join u in db.User on ca.USER_KEY equals u.USER_KEY
  //                           join u1 in db.User on ca.TRX_USER_KEY equals u1.USER_KEY
  //                           where ca.USER_GROUP_KEY == USER_GROUP_KEY
  //                           select new
  //                           {
  //                               ca.USER_USER_GROUP_KEY,
  //                               ca.USER_USER_GROUP_SERIAL_KEY,
  //                               USER_KEY = u.USER_NAME,
  //                               USER_GROUP_KEY = c.USER_GROUP_NAME,
  //                               ca.ACTIVE,
  //                               ca.TRX_DATE,
  //                               TRX_USER_KEY = u1.USER_NAME,
  //                               ca.TRX_USER_SERIAL_KEY
  //                           }).ToList();
  //          List<SYS_B_USER_USER_GROUP> Groups = GroupList.ToList().ConvertAll<SYS_B_USER_USER_GROUP>(item => new SYS_B_USER_USER_GROUP()
  //          {
  //              USER_USER_GROUP_KEY = item.USER_USER_GROUP_KEY,
  //              USER_USER_GROUP_SERIAL_KEY = item.USER_USER_GROUP_SERIAL_KEY,
  //              USER_KEY = item.USER_KEY,
  //              USER_GROUP_KEY = item.USER_GROUP_KEY,
  //              ACTIVE = item.ACTIVE,
  //              TRX_DATE = item.TRX_DATE,
  //              TRX_USER_KEY = item.TRX_USER_KEY,
  //              TRX_USER_SERIAL_KEY = item.TRX_USER_SERIAL_KEY
  //          });

  //          return Groups;
  //      }

  //      public ActionResult StaticPager(string Filter, int PageSize, int Page)
  //      {
  //          List<SYS_B_USER_USER_GROUP> Groups = Read_Source(Filter);
  //          var Group = Groups.OrderBy(p => p.USER_KEY).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
  //          IPPager customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = Groups.Count() };
  //          ViewData["Filter"] = Filter;
  //          ViewData["customPager"] = customPager;
  //          ViewData["page"] = Page;
  //          ViewData["pageSize"] = PageSize;
  //          return PartialView("_Grid", Group);
  //      }

  //      [ChildActionOnly]
  //      public ActionResult List(string USER_GROUP_KEY)
  //      {
  //          ViewBag.USER_GROUP_KEY = USER_GROUP_KEY;
  //          var GroupList = db.GroupList.Where(a => a.USER_GROUP_KEY == USER_GROUP_KEY);

  //          return PartialView("_List", GroupList.ToList());
  //      }

  //      public ActionResult Create(string USER_GROUP_KEY)
  //      {
  //          SYS_B_USER_USER_GROUP GroupList = new SYS_B_USER_USER_GROUP();
  //          GroupList.USER_GROUP_KEY = USER_GROUP_KEY;

  //          var peopleDifference =
  //from user in db.User
  //where !(
  //    from groupuser in db.User
  //    join g in db.GroupList on groupuser.USER_KEY equals g.USER_KEY
  //    select groupuser.USER_KEY
  //  ).Contains(user.USER_KEY)
  //select user;


  //          ViewBag.USER = new SelectList(peopleDifference, "USER_KEY", "USER_NAME");
  //          return PartialView("_Create", GroupList);
  //      }

  //      [HttpPost]
  //      [ValidateAntiForgeryToken]
  //      public ActionResult Create([Bind(Include = "USER_USER_GROUP_KEY,USER_USER_GROUP_SERIAL_KEY,USER_KEY,USER_GROUP_KEY,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_USER_USER_GROUP GroupList)
  //      {
  //          GroupList.USER_USER_GROUP_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
  //          GroupList.USER_USER_GROUP_SERIAL_KEY = 1;
  //          GroupList.ACTIVE = "Y";
  //          GroupList.TRX_DATE = ProjectEntities.GetSysDateTime();
  //          GroupList.TRX_USER_KEY = UserExtended.GetUserKey(User);
  //          GroupList.TRX_USER_SERIAL_KEY = 1;

  //          if (ModelState.IsValid)
  //          {
  //              db.GroupList.Add(GroupList);
  //              db.SaveChanges();

  //              string url = Url.Action("Index", "GroupList", new { USER_GROUP_KEY = GroupList.USER_GROUP_KEY });
  //              return Json(new { success = true, url = url });
  //          }

  //          return PartialView("_Create", GroupList);
  //      }

  //      public ActionResult Delete(string USER_USER_GROUP_KEY)
  //      {
  //          if (USER_USER_GROUP_KEY == null)
  //          {
  //              return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
  //          }
  //          SYS_B_USER_USER_GROUP GroupList = db.GroupList.Find(USER_USER_GROUP_KEY);
  //          if (GroupList == null)
  //          {
  //              return HttpNotFound();
  //          }
  //          return PartialView("_Delete", GroupList);
  //      }

  //      [HttpPost, ActionName("Delete")]
  //      [ValidateAntiForgeryToken]
  //      public ActionResult DeleteConfirmed(string USER_USER_GROUP_KEY)
  //      {
  //          SYS_B_USER_USER_GROUP GroupList = db.GroupList.Find(USER_USER_GROUP_KEY);
  //          string url = Url.Action("Index", "GroupList", new { USER_GROUP_KEY = GroupList.USER_GROUP_KEY });

  //          db.GroupList.Remove(GroupList);
  //          db.SaveChanges();
  //          return Json(new { success = true, url = url });


  //      }

  //      protected override void Dispose(bool disposing)
  //      {
  //          if (disposing)
  //          {
  //              db.Dispose();
  //          }
  //          base.Dispose(disposing);
  //      }
  //  }
}