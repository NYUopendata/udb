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
    public class CommanderController : Controller
    {
//        private ProjectEntities db = new ProjectEntities();
//        // GET: EmpireUser
//        [Route]
//        public async Task<ActionResult> Index()
//        {
//            return View(await db.Commander.ToListAsync());
//        }
//        public async Task<ActionResult> Details(string OFFICER_KEY)
//        {
//            if (OFFICER_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            SYS_EMPIRE_OFFICER person = await db.Commander.Where(p => p.OFFICER_KEY.Equals(OFFICER_KEY)).Include(p => p.Skills).SingleAsync();
//            if (person == null)
//            {
//                return HttpNotFound();
//            }
//            return View(person);
//        }

//        // GET: People/Create
//        public ActionResult Create()
//        {
//            ViewBag.USER_ID = new SelectList(db.User, "USER_ID", "USER_NAME");
//            ViewBag.OFFICER_TYPE = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "OFFICER_TYPE"), "DATA_ID", "DATA_NAME");
//            return View();
//        }

//        // GET: People/Edit/5
//        public async Task<ActionResult> Edit(string OFFICER_KEY)
//        {
//            if (OFFICER_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            var person = await db.Commander
//                        .Include(p => p.Skills)
//                        .Where(p => p.OFFICER_KEY == OFFICER_KEY)
//                        .SingleAsync();


//            if (person == null)
//            {
//                return HttpNotFound();
//            }
//            return View(person);
//        }

//        // POST: People/Edit/5
//        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
//        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Edit([Bind(Include = @"OFFICER_KEY,OFFICER_SERIAL_KEY,USER_ID,OFFICER_ID,OFFICER_NAME,OFFICER_TYPE
//,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_EMPIRE_OFFICER user)
//        {
//            if (ModelState.IsValid)
//            {
//                user.OFFICER_SERIAL_KEY = user.OFFICER_SERIAL_KEY + 1;
//                user.TRX_DATE = ProjectEntities.GetSysDateTime();
//                user.TRX_USER_SERIAL_KEY = user.TRX_USER_SERIAL_KEY + 1;
//                db.Entry(user).State = EntityState.Modified;
//                await db.SaveChangesAsync();
//                return RedirectToAction("Index");
//            }
//            return View(user);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Create([Bind(Include = "USER_ID,OFFICER_ID,OFFICER_NAME,OFFICER_TYPE")] SYS_EMPIRE_OFFICER user)
//        {
//            if (ModelState.IsValid)
//            {
//                user.OFFICER_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
//                user.OFFICER_SERIAL_KEY = 1;
//                user.ACTIVE = "Y";
//                user.TRX_DATE = ProjectEntities.GetSysDateTime();
//                user.TRX_USER_KEY = "000000000001";
//                user.TRX_USER_SERIAL_KEY = 1;
//                db.Commander.Add(user);
//                try
//                {
//                    await db.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException e)
//                {
//                    string ErrorMsg = e.Message;
//                }
//                catch (Exception e) { }


//                return RedirectToAction("Index");
//            }

//            return View(user);
//        }

//        // GET: People/Delete/5
//        public async Task<ActionResult> Delete(string OFFICER_KEY)
//        {
//            if (OFFICER_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }

//            SYS_EMPIRE_OFFICER user = await db.Commander.FindAsync(OFFICER_KEY);
//            if (user == null)
//            {
//                return HttpNotFound();
//            }
//            return View(user);
//        }

//        // POST: People/Delete/5
//        [HttpPost, ActionName("Delete")]
//        public async Task<ActionResult> DeleteConfirmed(string OFFICER_KEY)
//        {
//            SYS_EMPIRE_OFFICER user = await db.Commander.FindAsync(OFFICER_KEY);
//            db.CommanderSkill.RemoveRange(user.Skills);
//            db.Commander.Remove(user);
//            await db.SaveChangesAsync();
//            return RedirectToAction("Index");
//        }

//        public async Task<ActionResult> CastleIndex()
//        {
//            return View(await db.CommanderSkill.ToListAsync());
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing)
//            {
//                db.Dispose();
//            }
//            base.Dispose(disposing);
//        }
    }
}