using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
namespace C1MvcQueryCheck.Controllers
{
    //[Authorize]
    //public class GroupController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();

    //    const int PageSize = 10;

    //    public static SelectList PageSizeSelectList()
    //    {
    //        var pageSizes = new List<string> { "10", "50", "100" };
    //        return new SelectList(pageSizes, "Value");
    //    }

    //    [Route]
    //    public async Task<ActionResult> Index()
    //    {
    //        return View(await db.UserGroup.ToListAsync());
    //    }

    //    public async Task<ActionResult> Details(string USER_GROUP_KEY)
    //    {
    //        if (USER_GROUP_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SYS_B_USER_GROUP group = await db.UserGroup.Where(p => p.USER_GROUP_KEY.Equals(USER_GROUP_KEY)).SingleAsync();
    //        if (group == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(group);
    //    }

    //    // GET: People/Create
    //    public ActionResult Create()
    //    {
    //        return View();
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Create([Bind(Include = "USER_GROUP_ID,USER_GROUP_NAME,USER_GROUP_DESC")] SYS_B_USER_GROUP group)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            group.USER_GROUP_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //            group.USER_GROUP_SERIAL_KEY = 1;
    //            group.ACTIVE = "Y";
    //            group.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            group.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            group.TRX_USER_SERIAL_KEY = 1;
    //            db.UserGroup.Add(group);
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

    //        return View(group);
    //    }

    //    // GET: People/Edit/5
    //    public async Task<ActionResult> Edit(string USER_GROUP_KEY)
    //    {
    //        if (USER_GROUP_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        var group = await db.UserGroup
    //                    .Where(p => p.USER_GROUP_KEY == USER_GROUP_KEY)
    //                    .SingleAsync();


    //        if (group == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(group);
    //    }

    //    // POST: People/Edit/5
    //    // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
    //    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Edit([Bind(Include = "USER_GROUP_KEY,USER_GROUP_SERIAL_KEY,USER_GROUP_ID,USER_GROUP_NAME,USER_GROUP_DESC,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_USER_GROUP group)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            db.Entry(group).State = EntityState.Modified;
    //            group.USER_GROUP_SERIAL_KEY = group.USER_GROUP_SERIAL_KEY + 1;
    //            group.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            group.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            group.TRX_USER_SERIAL_KEY = group.TRX_USER_SERIAL_KEY + 1;

    //            await db.SaveChangesAsync();
    //            return RedirectToAction("Index");
    //        }
    //        return View(group);
    //    }

    //    // GET: People/Delete/5
    //    public async Task<ActionResult> Delete(string USER_GROUP_KEY)
    //    {
    //        if (USER_GROUP_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }

    //        SYS_B_USER_GROUP group = await db.UserGroup.FindAsync(USER_GROUP_KEY);
    //        if (group == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(group);
    //    }

    //    // POST: People/Delete/5
    //    [HttpPost, ActionName("Delete")]
    //    public async Task<ActionResult> DeleteConfirmed(string USER_GROUP_KEY)
    //    {
    //        SYS_B_USER_GROUP group = await db.UserGroup.FindAsync(USER_GROUP_KEY);
    //        //db.Castle.RemoveRange(user.Castle);
    //        db.UserGroup.Remove(group);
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