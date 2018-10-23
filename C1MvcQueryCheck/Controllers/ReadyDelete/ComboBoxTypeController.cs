using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    //[Authorize]
    //public class ComboBoxTypeController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();

    //    // GET: ComboBoxType
    //    public async Task<ActionResult> Index(int Page=1)
    //    {

    //        var ComboBoxType = await db.ComboBoxType.OrderBy(p => p.DATA_TYPE).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToListAsync();
    //        IPPager customPager = new IPPager { PageIndex = 1, PageSize = PagerExtension.PageSize, ItemTotalCount = db.ComboBoxType.Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PagerExtension.PageSize;
    //        return View(ComboBoxType);
    //    }

    //    public async Task<ActionResult> StaticPager(string Filter, int PageSize, int Page)
    //    {
    //        var ComboBoxType = await db.ComboBoxType.OrderBy(p => p.DATA_TYPE).Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
    //        IPPager customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = db.ComboBoxType.Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PageSize;
    //        return PartialView("_Grid", ComboBoxType);
    //    }

    //    public async Task<ActionResult> Details(string DATA_TYPE)
    //    {
    //        if (DATA_TYPE == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SSYS_COMBOBOX_LIST_TYPE ComboBoxType = await db.ComboBoxType.Where(p => p.DATA_TYPE.Equals(DATA_TYPE)).Include(p => p.ComboBoxlist).SingleAsync();
    //        if (ComboBoxType == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(ComboBoxType);
    //    }

    //    // GET: People/Create
    //    public ActionResult Create()
    //    {
    //        return View();
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Create([Bind(Include = "DATA_TYPE,DATA_TYPE_NAME,DATA_TYPE_DISPLAN,DATA_LENGTH,RESERVE")] SSYS_COMBOBOX_LIST_TYPE type)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            db.ComboBoxType.Add(type);
    //            try
    //            {
    //                await db.SaveChangesAsync();
    //            }
    //            catch (DbUpdateConcurrencyException e)
    //            {
    //                string ErrorMsg = e.Message;
    //            }
    //            catch (Exception e) { }


    //            return RedirectToAction("Index");
    //        }

    //        return View(type);
    //    }

    //    // GET: People/Edit/5
    //    public async Task<ActionResult> Edit(string DATA_TYPE)
    //    {
    //        if (DATA_TYPE == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }




    //        var ComboBoxType = await db.ComboBoxType
    //                    .Include(p => p.ComboBoxlist)
    //                    .Where(p => p.DATA_TYPE == DATA_TYPE)
    //                    .SingleAsync();


    //        if (ComboBoxType == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(ComboBoxType);
    //    }

    //    // POST: People/Edit/5
    //    // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
    //    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Edit([Bind(Include = "DATA_TYPE,DATA_TYPE_NAME,DATA_TYPE_DISPLAN,DATA_LENGTH,RESERVE")] SSYS_COMBOBOX_LIST_TYPE type)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            db.Entry(type).State = EntityState.Modified;
    //            await db.SaveChangesAsync();
    //            return RedirectToAction("Index");
    //        }
    //        return View(type);
    //    }

    //    public ActionResult Delete(string DATA_TYPE)
    //    {
    //        if (DATA_TYPE == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SSYS_COMBOBOX_LIST_TYPE ComboBoxType = db.ComboBoxType.Find(DATA_TYPE);
    //        if (ComboBoxType == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return PartialView("Delete", ComboBoxType);
    //    }

    //    [HttpPost, ActionName("Delete")]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> DeleteConfirmed(string DATA_TYPE)
    //    {

    //        SSYS_COMBOBOX_LIST_TYPE ComboBoxType = await db.ComboBoxType.FindAsync(DATA_TYPE);
    //        db.ComboBoxList.RemoveRange(ComboBoxType.ComboBoxlist);
    //        db.ComboBoxType.Remove(ComboBoxType);
    //        await db.SaveChangesAsync();
    //        return RedirectToAction("Index");


    //    }

    //    protected override void Dispose(bool disposing)
    //    {
    //        if (disposing)
    //        {
    //            db.Dispose();
    //        }
    //        base.Dispose(disposing);
    //    }

        
    //}
}