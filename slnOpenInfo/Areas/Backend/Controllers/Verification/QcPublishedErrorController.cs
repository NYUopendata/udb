using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.ReportBase.FormModel;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using OpenData.ActionFilter;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using SSYS_COMBOBOX_LIST = IP_Web.DataAccess.IP.SSYS_COMBOBOX_LIST;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    [SessionExpireFilter]
    [CreateMenu]
    public class QcPublishedErrorController : Controller
    {
        private ISysSequenceService sysSeq = new SysSequenceService();
        public FormModel<IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST> FormModel { get; }

        public QcPublishedErrorController()
        {
            FormModel = new FormModel<IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST>();
            FormModel.ControllerName = "QcPublishedError";
            FormModel.DisplayForm = "_List";
            FormModel.AddNewForm = "_Create";
            FormModel.EditForm = "_Edit";
            FormModel.DeleteForm = "_Delete";
            FormModel.FormName = "出版品錯誤項目";
            FormModel.IsDetialEditForm = false;
        }

        public ActionResult Index(string UNIVERSITY_KEY)
        {
            ViewBag.UNIVERSITY_KEY = UNIVERSITY_KEY;
            //var ErrorList = db.ErrorList.Where(a => a.TEACHER_QUERY_KEY == TEACHER_QUERY_KEY).OrderBy(a => a.ERROR_ID);

            List<IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST> Errors;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var PaperList = (from pel in db.SYS_PAPER_ERROR_LIST
                                 join c in db.SSYS_COMBOBOX_LIST.Where(c => c.DATA_TYPE == "PAPER_ERROR") on pel.ERROR_ID equals c.DATA_ID
                                 join c1 in db.SSYS_COMBOBOX_LIST.Where(c => c.DATA_TYPE == "CHECK_PAPER") on pel.ERROR_KIND equals c1.DATA_ID
                                 join user in db.SYS_B_USER on pel.TRX_USER_KEY equals user.USER_KEY
                                 where pel.UNIVERSITY_KEY.Equals(UNIVERSITY_KEY)
                                 select new
                                 {
                                     pel.ERROR_KEY,
                                     pel.ERROR_SERIAL_KEY,
                                     pel.UNIVERSITY_KEY,
                                     ERROR_COLUMN = c1.DATA_NAME,
                                     ERROR_ID = c.DATA_NAME,
                                     pel.COMMENT,
                                     pel.ACTIVE,
                                     pel.TRX_DATE,
                                     TRX_USER_KEY = user.USER_NAME,
                                     pel.TRX_USER_SERIAL_KEY
                                 }).AsNoTracking();
                Errors = PaperList.ToList().ConvertAll(item => new IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST()
                {
                    ERROR_KEY = item.ERROR_KEY,
                    ERROR_SERIAL_KEY = item.ERROR_SERIAL_KEY,
                    UNIVERSITY_KEY = item.UNIVERSITY_KEY,
                    ERROR_KIND = item.ERROR_COLUMN,
                    ERROR_ID = item.ERROR_ID,
                    COMMENT = item.COMMENT,
                    ACTIVE = item.ACTIVE,
                    TRX_DATE = item.TRX_DATE,
                    TRX_USER_KEY = item.TRX_USER_KEY,
                    TRX_USER_SERIAL_KEY = item.TRX_USER_SERIAL_KEY
                });
                db.Dispose();
            }

            FormModel.DataList = Errors.ToList().AsPagination(1);
            return PartialView("_Index", FormModel);
        }

        [ChildActionOnly]
        public ActionResult List(string UNIVERSITY_KEY)
        {
            ViewBag.UNIVERSITY_KEY = UNIVERSITY_KEY;
            List<IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST> paperErrorList;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var ErrorList = db.SYS_PAPER_ERROR_LIST.Where(a => a.UNIVERSITY_KEY == UNIVERSITY_KEY).AsNoTracking();
                paperErrorList = ErrorList.ToList();
                db.Dispose();
            }

            FormModel.DataList = paperErrorList.ToList().AsPagination(1);
            return PartialView("_List", FormModel);
        }

        public ActionResult Create(string UNIVERSITY_KEY)
        {
            IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST ErrorList = new IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST();
            ErrorList.UNIVERSITY_KEY = UNIVERSITY_KEY;
            var checkPaper = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_PAPER")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            var paperError = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("PAPER_ERROR")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            ViewBag.ERROR_KIND = new SelectList(checkPaper.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.ERROR_ID = new SelectList(paperError.ToList(), "DATA_ID", "DATA_NAME");
            return PartialView("_Create", ErrorList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ERROR_KEY,ERROR_SERIAL_KEY,UNIVERSITY_KEY,ERROR_KIND,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST ErrorList)
        {
            ErrorList.ERROR_KEY = sysSeq.GetsysKey("SEQ_RPT");
            ErrorList.ERROR_SERIAL_KEY = 1;
            ErrorList.ACTIVE = "Y";
            ErrorList.TRX_DATE = sysSeq.GetSysDateTime();
            ErrorList.TRX_USER_KEY = UserExtended.GetUserKey(User);
            ErrorList.TRX_USER_SERIAL_KEY = 1;

            if (ModelState.IsValid)
            {
                using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
                {
                    db.SYS_PAPER_ERROR_LIST.Add(ErrorList);
                    db.SaveChanges();
                    db.Dispose();
                }
                string url = Url.Action("Index", FormModel.ControllerName, new { UNIVERSITY_KEY = ErrorList.UNIVERSITY_KEY });
                return Json(new { success = true, url = url });

                //return RedirectToAction("Index", new { USER_KEY = Castle.USER_KEY });
            }

            return PartialView("_Create", ErrorList);
        }

        public ActionResult Edit(string ERROR_KEY)
        {
            if (ERROR_KEY == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var checkPaper = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("CHECK_PAPER")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();
            var paperError = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("PAPER_ERROR")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            ViewBag.ERROR_KIND = new SelectList(checkPaper.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.ERROR_ID = new SelectList(paperError.ToList(), "DATA_ID", "DATA_NAME");
            IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST ErrorModel;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                ErrorModel = db.SYS_PAPER_ERROR_LIST.Find(ERROR_KEY);
                db.Dispose();
            }
            if (ErrorModel == null)
            {
                return HttpNotFound();
            }

            return PartialView("_Edit", ErrorModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ERROR_KEY,ERROR_SERIAL_KEY,UNIVERSITY_KEY,ERROR_KIND,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST ErrorList)
        {
            if (ModelState.IsValid)
            {
                using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
                {
                    ErrorList.ERROR_SERIAL_KEY = ErrorList.ERROR_SERIAL_KEY + 1;
                    ErrorList.TRX_USER_KEY = UserExtended.GetUserKey(User);
                    ErrorList.TRX_DATE = sysSeq.GetSysDateTime();
                    ErrorList.TRX_USER_SERIAL_KEY = ErrorList.TRX_USER_SERIAL_KEY + 1;
                    db.Entry(ErrorList).State = EntityState.Modified;
                    db.SaveChanges();
                    db.Dispose();
                }

                string url = Url.Action("Index", FormModel.ControllerName, new { UNIVERSITY_KEY = ErrorList.UNIVERSITY_KEY });
                return Json(new { success = true, url = url });
            }
            return PartialView("_Edit", ErrorList);
        }

        public ActionResult Delete(string ERROR_KEY)
        {
            if (ERROR_KEY == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST errorDeleteModel;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                errorDeleteModel = db.SYS_PAPER_ERROR_LIST.Where(x => x.ERROR_KEY.Equals(ERROR_KEY)).FirstOrDefault();
                db.Dispose();
            }
            if (errorDeleteModel == null)
            {
                return HttpNotFound();
            }
            return PartialView("_Delete", errorDeleteModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string ERROR_KEY)
        {
            string universityKey = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                IP_Web.DataAccess.IP.SYS_PAPER_ERROR_LIST ErrorList = db.SYS_PAPER_ERROR_LIST.Where(x => x.ERROR_KEY.Equals(ERROR_KEY)).FirstOrDefault();
                universityKey = ErrorList.UNIVERSITY_KEY;
                db.SYS_PAPER_ERROR_LIST.Remove(ErrorList);
                db.SaveChanges();
                var errors = db.SYS_PAPER_ERROR_LIST.Where(a => a.UNIVERSITY_KEY == universityKey).ToList();
                db.SaveChanges();
                db.Dispose();
            }
            string url = Url.Action("Index", FormModel.ControllerName, new { UNIVERSITY_KEY = universityKey });
            return Json(new { success = true, url = url });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}