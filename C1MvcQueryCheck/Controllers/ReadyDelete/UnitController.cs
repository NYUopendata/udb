using C1MvcQueryCheck.Models;
using System;using C1MvcQueryCheck.Helpers;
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
    public class UnitController : Controller
    {
//        private ProjectEntities db = new ProjectEntities();
//        // GET: Unit
//        public async Task<ActionResult> Index()
//        {
//            return View(await db.Unit.ToListAsync());
//        }

//        public async Task<ActionResult> Details(string ARMY_INFO_KEY)
//        {
//            if (ARMY_INFO_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            SYS_EMPIRE_ARMY_UNIT Unit = await db.Unit.Where(p => p.ARMY_INFO_KEY.Equals(ARMY_INFO_KEY)).SingleAsync();
//            if (Unit == null)
//            {
//                return HttpNotFound();
//            }
//            return View(Unit);
//        }

       

//        // GET: People/Edit/5
//        public async Task<ActionResult> Edit(string ARMY_INFO_KEY)
//        {
//            if (ARMY_INFO_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }




//            var Unit = await db.Unit
//                        .Where(p => p.ARMY_INFO_KEY == ARMY_INFO_KEY)
//                        .SingleAsync();


//            if (Unit == null)
//            {
//                return HttpNotFound();
//            }
//            return View(Unit);
//        }

//        // POST: People/Edit/5
//        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
//        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Edit([Bind(Include = @"ARMY_INFO_KEY,ARMY_INFO_SERIAL_KEY,NAME,UNIT_TYPE,POWER,DEFENCE_MELEE
//            ,DEFENCE_RANGE,LOOTING_CAPACITY,TRAVEL_SPEED,FOOD_CONSUMPTION,COST,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_EMPIRE_ARMY_UNIT unit)
//        {
//            if (ModelState.IsValid)
//            {
//                unit.ARMY_INFO_SERIAL_KEY = unit.ARMY_INFO_SERIAL_KEY + 1;
//                unit.TRX_DATE = ProjectEntities.GetSysDateTime();
//                unit.TRX_USER_SERIAL_KEY = unit.TRX_USER_SERIAL_KEY + 1;
//                db.Entry(unit).State = EntityState.Modified;
//                await db.SaveChangesAsync();
//                return RedirectToAction("Index");
//            }
//            return View(unit);
//        }

//        // GET: People/Create
//        public ActionResult Create()
//        {
//            ViewBag.UNIT_TYPE = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "UNIT_TYPE"), "DATA_ID", "DATA_NAME");
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Create([Bind(Include = "NAME,UNIT_TYPE,POWER,DEFENCE_MELEE,DEFENCE_RANGE,LOOTING_CAPACITY,TRAVEL_SPEED,FOOD_CONSUMPTION,COST")] SYS_EMPIRE_ARMY_UNIT unit)
//        {
//            if (ModelState.IsValid)
//            {
//                unit.ARMY_INFO_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
//                unit.ARMY_INFO_SERIAL_KEY = 1;
//                unit.ACTIVE = "Y";
//                unit.TRX_DATE = ProjectEntities.GetSysDateTime();
//                unit.TRX_USER_KEY = "000000000001";
//                unit.TRX_USER_SERIAL_KEY = 1;
//                db.Unit.Add(unit);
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

//            return View(unit);
//        }

//        // GET: People/Delete/5
//        public async Task<ActionResult> Delete(string ARMY_INFO_KEY)
//        {
//            if (ARMY_INFO_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }

//            SYS_EMPIRE_ARMY_UNIT unit = await db.Unit.FindAsync(ARMY_INFO_KEY);
//            if (unit == null)
//            {
//                return HttpNotFound();
//            }
//            return View(unit);
//        }

//        // POST: People/Delete/5
//        [HttpPost, ActionName("Delete")]
//        public async Task<ActionResult> DeleteConfirmed(string ARMY_INFO_KEY)
//        {
//            SYS_EMPIRE_ARMY_UNIT unit = await db.Unit.FindAsync(ARMY_INFO_KEY);
//            db.Unit.Remove(unit);
//            await db.SaveChangesAsync();
//            return RedirectToAction("Index");
//        }
    }
}