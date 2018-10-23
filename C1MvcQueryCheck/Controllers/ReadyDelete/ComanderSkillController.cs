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
    //public class ComanderSkillController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();
    //    // GET: Castle

    //    public ActionResult Index(string OFFICER_KEY)
    //    {
    //        ViewBag.OFFICER_KEY = OFFICER_KEY;
    //        var CastleList = (from ca in db.CommanderSkill
    //                          join c in db.ComboBoxList on ca.SKILL_ID equals c.DATA_ID
    //                          where ca.OFFICER_KEY == OFFICER_KEY
    //                          select new
    //                          {
    //                              ca.SKILL_KEY,
    //                              ca.SKILL_SERIAL_KEY,
    //                              ca.OFFICER_KEY,
    //                              SKILL_ID = c.DATA_NAME,
    //                              ca.NUMBER,
    //                              ca.ACTIVE,
    //                              ca.TRX_DATE,
    //                              ca.TRX_USER_KEY,
    //                              ca.TRX_USER_SERIAL_KEY
    //                          }).ToList();
    //        List<SYS_EMPIRE_OFFICER_SKILL> Skills = CastleList.ToList().ConvertAll<SYS_EMPIRE_OFFICER_SKILL>(item => new SYS_EMPIRE_OFFICER_SKILL()
    //        {
    //            SKILL_KEY = item.SKILL_KEY,
    //            SKILL_SERIAL_KEY = item.SKILL_SERIAL_KEY,
    //            OFFICER_KEY = item.OFFICER_KEY,
    //            SKILL_ID = item.SKILL_ID,
    //            NUMBER = item.NUMBER,
    //            ACTIVE = item.ACTIVE,
    //            TRX_DATE = item.TRX_DATE,
    //            TRX_USER_KEY = item.TRX_USER_KEY,
    //            TRX_USER_SERIAL_KEY = item.TRX_USER_SERIAL_KEY
    //        });

    //        return PartialView("_Index", Skills);
    //    }

    //    [ChildActionOnly]
    //    public ActionResult List(string OFFICER_KEY)
    //    {
    //        ViewBag.OFFICER_KEY = OFFICER_KEY;
    //        var Skill = db.CommanderSkill.Where(a => a.OFFICER_KEY == OFFICER_KEY);

    //        return PartialView("_List", Skill.ToList());
    //    }

    //    public ActionResult Create(string OFFICER_KEY)
    //    {
    //        SYS_EMPIRE_OFFICER_SKILL Skill = new SYS_EMPIRE_OFFICER_SKILL();
    //        Skill.OFFICER_KEY = OFFICER_KEY;
    //        ViewBag.AREA = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "COMMANDER_ATTR"), "DATA_ID", "DATA_NAME");
    //        //ViewBag.CASTLE_TYPE = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "CASTLE_TYPE"), "DATA_ID", "DATA_NAME");
    //        return PartialView("_Create", Skill);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Create([Bind(Include = @"OFFICER_KEY,SKILL_ID,NUMBER")] SYS_EMPIRE_OFFICER_SKILL Skill)
    //    {
    //        Skill.SKILL_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //        Skill.SKILL_SERIAL_KEY = 1;
    //        Skill.ACTIVE = "Y";
    //        Skill.TRX_DATE = ProjectEntities.GetSysDateTime();
    //        Skill.TRX_USER_KEY = "000000000001";
    //        Skill.TRX_USER_SERIAL_KEY = 1;

    //        if (ModelState.IsValid)
    //        {
    //            db.CommanderSkill.Add(Skill);
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ComanderSkill", new { OFFICER_KEY = Skill.OFFICER_KEY });
    //            return Json(new { success = true, url = url });

    //            //return RedirectToAction("Index", new { USER_KEY = Castle.USER_KEY });
    //        }

    //        return PartialView("_Create", Skill);
    //    }

    //    public ActionResult Edit(string SKILL_KEY)
    //    {
    //        if (SKILL_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        //SYS_EMPIRE_CASTLE Castle = db.Castle.Find(CASTLE_KEY);
    //        var Castle = (from ca in db.CommanderSkill
    //                      join c in db.ComboBoxList on ca.SKILL_ID equals c.DATA_ID
    //                      where ca.SKILL_KEY == SKILL_KEY
    //                      select new
    //                      {
    //                          ca.SKILL_KEY,
    //                          ca.SKILL_SERIAL_KEY,
    //                          ca.OFFICER_KEY,
    //                          SKILL_ID = c.DATA_NAME,
    //                          ca.NUMBER,
    //                          ca.ACTIVE,
    //                          ca.TRX_DATE,
    //                          ca.TRX_USER_KEY,
    //                          ca.TRX_USER_SERIAL_KEY
    //                      }).FirstOrDefault();

    //        SYS_EMPIRE_OFFICER_SKILL Castles = new SYS_EMPIRE_OFFICER_SKILL()
    //        {
    //            SKILL_KEY = Castle.SKILL_KEY,
    //            SKILL_SERIAL_KEY = Castle.SKILL_SERIAL_KEY,
    //            OFFICER_KEY = Castle.OFFICER_KEY,
    //            SKILL_ID = Castle.SKILL_ID,
    //            NUMBER = Castle.NUMBER,
    //            ACTIVE = Castle.ACTIVE,
    //            TRX_DATE = Castle.TRX_DATE,
    //            TRX_USER_KEY = Castle.TRX_USER_KEY,
    //            TRX_USER_SERIAL_KEY = Castle.TRX_USER_SERIAL_KEY
    //        };
    //        if (Castle == null)
    //        {
    //            return HttpNotFound();
    //        }

    //        return PartialView("_Edit", Castles);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Edit([Bind(Include = @"OFFICER_KEY,SKILL_SERIAL_KEY,OFFICER_KEY,SKILL_ID,NUMBER,ACTIVE,TRX_USER_KEY")] SYS_EMPIRE_OFFICER_SKILL Skill)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            Skill.SKILL_SERIAL_KEY = Skill.SKILL_SERIAL_KEY + 1;
    //            Skill.TRX_DATE = ProjectEntities.GetsysKey("SEQ_RPT");
    //            Skill.TRX_USER_SERIAL_KEY = Skill.TRX_USER_SERIAL_KEY + 1;
    //            db.Entry(Skill).State = EntityState.Modified;
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ComanderSkill", new { SKILL_KEY = Skill.SKILL_KEY });
    //            return Json(new { success = true, url = url });
    //        }
    //        return PartialView("_Edit", "ComanderSkill");
    //    }

    //    public ActionResult Delete(string SKILL_KEY)
    //    {
    //        if (SKILL_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SYS_EMPIRE_OFFICER_SKILL Skill = db.CommanderSkill.Find(SKILL_KEY);
    //        if (Skill == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return PartialView("_Delete", Skill);
    //    }

    //    [HttpPost, ActionName("Delete")]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult DeleteConfirmed(string SKILL_KEY)
    //    {
    //        SYS_EMPIRE_OFFICER_SKILL Skill = db.CommanderSkill.Find(SKILL_KEY);
    //        string url = Url.Action("Index", "ComanderSkill", new { SKILL_KEY = Skill.SKILL_KEY });

    //        db.CommanderSkill.Remove(Skill);
    //        db.SaveChanges();
    //        return Json(new { success = true, url = url });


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