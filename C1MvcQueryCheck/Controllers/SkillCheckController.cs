using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace C1MvcQueryCheck.Controllers
{
//    [Authorize]
//    public class SkillCheckController : Controller
//    {
//        private ProjectEntities db = new ProjectEntities();

//        const int PageSize = 10;

//        public IEnumerable<SYS_RPT_TEACHER_QUERY_TEMP> getdata(string sql, string tableName)
//        {
//            IEnumerable<SYS_RPT_TEACHER_QUERY_TEMP> ds;
//            string strTableName = (tableName == string.Empty) ? "DATA" : tableName;
//            ds = MemoryCache.Cache.Get(sql, tableName, () => db.TeacherQuery.Include(p => p.ErrorList).AsEnumerable());
//            return ds;
//        }

//        public static SelectList PageSizeSelectList()
//        {
//            var pageSizes = new List<string> { "10", "50", "100" };
//            return new SelectList(pageSizes, "Value");
//        }

//        public static SelectList YNSelectList()
//        {
//            var pageSizes = new List<string> { "Y", "N", };
//            return new SelectList(pageSizes, "Value");
//        }
//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        public static SelectList UniversitySelectList()
//        {
//            Dictionary<string, string> districtNames = new Dictionary<string, string>();
//            ProjectEntities db = new ProjectEntities();
//            districtNames.Add("", "請選擇");

//            foreach (SYS_B_UNIVERSITY dr in db.UniversityList.Where(U => U.IMPORT_TYPE == "FIRST").AsNoTracking()
//                    .AsEnumerable())
//            {
//                if (!districtNames.Keys.Contains(dr.UNIVERSITY_ID))
//                    districtNames.Add(dr.UNIVERSITY_ID, dr.UNIVERSITY_NAME);
//            }
//            return new SelectList(districtNames, "Key", "Value"); ;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="Page"></param>
//        /// <param name="PageSize"></param>
//        /// <param name="UNIVERSITY_ID"></param>
//        /// <returns></returns>
//        public async Task<ActionResult> Index(int Page, int PageSize, string UNIVERSITY_ID, string YN)
//        {
//            IPPager customPager = new IPPager();
//            var TeacherQuery = await db.TeacherQuery.AsNoTracking().ToListAsync();
//            if (string.IsNullOrEmpty(UNIVERSITY_ID))
//            {
//                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = TeacherQuery.AsQueryable().Count() };
//                TeacherQuery = TeacherQuery.AsParallel().Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.TEACHER_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();
//            }
//            else
//            {
//                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = TeacherQuery.Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).AsQueryable().Count() };
//                TeacherQuery = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.TEACHER_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

//            }
//            ViewData["customPager"] = customPager;
//            ViewData["Page"] = Page;
//            ViewData["PageSize"] = PageSize;
//            ViewData["ddlUniversity"] = UNIVERSITY_ID;
//            ViewData["ddlYN"] = YN;
//            return View(TeacherQuery);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="PageSize"></param>
//        /// <param name="Page"></param>
//        /// <param name="UNIVERSITY_ID"></param>
//        /// <returns></returns>
//        public async Task<ActionResult> StaticPager(int PageSize, int Page, string UNIVERSITY_ID, string YN)
//        {
//            IPPager customPager = new IPPager();
//            var TeacherQuery = await db.TeacherQuery.AsNoTracking().ToListAsync();
//            if (string.IsNullOrEmpty(UNIVERSITY_ID))
//            {
//                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = TeacherQuery.AsQueryable().Count() };
//                TeacherQuery = TeacherQuery.AsParallel().OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.TEACHER_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

//            }
//            else
//            {
//                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).Count() };
//                TeacherQuery = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.TEACHER_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

//            }
//            ViewData["customPager"] = customPager;
//            ViewData["Page"] = Page;
//            ViewData["PageSize"] = PageSize;
//            ViewData["ddlUniversity"] = UNIVERSITY_ID;
//            ViewData["ddlYN"] = YN;
//            return PartialView("_Grid", TeacherQuery);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="TEACHER_QUERY_KEY"></param>
//        /// <returns></returns>
//        public async Task<ActionResult> Details(string TEACHER_QUERY_KEY)
//        {
//            if (TEACHER_QUERY_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            SYS_RPT_TEACHER_QUERY_TEMP teacher = await db.TeacherQuery.Where(p => p.TEACHER_QUERY_KEY.Equals(TEACHER_QUERY_KEY)).Include(p => p.ErrorList).SingleAsync();
//            if (teacher == null)
//            {
//                return HttpNotFound();
//            }
//            return View(teacher);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="UNIVERSITY_ID"></param>
//        /// <returns></returns>
//        public async Task<ActionResult> AjaxQuery(string UNIVERSITY_ID, string YN)
//        {
//            int Page = 1;
//            var TeacherQuery = await db.TeacherQuery.AsNoTracking().ToListAsync();
//            IPPager customPager = new IPPager { PageIndex = Page, PageSize = 10, ItemTotalCount = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).Count() };
//            TeacherQuery = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.TEACHER_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

//            ViewData["customPager"] = customPager;
//            ViewData["Page"] = Page;
//            ViewData["PageSize"] = PageSize;
//            ViewData["ddlUniversity"] = UNIVERSITY_ID;
//            ViewData["ddlYN"] = YN;
//            return PartialView("_Grid", TeacherQuery);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="TEACHER_QUERY_KEY"></param>
//        /// <param name="Page"></param>
//        /// <param name="PageSize"></param>
//        /// <param name="UNIVERSITY_ID"></param>
//        /// <returns></returns>
//        public async Task<ActionResult> Edit(string TEACHER_QUERY_KEY, int Page, int PageSize, string UNIVERSITY_ID, string YN)
//        {
//            ViewData["Page"] = Page;
//            ViewData["PageSize"] = PageSize;
//            ViewData["ddlUniversity"] = UNIVERSITY_ID;
//            ViewData["ddlYN"] = YN;
//            if (TEACHER_QUERY_KEY == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }




//            var TeacherQuery = await db.TeacherQuery
//                        .Include(p => p.ErrorList)
//                        .Where(p => p.TEACHER_QUERY_KEY == TEACHER_QUERY_KEY)
//                        .SingleAsync();


//            if (TeacherQuery == null)
//            {
//                return HttpNotFound();
//            }
//            return View(TeacherQuery);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="teacher"></param>
//        /// <returns></returns>
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Edit([Bind(Include = @"
//TEACHER_QUERY_KEY,TEACHER_QUERY_SERIAL_KEY
//,UKIND,UTYPE,UNIVERSITY_ID,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
//,DEPARTMENT_ID,DEPARTMENT_NAME
//,REGULAR,POSITION,TRANSFER,RANKNO,RANK
//,TEACHER_NAME,EXPERTISE,WEB_ADDRESS")] SYS_RPT_TEACHER_QUERY_TEMP teacher)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Entry(teacher).State = EntityState.Modified;
//                teacher.ACTIVE = "Y";
//                teacher.TRX_DATE = ProjectEntities.GetSysDateTime();
//                SYS_B_USER user = db.User.AsNoTracking().AsParallel().Where(p => p.USER_NAME.Equals(User.Identity.Name)).Single();
//                teacher.TRX_USER_KEY = user.USER_KEY;
//                teacher.TRX_USER_SERIAL_KEY = 1;
//                await db.SaveChangesAsync();
//                return RedirectToAction("Index", new { Page = ViewData["Page"], PageSize = ViewData["PageSize"], UNIVERSITY_ID = ViewData["ddlUniversity"], YN = ViewData["ddlYN"] });
//            }
//            return View(teacher);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="TEACHER_QUERY_KEY"></param>
//        /// <param name="Page"></param>
//        /// <returns></returns>
//        public ActionResult AjaxCorrect(string TEACHER_QUERY_KEY, int Page)
//        {
//            SYS_B_ERROR_LIST ErrorList = new SYS_B_ERROR_LIST();
//            ErrorList.ERROR_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
//            ErrorList.ERROR_SERIAL_KEY = 1;
//            ErrorList.TEACHER_QUERY_KEY = TEACHER_QUERY_KEY;
//            ErrorList.ERROR_COLUMN = "EXPERTISE";

//            ErrorList.ERROR_ID = "A";
//            ErrorList.COMMENT = "";
//            ErrorList.ACTIVE = "Y";
//            ErrorList.TRX_DATE = ProjectEntities.GetSysDateTime();
//            SYS_B_USER user = db.User.AsNoTracking().Where(p => p.USER_NAME.Equals(User.Identity.Name)).Single();
//            ErrorList.TRX_USER_KEY = user.USER_KEY;
//            db.ErrorList.Add(ErrorList);


//            db.Database.ExecuteSqlCommand("TEACHER_CHECK_STATUS @TEACHER_QUERY_KEY, @CHECK_STATUS", new SqlParameter("@TEACHER_QUERY_KEY", TEACHER_QUERY_KEY),
//    new SqlParameter("@CHECK_STATUS", "Y"));
//            //SYS_RPT_TEACHER_QUERY_TEMP teacher = db.TeacherQuery.AsNoTracking().Where(p => p.TEACHER_QUERY_KEY.Equals(TEACHER_QUERY_KEY)).Single();
//            //teacher.CHECK_STATUS = "Y";
//            //db.Entry(teacher).State = EntityState.Modified;

//            try
//            {
//                // Your code...
//                // Could also be before try if you know the exception occurs in SaveChanges

//                db.SaveChanges();
//            }
//            catch (DbEntityValidationException e)
//            {
//                foreach (var eve in e.EntityValidationErrors)
//                {
//                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
//                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
//                    foreach (var ve in eve.ValidationErrors)
//                    {
//                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
//                            ve.PropertyName, ve.ErrorMessage);
//                    }
//                }
//                throw;
//            }
//            return Json(new { isok = true, Page = Page });
//        }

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