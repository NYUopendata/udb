using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    //public class LinkErrorController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();

    //    // GET: LinkError
    //    public ActionResult Index(string LINK_QUERY_KEY, int Page = 1)
    //    {

    //        ViewBag.LINK_QUERY_KEY = LINK_QUERY_KEY;
    //        var ComboBoxList = db.ImportErrorList.Where(a => a.LINK_QUERY_KEY == LINK_QUERY_KEY).OrderBy(a => a.LINK_QUERY_KEY).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
            
    //        //var ComboBoxType = await db.ComboBoxType.OrderBy(p => p.DATA_TYPE).Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
    //        IPPager customPager = new IPPager { PageIndex = 1, PageSize = PagerExtension.PageSize, ItemTotalCount = db.ImportErrorList.Where(a => a.LINK_QUERY_KEY == LINK_QUERY_KEY).Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PagerExtension.PageSize;
    //        ViewData["Filter"] = LINK_QUERY_KEY;
    //        return PartialView("_Index", ComboBoxList);
    //    }

    //    public async Task<ActionResult> StaticPager(string Filter, int PageSize, int Page)
    //    {
    //        var ComboBoxList = db.ImportErrorList.Where(a => a.LINK_QUERY_KEY == Filter).OrderBy(a => a.LINK_QUERY_KEY).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
    //        IPPager customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = db.ImportErrorList.Where(a => a.LINK_QUERY_KEY == Filter).Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PageSize;
    //        ViewData["Filter"] = Filter;
    //        return PartialView("_Grid", ComboBoxList);
    //    }

    //    public ActionResult Create(string LINK_QUERY_KEY)
    //    {
    //        SYS_LINK_ERROR_LIST ErrorList = new SYS_LINK_ERROR_LIST();
    //        ErrorList.LINK_QUERY_KEY = LINK_QUERY_KEY;
    //        ViewBag.ERROR_COLUMN = new SelectList(db.ComboBoxList.OrderBy(a => a.SORTING_CODE).Where(a => a.DATA_TYPE == "CHECK_COLUMN"), "DATA_ID", "DATA_NAME");
    //        ViewBag.ERROR_ID = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "LINK_ERROR_CODE"), "DATA_ID", "DATA_NAME");
    //        return PartialView("_Create", ErrorList);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Create([Bind(Include = "ERROR_KEY,ERROR_SERIAL_KEY,LINK_QUERY_KEY,ERROR_COLUMN,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_LINK_ERROR_LIST ErrorList)
    //    {
    //        ErrorList.ERROR_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //        ErrorList.ERROR_SERIAL_KEY = 1;
    //        ErrorList.ACTIVE = "Y";
    //        ErrorList.TRX_DATE = ProjectEntities.GetSysDateTime();
    //        ErrorList.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //        ErrorList.TRX_USER_SERIAL_KEY = 1;


    //        if (ModelState.IsValid)
    //        {
                

    //            db.ImportErrorList.Add(ErrorList);
    //            db.Database.ExecuteSqlCommand("WEB_ADDRESS_CHECK_STATUS @LINK_QUERY_KEY, @CHECK_STATUS", new SqlParameter("@LINK_QUERY_KEY", ErrorList.LINK_QUERY_KEY),
    //new SqlParameter("@CHECK_STATUS", "Y"));
    //            //SYS_RPT_LINK_QUERY teacher = db.Links.AsParallel().Where(p => p.LINK_QUERY_KEY.Equals(ErrorList.LINK_QUERY_KEY)).Single();
    //            //db.Entry(teacher).State = EntityState.Modified;

    //            //teacher.CHECK_STATUS = "Y";
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "LinkError", new { LINK_QUERY_KEY = ErrorList.LINK_QUERY_KEY });
    //            return Json(new { success = true, url = url });

    //            //return RedirectToAction("Index", new { USER_KEY = Castle.USER_KEY });
    //        }

    //        return PartialView("_Create", ErrorList);
    //    }

    //    public ActionResult Delete(string ERROR_KEY)
    //    {
    //        if (ERROR_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SYS_LINK_ERROR_LIST ErrorList = db.ImportErrorList.Find(ERROR_KEY);
    //        if (ErrorList == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return PartialView("_Delete", ErrorList);
    //    }

    //    [HttpPost, ActionName("Delete")]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult DeleteConfirmed(string ERROR_KEY)
    //    {
    //        SYS_LINK_ERROR_LIST ErrorList = db.ImportErrorList.Find(ERROR_KEY);
    //        string LINK_QUERY_KEY = ErrorList.LINK_QUERY_KEY;
    //        string url = Url.Action("Index", "LinkError", new { LINK_QUERY_KEY = ErrorList.LINK_QUERY_KEY });
    //        db.ImportErrorList.Remove(ErrorList);
    //        db.SaveChanges();
    //        var errors = db.ImportErrorList.Where(a => a.LINK_QUERY_KEY == LINK_QUERY_KEY).ToList();
            
    //        if (errors.AsParallel().Count() == 0)
    //         {
    //             db.Database.ExecuteSqlCommand("WEB_ADDRESS_CHECK_STATUS @LINK_QUERY_KEY, @CHECK_STATUS"
    //                 , new SqlParameter("@LINK_QUERY_KEY", LINK_QUERY_KEY)
    //                 ,new SqlParameter("@CHECK_STATUS", "N"));
    //         }
            
            
            
    //        return Json(new { success = true, url = url });


    //    }
    //}
}