using Infrastructure.Helper.Log;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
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
        private readonly ISysNoticeService _sysNotice;
  

        public HomeController(
            ISysNoticeService sysNoticeService)
        {            
            _sysNotice = sysNoticeService;
        }

        public ActionResult Notice()
        {
            //公告,日期最大放上面
            SysNoticeViewModel SysNoticeViewModel = new SysNoticeViewModel();
            SysNoticeViewModel.SysNoticeList = _sysNotice.GetSysNoticeList();

            return View(SysNoticeViewModel);
        }

        //取得公告內容
        [HttpGet]
        [Route("udata/Home/Notice_Content")]
        [ValidateInput(false)]
        //[LogActionFilterAttribute(UserID = "Notice")]
        public ActionResult Notice_Content(string sNotice_Key)
        {
            //檢查公告編號
            if (sNotice_Key == null)
            {
                //HTTP 400.0 Bad Request
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SysNoticeViewModel sysNoticeViewModel = new SysNoticeViewModel();
            sysNoticeViewModel.SysNoticeKeyList = _sysNotice.GetSysNoticeList(sNotice_Key);
            ViewBag.Title = sysNoticeViewModel.SysNoticeKeyList.ToArray()[0].NOTICE_TITLE;
            return View(sysNoticeViewModel);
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