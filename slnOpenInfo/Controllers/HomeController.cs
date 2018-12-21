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
        private IPEntities IpDb = new IPEntities();

        private HEIPEntities HeipDb = new HEIPEntities();

        private ProjectEntities db = new ProjectEntities();

        private BrowseViewModels BrowseView = new BrowseViewModels();

        [CreateMenu]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Notice()
        {
            //公告,日期最大放上面
            SysNoticeService sysNotice = new SysNoticeService();

            IQueryable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll().Where(x => x.WEB_SITE.ToUpper().Contains("OPENDATA")).OrderByDescending(x => x.RPT_SEQ).AsQueryable();

            return View(sysNoticeList);
        }

        //取得公告內容
        [HttpGet]
        [Route("Home/Notice_Content")]
        [ValidateInput(false)]
        public ActionResult Notice_Content(string sNotice_Key)
        {
            //檢查公告編號
            if (sNotice_Key == null)
            {
                //HTTP 400.0 Bad Request
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SysNoticeService sysNotice = new SysNoticeService();
            IEnumerable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll()
                .Where(x => x.NOTICE_KEY == sNotice_Key).AsQueryable();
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