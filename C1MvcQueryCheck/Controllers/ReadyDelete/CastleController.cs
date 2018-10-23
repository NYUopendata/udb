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
    public class CastleController : Controller
    {
        //private ProjectEntities db = new ProjectEntities();
        //// GET: Castle
        //[Route("Castle")]
        //[Route("Castle/{USER_KEY}")]
        //public ActionResult Index(string USER_KEY)
        //{
        //    ViewBag.USER_KEY = USER_KEY;
        //    var CastleList = (from ca in db.Castle
        //                  join c in db.ComboBoxList on ca.AREA equals c.DATA_ID
        //                  join c1 in db.ComboBoxList on ca.CASTLE_TYPE equals c1.DATA_ID
        //                  where ca.USER_KEY == USER_KEY
        //                  select new
        //                  {
        //                      ca.CASTLE_KEY,
        //                      ca.CASTLE_SERIAL_KEY,
        //                      ca.USER_KEY,
        //                      AREA = c.DATA_NAME,
        //                      CASTLE_TYPE = c1.DATA_NAME,
        //                      ca.CASTLE_NAME,
        //                      ca.COORDINATES_X,
        //                      ca.COORDINATES_Y,
        //                      ca.FOOD_OUTPUT,
        //                      ca.STONE_OUTPUT,
        //                      ca.WOOD_OUTPUT,
        //                      ca.ACTIVE,
        //                      ca.TRX_DATE,
        //                      ca.TRX_USER_KEY,
        //                      ca.TRX_USER_SERIAL_KEY
        //                  }).ToList();
        //    List<SYS_EMPIRE_CASTLE> Castles = CastleList.ToList().ConvertAll<SYS_EMPIRE_CASTLE>(item => new SYS_EMPIRE_CASTLE()
        //    {
        //       CASTLE_KEY=  item.CASTLE_KEY,
        //       CASTLE_SERIAL_KEY=item.CASTLE_SERIAL_KEY,
        //       USER_KEY=item.USER_KEY,
        //       AREA=item.AREA,
        //       CASTLE_TYPE=item.CASTLE_TYPE,
        //       CASTLE_NAME=item.CASTLE_NAME,
        //       COORDINATES_X=item.COORDINATES_X,
        //       COORDINATES_Y=item.COORDINATES_Y,
        //       FOOD_OUTPUT=item.FOOD_OUTPUT,
        //       STONE_OUTPUT=item.STONE_OUTPUT,
        //       WOOD_OUTPUT=item.WOOD_OUTPUT,
        //       ACTIVE=item.ACTIVE,
        //       TRX_DATE=item.TRX_DATE,
        //       TRX_USER_KEY=item.TRX_USER_KEY,
        //       TRX_USER_SERIAL_KEY=item.TRX_USER_SERIAL_KEY
        //    });

        //    return PartialView("_Index", Castles);
        //}

        //[ChildActionOnly]
        //public ActionResult List(string USER_KEY)
        //{
        //    ViewBag.USER_KEY = USER_KEY;
        //    var Castle = db.Castle.Where(a => a.USER_KEY == USER_KEY);

        //    return PartialView("_List", Castle.ToList());
        //}

        //public ActionResult Create(string USER_KEY)
        //{
        //    SYS_EMPIRE_CASTLE Castle = new SYS_EMPIRE_CASTLE();
        //    Castle.USER_KEY = USER_KEY;
        //    ViewBag.AREA = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "AREA"), "DATA_ID", "DATA_NAME");
        //    ViewBag.CASTLE_TYPE = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "CASTLE_TYPE"), "DATA_ID", "DATA_NAME");
        //    return PartialView("_Create", Castle);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create([Bind(Include = "USER_KEY,AREA,CASTLE_TYPE,CASTLE_NAME,COORDINATES_X,COORDINATES_Y,FOOD_OUTPUT,WOOD_OUTPUT,STONE_OUTPUT")] SYS_EMPIRE_CASTLE Castle)
        //{
        //    Castle.CASTLE_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
        //    Castle.CASTLE_SERIAL_KEY = 1;
        //    Castle.ACTIVE = "Y";
        //    Castle.TRX_DATE = ProjectEntities.GetSysDateTime();
        //    Castle.TRX_USER_KEY = "000000000001";
        //    Castle.TRX_USER_SERIAL_KEY = 1;

        //    if (ModelState.IsValid)
        //    {
        //        db.Castle.Add(Castle);
        //        db.SaveChanges();

        //        string url = Url.Action("Index", "Castle", new { USER_KEY = Castle.USER_KEY });
        //        return Json(new { success = true, url = url });

        //        //return RedirectToAction("Index", new { USER_KEY = Castle.USER_KEY });
        //    }

        //    return PartialView("_Create", Castle);
        //}

        //public ActionResult Edit(string CASTLE_KEY)
        //{
        //    if (CASTLE_KEY == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    //SYS_EMPIRE_CASTLE Castle = db.Castle.Find(CASTLE_KEY);
        //    var Castle = (from ca in db.Castle
        //                      join c in db.ComboBoxList on ca.AREA equals c.DATA_ID
        //                      join c1 in db.ComboBoxList on ca.CASTLE_TYPE equals c1.DATA_ID
        //                      where ca.CASTLE_KEY == CASTLE_KEY
        //                      select new
        //                      {
        //                          ca.CASTLE_KEY,
        //                          ca.CASTLE_SERIAL_KEY,
        //                          ca.USER_KEY,
        //                          AREA = c.DATA_NAME,
        //                          CASTLE_TYPE = c1.DATA_NAME,
        //                          ca.CASTLE_NAME,
        //                          ca.COORDINATES_X,
        //                          ca.COORDINATES_Y,
        //                          ca.FOOD_OUTPUT,
        //                          ca.STONE_OUTPUT,
        //                          ca.WOOD_OUTPUT,
        //                          ca.ACTIVE,
        //                          ca.TRX_DATE,
        //                          ca.TRX_USER_KEY,
        //                          ca.TRX_USER_SERIAL_KEY
        //                      }).FirstOrDefault();

        //    SYS_EMPIRE_CASTLE Castles= new SYS_EMPIRE_CASTLE()
        //    {
        //        CASTLE_KEY = Castle.CASTLE_KEY,
        //        CASTLE_SERIAL_KEY = Castle.CASTLE_SERIAL_KEY,
        //        USER_KEY = Castle.USER_KEY,
        //        AREA = Castle.AREA,
        //        CASTLE_TYPE = Castle.CASTLE_TYPE,
        //        CASTLE_NAME = Castle.CASTLE_NAME,
        //        COORDINATES_X = Castle.COORDINATES_X,
        //        COORDINATES_Y = Castle.COORDINATES_Y,
        //        FOOD_OUTPUT = Castle.FOOD_OUTPUT,
        //        STONE_OUTPUT = Castle.STONE_OUTPUT,
        //        WOOD_OUTPUT = Castle.WOOD_OUTPUT,
        //        ACTIVE = Castle.ACTIVE,
        //        TRX_DATE = Castle.TRX_DATE,
        //        TRX_USER_KEY = Castle.TRX_USER_KEY,
        //        TRX_USER_SERIAL_KEY = Castle.TRX_USER_SERIAL_KEY
        //    };
        //    if (Castle == null)
        //    {
        //        return HttpNotFound();
        //    }

        //    return PartialView("_Edit", Castles);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit([Bind(Include = "CASTLE_KEY,USER_KEY,AREA,CASTLE_TYPE,CASTLE_NAME,COORDINATES_X,COORDINATES_Y,FOOD_OUTPUT,WOOD_OUTPUT,STONE_OUTPUT,ACTIVE,TRX_USER_KEY")] SYS_EMPIRE_CASTLE Castle)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        Castle.CASTLE_SERIAL_KEY = Castle.CASTLE_SERIAL_KEY + 1;
        //        Castle.TRX_DATE = ProjectEntities.GetsysKey("SEQ_RPT");
        //        Castle.TRX_USER_SERIAL_KEY = Castle.TRX_USER_SERIAL_KEY + 1;
        //        db.Entry(Castle).State = EntityState.Modified;
        //        db.SaveChanges();

        //        string url = Url.Action("Index", "Castle", new { USER_KEY = Castle.USER_KEY });
        //        return Json(new { success = true, url = url });
        //    }
        //    return PartialView("_Edit", Castle);
        //}

        //public ActionResult Delete(string CASTLE_KEY)
        //{
        //    if (CASTLE_KEY == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    SYS_EMPIRE_CASTLE Castle = db.Castle.Find(CASTLE_KEY);
        //    if (Castle == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return PartialView("_Delete", Castle);
        //}

        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public ActionResult DeleteConfirmed(string CASTLE_KEY)
        //{
        //    SYS_EMPIRE_CASTLE Castle = db.Castle.Find(CASTLE_KEY);
        //    string url = Url.Action("Index", "Castle", new { USER_KEY = Castle.USER_KEY });
            
        //    db.Castle.Remove(Castle);
        //    db.SaveChanges();
        //    return Json(new { success = true, url = url });
            

        //}
        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        db.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}
    }
}