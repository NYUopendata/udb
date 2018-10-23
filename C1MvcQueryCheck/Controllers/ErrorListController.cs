using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    //[Authorize]
    //public class ErrorListController : Controller
    //{
        
    //    private ProjectEntities db = new ProjectEntities();
        
    //    public ActionResult Index(string TEACHER_QUERY_KEY)
    //    {
    //        ViewBag.DATA_TYPE = TEACHER_QUERY_KEY;
    //        //var ErrorList = db.ErrorList.Where(a => a.TEACHER_QUERY_KEY == TEACHER_QUERY_KEY).OrderBy(a => a.ERROR_ID);

    //        var ErrorList = (from ca in db.ErrorList
    //                         join c in db.ComboBoxList.Where(c => c.DATA_TYPE == "SKILL_ERROR_CODE") on ca.ERROR_ID equals c.DATA_ID
    //                         join c1 in db.ComboBoxList.Where(c => c.DATA_TYPE == "CHECK_COLUMN") on ca.ERROR_COLUMN equals c1.DATA_ID
    //                         join u in db.User on ca.TRX_USER_KEY equals u.USER_KEY
    //                         where ca.TEACHER_QUERY_KEY == TEACHER_QUERY_KEY
    //                          select new
    //                          {
    //                              ca.ERROR_KEY,
    //                              ca.ERROR_SERIAL_KEY,
    //                              ca.TEACHER_QUERY_KEY,
    //                              ERROR_COLUMN = c1.DATA_NAME,
    //                              ERROR_ID = c.DATA_NAME,
    //                              ca.COMMENT,
    //                              ca.ACTIVE,
    //                              ca.TRX_DATE,
    //                              TRX_USER_KEY=u.USER_NAME,
    //                              ca.TRX_USER_SERIAL_KEY
    //                          }).ToList();
    //        List<SYS_B_ERROR_LIST> Errors = ErrorList.ToList().ConvertAll<SYS_B_ERROR_LIST>(item => new SYS_B_ERROR_LIST()
    //        {
    //            ERROR_KEY = item.ERROR_KEY,
    //            ERROR_SERIAL_KEY = item.ERROR_SERIAL_KEY,
    //            TEACHER_QUERY_KEY = item.TEACHER_QUERY_KEY,
    //            ERROR_COLUMN = item.ERROR_COLUMN,
    //            ERROR_ID = item.ERROR_ID,
    //            COMMENT = item.COMMENT,
    //            ACTIVE = item.ACTIVE,
    //            TRX_DATE = item.TRX_DATE,
    //            TRX_USER_KEY = item.TRX_USER_KEY,
    //            TRX_USER_SERIAL_KEY = item.TRX_USER_SERIAL_KEY
    //        });

    //        return PartialView("_Index", Errors.ToList());
    //    }

    //    [ChildActionOnly]
    //    public ActionResult List(string TEACHER_QUERY_KEY)
    //    {
    //        ViewBag.DATA_TYPE = TEACHER_QUERY_KEY;
    //        var ErrorList = db.ErrorList.Where(a => a.TEACHER_QUERY_KEY == TEACHER_QUERY_KEY);

    //        return PartialView("_List", ErrorList.ToList());
    //    }

    //    public ActionResult Create(string TEACHER_QUERY_KEY)
    //    {
    //        SYS_B_ERROR_LIST ErrorList = new SYS_B_ERROR_LIST();
    //        ErrorList.TEACHER_QUERY_KEY = TEACHER_QUERY_KEY;
    //        ViewBag.ERROR_COLUMN = new SelectList(db.ComboBoxList.OrderBy(a=>a.SORTING_CODE).Where(a => a.DATA_TYPE == "CHECK_COLUMN"), "DATA_ID", "DATA_NAME");
    //        ViewBag.ERROR_ID = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "SKILL_ERROR_CODE"), "DATA_ID", "DATA_NAME");
    //        return PartialView("_Create", ErrorList);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Create([Bind(Include = "ERROR_KEY,ERROR_SERIAL_KEY,TEACHER_QUERY_KEY,ERROR_COLUMN,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_ERROR_LIST ErrorList)
    //    {
    //        ErrorList.ERROR_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //        ErrorList.ERROR_SERIAL_KEY = 1;
    //        ErrorList.ACTIVE = "Y";
    //        ErrorList.TRX_DATE = ProjectEntities.GetSysDateTime();
    //        ErrorList.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //        ErrorList.TRX_USER_SERIAL_KEY = 1;
            
            
    //        if (ModelState.IsValid)
    //        {
    //            db.ErrorList.Add(ErrorList);
    //            SYS_RPT_TEACHER_QUERY_TEMP teacher = db.TeacherQuery.AsParallel().Where(p => p.TEACHER_QUERY_KEY.Equals(ErrorList.TEACHER_QUERY_KEY)).Single();
    //            db.Entry(teacher).State = EntityState.Modified;
                
    //            teacher.CHECK_STATUS = "Y";
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ErrorList", new { TEACHER_QUERY_KEY = ErrorList.TEACHER_QUERY_KEY });
    //            return Json(new { success = true, url = url });

    //            //return RedirectToAction("Index", new { USER_KEY = Castle.USER_KEY });
    //        }

    //        return PartialView("_Create", ErrorList);
    //    }

    //    public ActionResult Edit(string ERROR_KEY)
    //    {
    //        if (ERROR_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        ViewBag.ERROR_COLUMN = new SelectList(db.ComboBoxList.OrderBy(a => a.SORTING_CODE).Where(a => a.DATA_TYPE == "CHECK_COLUMN"), "DATA_ID", "DATA_NAME");
    //        ViewBag.ERROR_ID = new SelectList(db.ComboBoxList.Where(a => a.DATA_TYPE == "SKILL_ERROR_CODE"), "DATA_ID", "DATA_NAME");
    //        SYS_B_ERROR_LIST ErrorList = db.ErrorList.Find(ERROR_KEY);
    //        if (ErrorList == null)
    //        {
    //            return HttpNotFound();
    //        }

    //        return PartialView("_Edit", ErrorList);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public ActionResult Edit([Bind(Include = "ERROR_KEY,ERROR_SERIAL_KEY,TEACHER_QUERY_KEY,ERROR_COLUMN,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_ERROR_LIST ErrorList)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            ErrorList.ERROR_SERIAL_KEY = ErrorList.ERROR_SERIAL_KEY + 1;
    //            ErrorList.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            ErrorList.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            ErrorList.TRX_USER_SERIAL_KEY = ErrorList.TRX_USER_SERIAL_KEY + 1;
    //            db.Entry(ErrorList).State = EntityState.Modified;
    //            db.SaveChanges();

    //            string url = Url.Action("Index", "ErrorList", new { TEACHER_QUERY_KEY = ErrorList.TEACHER_QUERY_KEY });
    //            return Json(new { success = true, url = url });
    //        }
    //        return PartialView("_Edit", ErrorList);
    //    }

    //    public ActionResult Delete(string ERROR_KEY)
    //    {
    //        if (ERROR_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SYS_B_ERROR_LIST ErrorList = db.ErrorList.Find(ERROR_KEY);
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
    //        SYS_B_ERROR_LIST ErrorList = db.ErrorList.Find(ERROR_KEY);
    //        string teacherkey = ErrorList.TEACHER_QUERY_KEY;
    //        string url = Url.Action("Index", "ErrorList", new { TEACHER_QUERY_KEY = ErrorList.TEACHER_QUERY_KEY });

    //        db.ErrorList.Remove(ErrorList);
    //        db.SaveChanges();
    //        var errors = db.ErrorList.Where(a => a.TEACHER_QUERY_KEY == teacherkey).ToList();
    //        if(errors.AsParallel().Count()==0)
    //        {
    //            SYS_RPT_TEACHER_QUERY_TEMP teacher = db.TeacherQuery.AsParallel().Where(p => p.TEACHER_QUERY_KEY.Equals(teacherkey)).Single();
    //            teacher.CHECK_STATUS = "N";
    //            db.Entry(teacher).State = EntityState.Modified;
    //        }
    //        db.SaveChanges();
    //        return Json(new { success = true, url = url });


    //    }
    //}
}