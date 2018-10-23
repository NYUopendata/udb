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
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
//    [Authorize]
//    public class SystemDetController : Controller
//    {

//        private ProjectEntities db = new ProjectEntities();

//        // GET: SystemDet
        
//        [Route]
//        public async Task<ActionResult> Index()
//        {
//            return View(await db.SystemDet.ToListAsync());
//        }

//        public ActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Create([Bind(Include = "UNIVERSITY_TYPE,SCHOOL_SYSTEM,SYSTEM_NAME,SYSTEM_TYPE,DATA_ID,STATIC_DNS,STATIC_LEVEL,DATABASE_DATA_CODE,SORTING")] SYS_SYSTEM_DET SystemDet)
//        {
//            if (ModelState.IsValid)
//            {

//                SystemDet.SYSTEM_DET_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
//                SystemDet.SYSTEM_DET_SERIAL_KEY = 1;
//                SystemDet.ACTIVE = "Y";
//                SystemDet.TRX_DATE = ProjectEntities.GetSysDateTime();
//                SystemDet.TRX_USER_KEY = UserExtended.GetUserKey(User);
//                SystemDet.TRX_USER_SERIAL_KEY = 1;

//                SYS_SYSTEM_DET_LOG Log = new SYS_SYSTEM_DET_LOG();
//                Log.SYSTEM_DET_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
//                Log.SYSTEM_DET_SERIAL_KEY = 1;
//                Log.UNIVERSITY_TYPE = SystemDet.UNIVERSITY_TYPE;
//                Log.SCHOOL_SYSTEM = SystemDet.SCHOOL_SYSTEM;
//                Log.SYSTEM_NAME = SystemDet.SYSTEM_NAME;
//                Log.SYSTEM_TYPE = SystemDet.SYSTEM_TYPE;
//                Log.DATA_ID = SystemDet.DATA_ID;
//                Log.STATIC_DNS = SystemDet.STATIC_DNS;
//                Log.STATIC_LEVEL = SystemDet.STATIC_LEVEL;
//                Log.DATABASE_DATA_CODE = SystemDet.DATABASE_DATA_CODE;
//                Log.SORTING = SystemDet.SORTING;

//                Log.ACTIVE = "Y";
//                Log.TRX_MODE = "AddNew";
//                Log.TRX_DATE = ProjectEntities.GetSysDateTime();
//                Log.TRX_USER_KEY = UserExtended.GetUserKey(User);
//                Log.TRX_USER_SERIAL_KEY = 1;
//                Log.LOCAL_HOST_IP = Request.ServerVariables["REMOTE_ADDR"];
//                Log.LOCAL_HOST_NAME = Request.Url.Host;
//                db.SystemDet.Add(SystemDet);
//                db.SystemDetLog.Add(Log);
//                try
//                {
//                    await db.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException e)
//                {
//                    string ErrorMsg = e.Message;
//                }
//                catch (DbEntityValidationException dbEx)
//                {
//                    foreach (var validationErrors in dbEx.EntityValidationErrors)
//                    {
//                        foreach (var validationError in validationErrors.ValidationErrors)
//                        {
//                            Trace.TraceInformation("Class: {0}, Property: {1}, Error: {2}",
//                                validationErrors.Entry.Entity.GetType().FullName,
//                                validationError.PropertyName,
//                                validationError.ErrorMessage);
//                        }
//                    }

//                    throw;  // You can also choose to handle the exception here...
//                }
//                catch (Exception e) { }


//                return RedirectToAction("Index");
//            }

//            return View(SystemDet);
//        }

//        public async Task<ActionResult> Edit(string SYSTEM_DET_KEY)
//        {
//            if (SYSTEM_DET_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            var obj = await db.SystemDet
//                        .Where(p => p.SYSTEM_DET_KEY == SYSTEM_DET_KEY)
//                        .SingleAsync();


//            if (obj == null)
//            {
//                return HttpNotFound();
//            }
//            return View(obj);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Edit([Bind(Include =
//@"SYSTEM_DET_KEY
//,SYSTEM_DET_SERIAL_KEY
//,UNIVERSITY_TYPE
//,SCHOOL_SYSTEM
//,SYSTEM_NAME
//,SYSTEM_TYPE
//,DATA_ID
//,STATIC_DNS
//,STATIC_LEVEL
//,DATABASE_DATA_CODE
//,SORTING
//            ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_SYSTEM_DET SystemDet)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Entry(SystemDet).State = EntityState.Modified;

//                SystemDet.TRX_USER_KEY = UserExtended.GetUserKey(User);
//                SystemDet.SYSTEM_DET_SERIAL_KEY = SystemDet.SYSTEM_DET_SERIAL_KEY + 1;
//                SystemDet.TRX_DATE = ProjectEntities.GetSysDateTime();
//                SystemDet.TRX_USER_SERIAL_KEY = SystemDet.TRX_USER_SERIAL_KEY + 1;

//                await db.SaveChangesAsync();
//                return RedirectToAction("Index");
//            }
//            return View(SystemDet);
//        }

//        // GET: People/Delete/5
//        public async Task<ActionResult> Delete(string SYSTEM_DET_KEY)
//        {
//            if (SYSTEM_DET_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }

//            SYS_SYSTEM_DET SystemDet = await db.SystemDet.FindAsync(SYSTEM_DET_KEY);
//            if (SystemDet == null)
//            {
//                return HttpNotFound();
//            }
//            return View(SystemDet);
//        }

//        // POST: People/Delete/5
//        [HttpPost, ActionName("Delete")]
//        public async Task<ActionResult> DeleteConfirmed(string SYSTEM_DET_KEY)
//        {
//            SYS_SYSTEM_DET SystemDet = await db.SystemDet.FindAsync(SYSTEM_DET_KEY);
//            //db.Castle.RemoveRange(user.Castle);
//            db.SystemDet.Remove(SystemDet);
//            await db.SaveChangesAsync();
//            return RedirectToAction("Index");
//        }

//        //public async Task<ActionResult> CastleIndex()
//        //{
//        //    return View(await db.Castle.ToListAsync());
//        //}

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing)
//            {
//                db.Dispose();
//            }
//            base.Dispose(disposing);
//        }
//    }
}