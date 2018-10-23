using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    public class LinkCheckController : Controller
    {
        private ProjectEntities db = new ProjectEntities();

        // GET: LinkCheck
        public async Task<ActionResult> Index(string UNIVERSITY_ID, string YN, int Page = 1)
        {
            IPPager customPager = new IPPager();
            var Links = await db.Links.AsNoTracking().ToListAsync();
            if (string.IsNullOrEmpty(UNIVERSITY_ID))
            {
                customPager = new IPPager { PageIndex = Page, PageSize = PagerExtension.PageSize, ItemTotalCount = Links.AsQueryable().Count() };
                Links = Links.AsParallel().Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
            }
            else
            {
                customPager = new IPPager { PageIndex = Page, PageSize = PagerExtension.PageSize, ItemTotalCount = Links.Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).AsQueryable().Count() };
                Links = Links.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();

            }

            
            //customPager = new IPPager { PageIndex = Page, PageSize = PagerExtension.PageSize, ItemTotalCount = db.Links.Count() };
            ViewData["customPager"] = customPager;
            ViewData["page"] = Page;
            ViewData["pageSize"] = PagerExtension.PageSize;
            ViewData["ddlUniversity"] = UNIVERSITY_ID;
            ViewData["ddlYN"] = YN;
            return View(Links);
        }

        public async Task<ActionResult> StaticPager(string Filter, int PageSize, int Page, string UNIVERSITY_ID, string YN)
        {
            IPPager customPager = new IPPager();
            var Links = await db.Links.AsNoTracking().ToListAsync();
            if (string.IsNullOrEmpty(UNIVERSITY_ID))
            {
                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = Links.AsQueryable().Count() };
                Links = Links.AsParallel().OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.LINK_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

            }
            else
            {
                customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = Links.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).Count() };
                Links = Links.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.LINK_QUERY_KEY).Skip((Page - 1) * PageSize).Take(PageSize).ToList();

            }

            ViewData["customPager"] = customPager;
            ViewData["page"] = Page;
            ViewData["pageSize"] = PageSize;
            ViewData["ddlUniversity"] = UNIVERSITY_ID;
            ViewData["ddlYN"] = YN;
            return PartialView("_DepartmentLink", Links);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static SelectList UniversitySelectList()
        {
            Dictionary<string, string> districtNames = new Dictionary<string, string>();
            ProjectEntities db = new ProjectEntities();
            districtNames.Add("", "請選擇");

            foreach (SYS_RPT_LINK_QUERY dr in db.Links.AsNoTracking()
                    .AsEnumerable())
            {
                if (!districtNames.Keys.Contains(dr.UNIVERSITY_ID))
                    districtNames.Add(dr.UNIVERSITY_ID, dr.UNIVERSITY_NAME);
            }
            return new SelectList(districtNames, "Key", "Value"); ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="UNIVERSITY_ID"></param>
        /// <returns></returns>
        public async Task<ActionResult> AjaxQuery(string UNIVERSITY_ID, string YN)
        {
            int Page = 1;
            var TeacherQuery = await db.Links.AsNoTracking().ToListAsync();
            IPPager customPager = new IPPager { PageIndex = Page, PageSize = 10, ItemTotalCount = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).Count() };
            TeacherQuery = TeacherQuery.AsParallel().Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).Where(P => P.CHECK_STATUS == YN).OrderBy(p => p.UNIVERSITY_ID).ThenByDescending(P => P.LINK_QUERY_KEY).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();

            ViewData["customPager"] = customPager;
            ViewData["Page"] = Page;
            ViewData["PageSize"] = PagerExtension.PageSize;
            ViewData["ddlUniversity"] = UNIVERSITY_ID;
            ViewData["ddlYN"] = YN;
            return PartialView("_DepartmentLink", TeacherQuery);
        }

        public async Task<ActionResult> Edit(string LINK_QUERY_KEY, int Page, int PageSize, string UNIVERSITY_ID, string YN)
        {
            ViewData["Page"] = Page;
            ViewData["PageSize"] = PageSize;
            ViewData["ddlUniversity"] = UNIVERSITY_ID;
            ViewData["ddlYN"] = YN;
            if (LINK_QUERY_KEY == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }




            var links = await db.Links
                        .Include(p => p.ErrorList)
                        .Where(p => p.LINK_QUERY_KEY == LINK_QUERY_KEY)
                        .SingleAsync();


            if (LINK_QUERY_KEY == null)
            {
                return HttpNotFound();
            }
            return View(links);
        }

        public ActionResult AjaxCorrect(string LINK_QUERY_KEY, int Page)
        {
            SYS_LINK_ERROR_LIST ErrorList = new SYS_LINK_ERROR_LIST();
            ErrorList.ERROR_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
            ErrorList.ERROR_SERIAL_KEY = 1;
            ErrorList.LINK_QUERY_KEY = LINK_QUERY_KEY;
            ErrorList.ERROR_COLUMN = "WEB_ADDRESS";

            ErrorList.ERROR_ID = "LINK_OK";
            ErrorList.COMMENT = "";
            ErrorList.ACTIVE = "Y";
            ErrorList.TRX_DATE = ProjectEntities.GetSysDateTime();
            IP_Web.DataAccess.IP.SYS_B_USER user =  ContextManager.GetObjectSet(new IP_Web.DataAccess.IP.SYS_B_USER(), typeof(IP_Web.DataAccess.IP.SYS_B_USER).Name)
               .Where(x => x.ACTIVE.Equals("Y") && x.USER_NAME.Equals(User.Identity.Name)).AsNoTracking().SingleOrDefault();
            //IP_Web.DataAccess.IP.SYS_B_USER user = db.User.AsNoTracking().Where(p => p.USER_NAME.Equals(User.Identity.Name)).Single();
            ErrorList.TRX_USER_KEY = user.USER_KEY;
            db.ImportErrorList.Add(ErrorList);


            db.Database.ExecuteSqlCommand("WEB_ADDRESS_CHECK_STATUS @LINK_QUERY_KEY, @CHECK_STATUS", new SqlParameter("@LINK_QUERY_KEY", LINK_QUERY_KEY),
    new SqlParameter("@CHECK_STATUS", "Y"));
            //SYS_RPT_TEACHER_QUERY_TEMP teacher = db.TeacherQuery.AsNoTracking().Where(p => p.TEACHER_QUERY_KEY.Equals(TEACHER_QUERY_KEY)).Single();
            //teacher.CHECK_STATUS = "Y";
            //db.Entry(teacher).State = EntityState.Modified;

            try
            {
                // Your code...
                // Could also be before try if you know the exception occurs in SaveChanges

                db.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
            return Json(new { isok = true, Page = Page });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}