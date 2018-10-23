using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    //[Authorize]
    //public class RptMstController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();

    //    // GET: RptMst
    //    [Route]
    //    public async Task<ActionResult> Index()
    //    {
    //        return View(await db.RptMst.ToListAsync());
    //    }

    //    public ActionResult Create()
    //    {
    //        return View();
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Create([Bind(Include = "YEAR,SEMESTER")] SYS_B_PERIOD rptmst)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            rptmst.PERIOD_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //            rptmst.PERIOD_SERIAL_KEY = 1;
    //            rptmst.ACTIVE = "Y";
    //            rptmst.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            rptmst.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            rptmst.TRX_USER_SERIAL_KEY = 1;

    //            SYS_B_PERIOD_LOG Log = new SYS_B_PERIOD_LOG();
    //            Log.PERIOD_LOG_KEY = rptmst.PERIOD_KEY;
    //            Log.PERIOD_LOG_SERIAL_KEY = 1;
    //            Log.YEAR = rptmst.YEAR;
    //            Log.SEMESTER = rptmst.SEMESTER;
    //            Log.ACTIVE = "Y";
    //            Log.TRX_MODE = "AddNew";
    //            Log.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            Log.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            Log.TRX_USER_SERIAL_KEY = 1;
    //            Log.LOCAL_HOST_IP = Request.ServerVariables["REMOTE_ADDR"];
    //            Log.LOCAL_HOST_NAME = Request.Url.Host;
    //            db.RptMst.Add(rptmst);
    //            db.RptMstLog.Add(Log);
    //            try
    //            {
    //                await db.SaveChangesAsync();
    //            }
    //            catch (DbUpdateConcurrencyException e)
    //            {
    //                string ErrorMsg = e.Message;
    //            }
    //            catch (DbEntityValidationException dbEx)
    //            {
    //                foreach (var validationErrors in dbEx.EntityValidationErrors)
    //                {
    //                    foreach (var validationError in validationErrors.ValidationErrors)
    //                    {
    //                        Trace.TraceInformation("Class: {0}, Property: {1}, Error: {2}",
    //                            validationErrors.Entry.Entity.GetType().FullName,
    //                            validationError.PropertyName,
    //                            validationError.ErrorMessage);
    //                    }
    //                }

    //                throw;  // You can also choose to handle the exception here...
    //            }
    //            catch (Exception e) { }


    //            return RedirectToAction("Index");
    //        }

    //        return View(rptmst);
    //    }

    //    public async Task<ActionResult> Edit(string RPT_MST_KEY)
    //    {
    //        if (RPT_MST_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        var obj = await db.RptMst
    //                    .Where(p => p.PERIOD_KEY == RPT_MST_KEY)
    //                    .SingleAsync();


    //        if (obj == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(obj);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Edit([Bind(Include = "RPT_MST_KEY,RPT_MST_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_PERIOD rptmst)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            db.Entry(rptmst).State = EntityState.Modified;

    //            rptmst.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            rptmst.PERIOD_SERIAL_KEY = rptmst.PERIOD_SERIAL_KEY + 1;
    //            rptmst.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            rptmst.TRX_USER_SERIAL_KEY = rptmst.TRX_USER_SERIAL_KEY + 1;

    //            await db.SaveChangesAsync();
    //            return RedirectToAction("Index");
    //        }
    //        return View(rptmst);
    //    }

    //    // GET: People/Delete/5
    //    public async Task<ActionResult> Delete(string RPT_MST_KEY)
    //    {
    //        if (RPT_MST_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }

    //        SYS_B_PERIOD rptmst = await db.RptMst.FindAsync(RPT_MST_KEY);
    //        if (rptmst == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(rptmst);
    //    }

    //    // POST: People/Delete/5
    //    [HttpPost, ActionName("Delete")]
    //    public async Task<ActionResult> DeleteConfirmed(string RPT_MST_KEY)
    //    {
    //        SYS_B_PERIOD rptmst = await db.RptMst.FindAsync(RPT_MST_KEY);
    //        //db.Castle.RemoveRange(user.Castle);
    //        db.RptMst.Remove(rptmst);
    //        await db.SaveChangesAsync();
    //        return RedirectToAction("Index");
    //    }

    //    //public async Task<ActionResult> CastleIndex()
    //    //{
    //    //    return View(await db.Castle.ToListAsync());
    //    //}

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