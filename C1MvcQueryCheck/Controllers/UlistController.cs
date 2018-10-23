using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Common;
using IP_Web.Domain.Common.Interface;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Common;
using IP_Web.Service.Common.Interface;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    public class UlistController : Controller
    {
        //private readonly NoticeService _NoticeService;
        //private readonly DepartmentCodeService _DepartmentCodeService;
        //private readonly BaseViewModel _BaseViewModel;
        public DisplayLayoutModel _DisplayLayoutModel;

        public UlistController(
            NoticeService _NoticeService
            , DepartmentCodeService _DepartmentCodeService
            , AreaService _AreaService
            )
        {
            _DisplayLayoutModel = new DisplayLayoutModel();
            _DisplayLayoutModel.AddViewList(_NoticeService, null);
            _DisplayLayoutModel.AddViewList(_DepartmentCodeService, null);
            _DisplayLayoutModel.AddViewList(_AreaService, null);
        }

        /// <summary>
        /// 首頁
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string ViewName)
        {
            //MethodInfo method = typeof(IViewFactory).GetMethod("CreateView");
            //MethodInfo generic = method.MakeGenericMethod(this._BaseViewModel.GetType());
            //var returnValue = generic.Invoke(_IViewFactory, null);
            //string ip = Request.UserHostAddress;
            return View(_DisplayLayoutModel);
        }

        /// <summary>
        /// 關於一覽表
        /// </summary>
        /// <returns></returns>
        public ActionResult About()
        {
            return View();
        }

        /// <summary>
        /// 網站地圖
        /// </summary>
        /// <returns></returns>
        public ActionResult SiteMap()
        {
            return View();
        }

        /// <summary>
        /// 關於我們
        /// </summary>
        /// <returns></returns>
        public ActionResult Contact()
        {
            return View();
        }

        /// <summary>
        /// 查詢功能
        /// </summary>
        /// <returns></returns>
        public ActionResult Query()
        {
            return View();
        }

        /// <summary>
        /// 學門查詢學校
        /// </summary>
        /// <returns></returns>
        public ActionResult Discipline()
        {
            return View();
        }

        /// <summary>
        /// 地區查詢學校
        /// </summary>
        /// <returns></returns>
        public ActionResult Area()
        {
            return View();
        }

        /// <summary>
        /// 大學校院分布圖
        /// </summary>
        /// <returns></returns>
        public ActionResult UniversityMap()
        {
            return View();
        }

        /// <summary>
        /// 下載
        /// </summary>
        /// <returns></returns>
        public ActionResult Download()
        {
            return View();
        }

        public ActionResult SimpleQuery()
        {
            return View();
        }

        public ActionResult AdvenceQuery()
        {
            return View();
        }
    }
}