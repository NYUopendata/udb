using System.Linq;
using System.Web.Mvc;
using OpenData.Models.ViewModel;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Helper.PageParameter;
using System.Collections.Generic;
using IP_Web.Domain.Helper.ToruCard;

namespace OpenData.Controllers
{
    [HandleError]
    public class OpenDataController : Controller
    {
        private readonly IUniversityMtlService UniversityMtl = new UniversityMtlService();
        private readonly IStatIscedService StatIsced = new StatIscedService();
        private readonly IAreaSchoolService Area = new AreaSchoolService();
        private readonly IEduSystemService EduSystem = new EduSystemService();
        private readonly IUniversitybyEduSystemService UniversitybyEduSystem = new UniversitybyEduSystemService();
        private readonly IStatUniversityRegistrationRateService UniversityRegistrationRate = new StatUniversityRegistrationRateService();
        private readonly IUniversitybyISCEDService UniversitybyISCED = new UniversitybyISCEDService();
        private readonly ISirdParticipationService SirdParticipation = new SirdParticipationService();
        private readonly IndexViewModel BrowseView = new IndexViewModel();

        /// <summary>
        /// 資訊公開新版首頁
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[OutputCache(Duration = 3600, VaryByParam = "TabPageIndex")]
        //[ValidateAntiForgeryToken]
        public ActionResult Index(string TabPageIndex)
        {
            ViewBag.TabPageIndex = TabPageIndex;
            //學門
            BrowseView.StatISCEDLevel1 = StatIsced.GetISCEDbyLevel(1);
            //學類
            BrowseView.StatISCEDLevel2 = StatIsced.GetISCEDbyLevel(2);
            //學校清單
            BrowseView.UniversityList = UniversityMtl.GetCurrentUniversityList();
            //地區&縣市
            BrowseView.AreaList = Area.GetAreaList();
            //學制
            BrowseView.EduSystem = EduSystem.GetEduSystemList();
            //當年度全校註冊率
            BrowseView.UniversityRegistrationRateList = UniversityRegistrationRate.GetRegistationRate();

            return View(BrowseView);
        }

        /// <summary>
        /// 校務資料介紹
        /// </summary>
        /// <returns></returns>

        public ActionResult ISCEDDetailedList(string ISCEDId)
        {
            StatIscedViewModel TotaISCEDlList = StatIsced.GetISCEDLevelList().Where(x => x.ISCED_ID.Equals(ISCEDId)).FirstOrDefault();
            return View(TotaISCEDlList);
        }

        //學類找學校清單
        public ActionResult FindUniversityByISCED(string ISCED, string DiscplineId, string DiscplineName, string ClassId, string ClassName)
        {
            ViewBag.Dis_ID = DiscplineId;
            ViewBag.Dis_Name = DiscplineName;
            ViewBag.Class_Name = ClassName;
            ViewBag.Class_ID = ClassId;

            UniversitybyISCEDViewModel UniversitybyISCEDViewModel = new UniversitybyISCEDViewModel
            {
                GetFinUniversitybyISCEDList = UniversitybyISCED.GetUniversitybyISCEDList(ClassId)
            };

            return View(UniversitybyISCEDViewModel);
        }

        /// <summary>
        /// 以地區類別查詢：
        /// 使用者從首頁，點擊地區類別下的縣市連結
        /// </summary>
        /// <returns></returns>
        public ActionResult FindUniversityByArea(string City_id, string City_name)
        {
            UniversityByAreaViewModel UniversityByAreaList = new UniversityByAreaViewModel
            {
                UniversityList = Area.GetUniversityListByCityId(City_id)
            };
            UniversityByAreaList.CITY_ID = City_id;
            UniversityByAreaList.CITY_NAME = City_name;

            return View(UniversityByAreaList);
        }

        /// <summary>
        /// 以學位類別查詢：
        /// 使用者從首頁，點擊學位類別下的學位連結
        /// </summary>
        /// <returns></returns>
        public ActionResult FindUniversityByEduSystem(string HEIP_SYSTEM_ID, string HEIP_SYSTEM_NAME)
        {
            UniversitybyEduSystemViewModel UniversityByEduSystemViewModel = new UniversitybyEduSystemViewModel
            {
                GetUniversitybyEduSystemList = UniversitybyEduSystem.GetUniversitybyEduSystemList(HEIP_SYSTEM_ID)
            };
            UniversityByEduSystemViewModel.HEIP_SYSTEM_ID = HEIP_SYSTEM_ID;
            UniversityByEduSystemViewModel.HEIP_SYSTEM_NAME = HEIP_SYSTEM_NAME;

            return View(UniversityByEduSystemViewModel);
        }

        /// <summary>
        /// 顯示各學校加總型資料
        /// </summary>
        /// <returns></returns>
        public ActionResult StatCardList(string CardType, string UNIVERSITY_KEY, string UNIVERSITY_ID, string UNIVERSITY_NAME
            , string AREA_ID, string AREA_NAME, string ISCED_NAME, string ISCED_ID, string HEIP_SYSTEM_NAME, string HEIP_SYSTEM_ID)
        {
            TourParameterRequest Parameter = new TourParameterRequest
            {
                AreaId = AREA_ID,
                AreaName = AREA_NAME,
                UniversityKey = UNIVERSITY_KEY,
                UniversityId = UNIVERSITY_ID,
                UniversityName = UNIVERSITY_NAME,
                IscedId = ISCED_ID,
                IscedName = ISCED_NAME,
                EduSystemId = HEIP_SYSTEM_ID,
                EduSystemName = HEIP_SYSTEM_NAME
            };
            //List<CardModel> CardList = new List<CardModel>();

            return View(Parameter);
        }

        /// <summary>
        /// 處理快速查詢
        /// </summary>
        /// <returns>快速查詢學校,20181016更新取IP動態值,20181204 加入高雄三校,20181204發佈後移除高雄三校</returns>
        [ValidateInput(false)]
        //[AjaxValidateAntiForgeryTokenAttribute]
        //[Throttle(TimeUnit = TimeUnit.Minute, Count = 60)]
        public ActionResult QuickSearch(string KeyWord)
        {
            UniversityMtlViewModel UniversityViewModel = new UniversityMtlViewModel
            {
                GetUniversityMtlList = UniversityMtl.GetUniversityList(KeyWord)
            };

            return View("~/Views/OpenData/UniversityList.cshtml", UniversityViewModel);
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            //filterContext.ExceptionHandled = true;

            //Log the error!!
            //_Logger.Error(filterContext.Exception);

            //Redirect or return a view, but not both.
            //filterContext.Result = RedirectToAction("ErrorPage", "Error",new { status =404, error = filterContext.Exception });
            // OR
            //filterContext.Result = new ViewResult
            //{
            //    ViewName = "~/Views/ErrorHandler/Index.cshtml"
            //};
        }
    }
}