using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using OpenData.ActionFilter;
using OpenData.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace OpenData.Controllers
{
    public class HomeController : Controller
    {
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

        [HttpGet]
        public ActionResult Introduction()
        {
            return View();
        }
    }
}