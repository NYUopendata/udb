using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using OpenData.ActionFilter;
using OpenData.Helpers;
using OpenData.Models;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using BrowseViewModels = OpenData.Models.BrowseViewModels;

namespace OpenData.Controllers
{
    public class HomeController : Controller
    {
        //private HeipEntities HeipDb = new HeipEntities();
        private HEIPEntities HeipDb = new HEIPEntities();

        private ProjectEntities db = new ProjectEntities();

        private BrowseViewModels BrowseView = new BrowseViewModels();

        [CreateMenu]
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> Notice()
        {
            //公告,日期最大放上面
            //var vNotice_List = await db.NOTICE.OrderByDescending(p => p.TRX_DATE).AsNoTracking().ToListAsync();
            ////var vNotice_List = await HeipDb.SYS_OPENINFO_NOTICE_BOARD.OrderByDescending(p => p.TRX_Date).AsNoTracking().ToListAsync();

            //var vNotice_List = await HeipDb.SYS_OPENINFO_NOTICE_BOARD.OrderByDescending(p => p.TRX_DATE).AsNoTracking().ToListAsync();

            SysNoticeService sysNotice = new SysNoticeService();

            IQueryable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll().Where(x => x.WEB_SITE.ToUpper().Contains("OPENDATA")).OrderByDescending(x => x.RPT_SEQ).AsQueryable();

            var vNotice_List = await (from stat in HeipDb.SYS_OPENINFO_NOTICE_BOARD
                                      select new SYS_NOTICE_BOARD
                                      {
                                          NOTICE_KEY = stat.NOTICE_KEY,
                                          NOTICE_SERIAL_KEY = stat.NOTICE_SERIAL_KEY,
                                          NOTICE_TITLE = stat.NOTICE_TITLE,

                                          CONTENT_TITLE = stat.CONTENT_TITLE,
                                          NOTICE_CONTENT = stat.NOTICE_CONTENT,
                                          REGARDS = stat.REGARDS,
                                          UNIT = stat.UNIT,
                                          TRX_DATE = stat.TRX_DATE.ToString(),
                                          NOTICE_GROUP = stat.NOTICE_GROUP,
                                          FILE_NAME = stat.FILE_NAME,
                                          ACTIVE = stat.ACTIVE,
                                          TRX_USER_KEY = stat.TRX_USER_KEY,
                                          TRX_USER_SERIAL_KEY = stat.TRX_USER_SERIAL_KEY,
                                      }).OrderByDescending(x => x.TRX_DATE).AsNoTracking().ToListAsync();

            //return View(vNotice_List);
            return View(sysNoticeList);
            //return View(BrowseView);
        }

        //取得公告內容
        [HttpGet]
        [Route("Home/Notice_Content")]
        [ValidateInput(false)]
        public async Task<ActionResult> Notice_Content(string sNotice_Key)
        {
            //檢查公告編號
            if (sNotice_Key == null)
            {
                //HTTP 400.0 Bad Request
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //取得公告編號內容
            //var vNotice_Content = await db.NOTICE
            //							.Where(p => p.NOTICE_KEY == sNotice_Key)
            //							.OrderByDescending(p => p.TRX_DATE)
            //							.SingleAsync();

            SysNoticeService sysNotice = new SysNoticeService();

            IEnumerable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll()
                .Where(x => x.NOTICE_KEY == sNotice_Key).AsQueryable();

            //var vNotice_Content = await (from stat in HeipDb.SYS_OPENINFO_NOTICE_BOARD
            //							 .Where(p => p.NOTICE_KEY == sNotice_Key)
            //							 select new SYS_NOTICE_BOARD
            //							 {
            //								 NOTICE_KEY = stat.NOTICE_KEY,
            //								 NOTICE_SERIAL_KEY = stat.NOTICE_SERIAL_KEY,
            //								 NOTICE_TITLE = stat.NOTICE_TITLE,

            //								 CONTENT_TITLE = stat.CONTENT_TITLE,
            //								 NOTICE_CONTENT = stat.NOTICE_CONTENT,
            //								 REGARDS = stat.REGARDS,
            //								 UNIT = stat.UNIT,
            //								 TRX_DATE = stat.TRX_DATE.ToString(),
            //								 NOTICE_GROUP = stat.NOTICE_GROUP,
            //								 FILE_NAME = stat.FILE_NAME,
            //								 ACTIVE = stat.ACTIVE,
            //								 TRX_USER_KEY = stat.TRX_USER_KEY,
            //								 TRX_USER_SERIAL_KEY = stat.TRX_USER_SERIAL_KEY,

            //							 })
            //							 .OrderByDescending(p => p.TRX_DATE).SingleAsync();

            //內容如果是空的,則回傳找不到網頁
            //if (vNotice_Content == null)
            //         {
            //             //HTTP 404.0 HttpNotFound
            //             return HttpNotFound();
            //         }

            //return View(vNotice_Content);
            return View(sysNoticeList);
        }

        //學校異動說明
        public ActionResult Explain_University()
        {
            ViewBag.Message = "學校異動說明";

            return View();
        }

        //計畫緣起
        public ActionResult AboutProject()
        {
            ViewBag.Message = "計畫緣起";

            return View();
        }

        //相關連結
        public ActionResult RelationLink()
        {
            ViewBag.Message = "相關連結";

            return View();
        }

        //資料下載

        //網站導覽
        public ActionResult Sitemap()
        {
            ViewBag.Message = "網站導覽";

            return View();
        }

        //連絡我們
        public ActionResult Contact()
        {
            return View();
        }

        //public ActionResult MyView() //測試 使用get方式取值
        //{
        //    SelectModel m = new SelectModel();
        //    m.Get_Area_test = "Female";
        //    return View(m);
        //}
    }
}