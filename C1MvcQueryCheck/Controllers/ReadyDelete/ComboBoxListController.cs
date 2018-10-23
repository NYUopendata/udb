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
    //[Authorize]
    //public class ComboBoxListController : Controller
    //{
        
    //    private ProjectEntities db = new ProjectEntities();

    //    public ActionResult Index(string DATA_TYPE, int Page = 1)
    //    {
           
    //        ViewBag.DATA_TYPE = DATA_TYPE;
    //        var ComboBoxList = db.ComboBoxList.Where(a => a.DATA_TYPE == DATA_TYPE).OrderBy(a => a.SORTING_CODE).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();

    //        //var ComboBoxType = await db.ComboBoxType.OrderBy(p => p.DATA_TYPE).Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
    //        IPPager customPager = new IPPager { PageIndex = 1, PageSize = PagerExtension.PageSize, ItemTotalCount = db.ComboBoxList.Where(a => a.DATA_TYPE == DATA_TYPE).Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PagerExtension.PageSize;
    //        ViewData["Filter"] = DATA_TYPE;
    //        return PartialView("_Index", ComboBoxList);
    //    }

    //    public async Task<ActionResult> StaticPager(string Filter,int PageSize, int Page)
    //    {
    //        var ComboBoxList = await db.ComboBoxList.Where(a => a.DATA_TYPE == Filter).OrderBy(p => p.SORTING_CODE).Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
    //        IPPager customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = db.ComboBoxList.Where(a => a.DATA_TYPE == Filter).Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PageSize;
    //        ViewData["Filter"] = Filter;
    //        return PartialView("_Grid", ComboBoxList);
    //    }

    //    [ChildActionOnly]
    //    public ActionResult List(string DATA_TYPE)
    //    {
    //        ViewBag.DATA_TYPE = DATA_TYPE;
    //        var ComboBoxList = db.ComboBoxList.Where(a => a.DATA_TYPE == DATA_TYPE);

    //        return PartialView("_List", ComboBoxList.ToList());
    //    }

    //    public ActionResult Create(string DATA_TYPE)
    //    {
    //        SSYS_COMBOBOX_LIST ComboBoxList = new SSYS_COMBOBOX_LIST();
    //        ComboBoxList.DATA_TYPE = DATA_TYPE;

    //        return PartialView("_Create", ComboBoxList);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Create([Bind(Include = "DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,DEFAULT_VALUE,RESERVE")] SSYS_COMBOBOX_LIST ComboBoxList)
    //    {
    //        ComboBoxList.COMBOBOX_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //        ComboBoxList.COMBOBOX_SERIAL_KEY = 1;
    //        ComboBoxList.ACTIVE = "Y";
    //        ComboBoxList.TRX_DATE = ProjectEntities.GetSysDateTime();
    //        ComboBoxList.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //        ComboBoxList.TRX_USER_SERIAL_KEY = 1;

    //        if (ModelState.IsValid)
    //        {
    //            db.ComboBoxList.Add(ComboBoxList);
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ComboBoxList", new { DATA_TYPE = ComboBoxList.DATA_TYPE });
    //            return Json(new { success = true, url = url });
    //        }

    //        return PartialView("_Create", ComboBoxList);
    //    }

    //    public ActionResult Edit(string COMBOBOX_KEY)
    //    {
    //        if (COMBOBOX_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SSYS_COMBOBOX_LIST ComboBoxList = db.ComboBoxList.Find(COMBOBOX_KEY);
    //        if (ComboBoxList == null)
    //        {
    //            return HttpNotFound();
    //        }

    //        return PartialView("_Edit", ComboBoxList);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Edit([Bind(Include = "COMBOBOX_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,DEFAULT_VALUE,RESERVE,ACTIVE,TRX_USER_KEY")] SSYS_COMBOBOX_LIST ComboBoxList)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            ComboBoxList.COMBOBOX_SERIAL_KEY = ComboBoxList.COMBOBOX_SERIAL_KEY + 1;
    //            ComboBoxList.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            ComboBoxList.TRX_USER_SERIAL_KEY = ComboBoxList.TRX_USER_SERIAL_KEY + 1;
    //            db.Entry(ComboBoxList).State = EntityState.Modified;
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ComboBoxList", new { DATA_TYPE = ComboBoxList.DATA_TYPE });
    //            return Json(new { success = true, url = url });
    //        }
    //        return PartialView("_Edit", ComboBoxList);
    //    }

    //    public ActionResult Delete(string COMBOBOX_KEY)
    //    {
    //        if (COMBOBOX_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SSYS_COMBOBOX_LIST ComboBoxList = db.ComboBoxList.Find(COMBOBOX_KEY);
    //        if (ComboBoxList == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return PartialView("_Delete", ComboBoxList);
    //    }

    //    [HttpPost, ActionName("Delete")]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult DeleteConfirmed(string COMBOBOX_KEY)
    //    {
    //        SSYS_COMBOBOX_LIST ComboBoxList = db.ComboBoxList.Find(COMBOBOX_KEY);
    //        string url = Url.Action("Index", "ComboBoxList", new { DATA_TYPE = ComboBoxList.DATA_TYPE });

    //        db.ComboBoxList.Remove(ComboBoxList);
    //        db.SaveChanges();
    //        return Json(new { success = true, url = url });


    //    }
    //}
}