using IP_Web.DataAccess.Heip;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OpenData.Models.ViewModel;
using OpenData.Controllers.Report;
using IP_Web.Service.Student.OpenData;
using OpenData.Models.PageParameter;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System.ViewModel;
using System.Collections;

namespace OpenData.Controllers
{
    [HandleError]
    public class OpenDataController : Controller
    {

        private HEIPEntities HeipDb = new HEIPEntities();
		//private ProjectEntities db = new ProjectEntities();
		
		private Models.ViewModel.BrowseViewModels BrowseView = new Models.ViewModel.BrowseViewModels();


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
            //BrowseView.NOTICE = db.NOTICE.OrderByDescending(p => p.TRX_DATE);
            //學門
            var SYS_DEP_Area = (from stat in HeipDb.OPENDATA_B_SBRD_STAT_ISCED
								where stat.ISCED_LEVEL.Equals("1")
                                select new QUERY_DEP_Area_View
                                {
                                    AREA_ID = stat.ISCED_ID,
                                    AREA_NAME = stat.CHT_NAME,
                                    COMMENT= stat.COMMENT
                                }).Distinct();
            BrowseView.SYS_DEP_Area = SYS_DEP_Area;
            //學類
            var SYS_DEP_Dis = (from stat in HeipDb.OPENDATA_B_SBRD_STAT_ISCED
							   where stat.ISCED_LEVEL.Equals("2")
                               select new QUERY_DEP_Dis_View
                               {
                                   DIS_ID = stat.ISCED_ID,
                                   DIS_NAME = stat.CHT_NAME,
                                   COMMENT = stat.COMMENT
                               }).Distinct();
            BrowseView.SYS_DEP_Dis = SYS_DEP_Dis;
            //學校清單            
            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            
            BrowseView.UNIVERSITY_LIST = from q in (HeipDb.OPENDATA_B_SBRD_UNIVERSITY_MTL
										 .Where(x => allowedUniversityType.Contains(x.UNIVERSITY_TYPE) && x.UNIVERSITY_STATE.Equals("Current")
										  && !x.UNIVERSITY_KEY.Equals("00001476A5D4")
										|| x.UNIVERSITY_GROUP_KEY.Equals("00001476A5D4")
										 )
										
										 .OrderBy(x => x.STAT_UNIVERSITY_ID).AsNoTracking())
                                         select new UniversityListViewModel
                                         {
                                             YEAR = "",
                                             SEMESTER = "",
                                             UNIVERSITY_KEY =(
											 q.UNIVERSITY_GROUP_KEY!="N"? q.UNIVERSITY_GROUP_KEY :q.UNIVERSITY_KEY
											 )
											 ,
                                             UNIVERSITY_ID = q.STAT_UNIVERSITY_ID,
                                             UNIVERSITY_KIND = q.BUILD_TYPE,
                                             UNIVERSITY_TYPE = q.UNIVERSITY_TYPE == "Rel" ? "Reg" : q.UNIVERSITY_TYPE,
                                             UNIVERSITY_NAME = q.UNIVERSITY_CHT_NAME
                                         };

            
            //地區&縣市            
            BrowseView.City_LIST = (from stat in HeipDb.OPENDATA_AREA_SCHOOL_REPORT_VIEW                                          
                                          select new AreaCity
                                          {
                                              CITY_ID = stat.CITY_ID,
                                              CITY_NAME = stat.CITY_NAME
                                          }).Distinct().OrderBy(x => x.CITY_ID).AsNoTracking();

            
            //學制
            var vHeipDb_EDU_SYSTEM = HeipDb.SYS_HEIP_EDU_SYSTEM.OrderBy(x => x.SORTING_CODE);
            var EDU_SYSTEM = (from q in vHeipDb_EDU_SYSTEM
                              select new HeipEduSystemViewModel
                              {
                                  HEIP_EDU_SYSTEM = q.HEIP_EDU_SYSTEM,
                                  HEIP_EDU_SYSTEM_NAME = q.HEIP_EDU_SYSTEM_NAME,
                                  LEVEL = q.LEVEL                                  
                              }).Distinct();
            BrowseView.EDU_SYSTEM_NAME = EDU_SYSTEM.AsNoTracking();


            //全校註冊率
            StatUniversityRegistrationRateService UNIVERSITY_REGISTRATION_RATE = new StatUniversityRegistrationRateService();
			//var REGISTRATION_RATE = UNIVERSITY_REGISTRATION_RATE.FilterExecuting(null).OrderBy(x => x.UNIVERSITY_ID).ToList();

			//	int CurrentYear = REGISTRATION_RATE.Max(x => x.YEAR);

			//全校註冊率取最新年度
			var REGISTRATION_RATE = (from filterdata in UNIVERSITY_REGISTRATION_RATE.FilterExecuting(null)
									where filterdata.YEAR.Equals(UNIVERSITY_REGISTRATION_RATE.FilterExecuting(null).Max(x => x.YEAR)) //&& filterdata.SEMESTER.Equals(2)
								 select filterdata).OrderBy(x => x.UNIVERSITY_ID).ToList();


			BrowseView.UNIVERSITY_REGISTRATION_RATE = REGISTRATION_RATE;


			return View(BrowseView);
        }

        /// <summary>
        /// 校務資料介紹
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [OutputCache(Duration = 3600)]
        public ActionResult Introduction()
        {
            return View();
        }
        /// <summary>
        /// 以地區類別查詢：
        /// 使用者從首頁，點擊地區類別下的縣市連結
        /// </summary>
        /// <returns></returns>        
        public ActionResult SearchSchoolByArea(string City_id, string City_name)
        {
            AreaSchoolViewModel AreaSchoolList = new AreaSchoolViewModel();
            AreaSchoolList.CITY_ID = City_id;
            AreaSchoolList.CITY_NAME = City_name;

            AreaSchoolList.School_List = (from stat in HeipDb.OPENDATA_B_AREA_SCHOOL
										  where stat.CITY_ID.Equals(City_id)
                                          select new UniversityListViewModel
                                          {
                                              YEAR = "",
                                              SEMESTER = "",
                                              UNIVERSITY_KEY= stat.UNIVERSITY_KEY,
                                              UNIVERSITY_ID = stat.UNIVERSITY_ID,
                                              UNIVERSITY_KIND = stat.UNIVERSITY_KIND,                                              
                                              UNIVERSITY_TYPE = stat.UNIVERSITY_TYPE == "Rel" ? "Reg" : stat.UNIVERSITY_TYPE,
                                              UNIVERSITY_NAME = stat.UNIVERSITY_CHT_NAME
                                          }).Distinct().OrderBy(x => x.UNIVERSITY_ID).Where(x => x.UNIVERSITY_TYPE != "Air").AsNoTracking();
                        
            return View(AreaSchoolList);
        }

        /// <summary>
        /// 以學位類別查詢：
        /// 使用者從首頁，點擊學位類別下的學位連結
        /// </summary>
        /// <returns></returns>        
        public ActionResult SearchSchoolByEduSystem(string HEIP_SYSTEM_ID, string HEIP_SYSTEM_NAME)
        {
            EduSystemViewModel EduSystemViewModel = new EduSystemViewModel();

            EduSystemViewModel.EDU_SYSTEM = HEIP_SYSTEM_ID;
            EduSystemViewModel.EDU_SYSTEM_NAME = HEIP_SYSTEM_NAME;
            
            EduSystemViewModel.EduSystem_School_List = (from stat in HeipDb.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
                                                        .Where(x => x.HEIP_SYSTEM_ID.Equals(HEIP_SYSTEM_ID) & x.UNIVERSITY_TYPE_ID != "Air")                                                            
                                                        select new UniversityListViewModel
                                                        {
                                                            YEAR = stat.YEAR.ToString(),
                                                            SEMESTER = stat.SEMESTER.ToString(),
                                                            UNIVERSITY_KEY = stat.UNIVERSITY_KEY,
                                                            UNIVERSITY_ID = stat.UNIVERSITY_ID,
                                                            UNIVERSITY_KIND = stat.BUILD_TYPE_NAME,
                                                            UNIVERSITY_TYPE = stat.UNIVERSITY_TYPE_NAME,
                                                            UNIVERSITY_NAME = stat.UNIVERSITY_NAME
                                                        }).Distinct().OrderBy(x => x.UNIVERSITY_ID).ToList();
            //StatStudentService StatStudent = new StatStudentService();
            //EduSystemViewModel.EduSystem_School_List = (from stat in StatStudent.GetAll()
            //                                            .Where(x => x.HEIP_SYSTEM_ID.Equals(HEIP_SYSTEM_ID) & x.UNIVERSITY_TYPE_ID != "Air")                                                        
            //                                            //where stat.HEIP_SYSTEM_ID.Equals(HEIP_SYSTEM_ID)
            //                                            select new UniversityListViewModel
            //                                            {
            //                                                YEAR = stat.YEAR.ToString(),
            //                                                SEMESTER = stat.SEMESTER.ToString(),
            //                                                UNIVERSITY_ID = stat.UNIVERSITY_ID,
            //                                                UNIVERSITY_KIND = stat.BUILD_TYPE_NAME,
            //                                                UNIVERSITY_TYPE = stat.UNIVERSITY_TYPE_NAME,
            //                                                UNIVERSITY_NAME = stat.UNIVERSITY_NAME
            //                                            }).Distinct().OrderBy(x => x.UNIVERSITY_ID).ToList();
            return View(EduSystemViewModel);
        }

        /// <summary>
        /// 顯示各學校加總型資料        
        /// </summary>
        /// <returns></returns>        
        public ActionResult StatCardList(string CardType, string UNIVERSITY_KEY,string UNIVERSITY_ID, string UNIVERSITY_NAME)
        {
            OpenData_School_Sum School_Sum = new OpenData_School_Sum();
            School_Sum.UNIVERSITY_KEY = UNIVERSITY_KEY;
            School_Sum.UNIVERSITY_ID = UNIVERSITY_ID;
            School_Sum.UNIVERSITY_NAME = UNIVERSITY_NAME;
            //School_Sum.ISCED_ID = ISCED_ID;
            //School_Sum.ISCED_NAME = ISCED_NAME;
            //School_Sum.EDU_SYSTEM = HEIP_SYSTEM_ID;
            //School_Sum.EDU_SYSTEM_NAME = HEIP_SYSTEM_NAME;

            TourParameterRequest Parameter = new TourParameterRequest();
            Parameter.UniversityKey = UNIVERSITY_KEY;
            Parameter.UniversityId = UNIVERSITY_ID;
            Parameter.UniversityName = UNIVERSITY_NAME;
            //Parameter.IscedId = ISCED_ID;
            //Parameter.IscedName = ISCED_NAME;
            //Parameter.EduSystemId = HEIP_SYSTEM_ID;
            //Parameter.EduSystemName = HEIP_SYSTEM_NAME;
            School_Sum.Parameter =ParameterTranslate.Serialize(Parameter);

            return View(School_Sum);
        }

        public ActionResult AreaStatCardList(string CardType, string UNIVERSITY_KEY, string UNIVERSITY_ID, string UNIVERSITY_NAME,string AREA_ID,string AREA_NAME)
        {
            OpenData_School_Sum School_Sum = new OpenData_School_Sum();
            School_Sum.AREA_ID = AREA_ID;
            School_Sum.AREA_NAME = AREA_NAME;
            School_Sum.UNIVERSITY_KEY = UNIVERSITY_KEY;
            School_Sum.UNIVERSITY_ID = UNIVERSITY_ID;
            School_Sum.UNIVERSITY_NAME = UNIVERSITY_NAME;

            TourParameterRequest Parameter = new TourParameterRequest();
            Parameter.AreaId = AREA_ID;
            Parameter.AreaName = AREA_NAME;
            Parameter.UniversityKey = UNIVERSITY_KEY;
            Parameter.UniversityId = UNIVERSITY_ID;
            Parameter.UniversityName = UNIVERSITY_NAME;
            School_Sum.Parameter = ParameterTranslate.Serialize(Parameter);
            return View("StatCardList", School_Sum);
        }

        public ActionResult ISCEDStatCardList(string CardType,string UNIVERSITY_KEY, string UNIVERSITY_ID, string UNIVERSITY_NAME, string ISCED_NAME, string ISCED_ID)
        {
            OpenData_School_Sum School_Sum = new OpenData_School_Sum();
            School_Sum.UNIVERSITY_KEY = UNIVERSITY_KEY;
            School_Sum.UNIVERSITY_ID = UNIVERSITY_ID;
            School_Sum.UNIVERSITY_NAME = UNIVERSITY_NAME;
            School_Sum.ISCED_ID = ISCED_ID;
            School_Sum.ISCED_NAME = ISCED_NAME;
            TourParameterRequest Parameter = new TourParameterRequest();
            Parameter.UniversityKey = UNIVERSITY_KEY;
            Parameter.UniversityId = UNIVERSITY_ID;
            Parameter.UniversityName = UNIVERSITY_NAME;
            Parameter.IscedId = ISCED_ID;
            Parameter.IscedName = ISCED_NAME;
            School_Sum.Parameter = ParameterTranslate.Serialize(Parameter);

            return View("StatCardList",School_Sum);
        }

        public ActionResult EduSystemStatCardList(string CardType, string UNIVERSITY_KEY, string UNIVERSITY_ID, string UNIVERSITY_NAME, string HEIP_SYSTEM_NAME, string HEIP_SYSTEM_ID)
        {
            OpenData_School_Sum School_Sum = new OpenData_School_Sum();
            School_Sum.UNIVERSITY_KEY = UNIVERSITY_KEY;
            School_Sum.UNIVERSITY_ID = UNIVERSITY_ID;
            School_Sum.UNIVERSITY_NAME = UNIVERSITY_NAME;
            School_Sum.EDU_SYSTEM = HEIP_SYSTEM_ID;
            School_Sum.EDU_SYSTEM_NAME = HEIP_SYSTEM_NAME;
            TourParameterRequest Parameter = new TourParameterRequest();
            Parameter.UniversityKey = UNIVERSITY_KEY;
            Parameter.UniversityId = UNIVERSITY_ID;
            Parameter.UniversityName = UNIVERSITY_NAME;
            Parameter.EduSystemId = HEIP_SYSTEM_ID;
            Parameter.EduSystemName = HEIP_SYSTEM_NAME;
            School_Sum.Parameter = ParameterTranslate.Serialize(Parameter);

            return View("StatCardList", School_Sum);
        }
        

        /// <summary>
        /// 處理快速查詢        
        /// </summary>
        /// <returns></returns>        
        //快速查詢學校/系名
        //[HttpPost]
        [ValidateInput(false)]
        //[AjaxValidateAntiForgeryTokenAttribute]
        //[Throttle(TimeUnit = TimeUnit.Minute, Count = 60)]
        public ActionResult AjaxQuery_OLD(string KeyWord)
        {
            OpenData_School_List_ViewModel OpenData_School_List = new OpenData_School_List_ViewModel();
            //OpenData_School_List_ViewModel TempResult = new OpenData_School_List_ViewModel();

            //if (QUERYITEM == "UNINAME")
            //{

            OpenData_School_List.School_List = (from stat in HeipDb.SBRD_UNIVERSITY_MTL
                                                where stat.UNIVERSITY_STATE.Equals("Current") && stat.UNIVERSITY_TYPE != "Air"
                                                select new UniversityListViewModel
                                                {
                                                    UNIVERSITY_KEY = stat.UNIVERSITY_KEY,
                                                    UNIVERSITY_ID = stat.STAT_UNIVERSITY_ID,
                                                    UNIVERSITY_KIND = stat.BUILD_TYPE,
                                                    UNIVERSITY_TYPE = stat.UNIVERSITY_TYPE,
                                                    UNIVERSITY_NAME = stat.UNIVERSITY_CHT_NAME
                                                }).OrderBy(x => x.UNIVERSITY_ID).AsNoTracking();
                //依[學校名稱]取得[學校清單]
                List<string> keywordlist = new List<string>();
                if (!string.IsNullOrEmpty(KeyWord))
                {
                    KeyWord = KeyWord.Trim();
                    for (int i = 0; i < KeyWord.Length; i++)
                    {
                        char[] chs = KeyWord.ToCharArray();
                        keywordlist.Add(chs[i].ToString());
                    }
                }
            if (keywordlist.Count() != 0)
            {
                foreach (var obj in keywordlist)
                {
                    OpenData_School_List.School_List = OpenData_School_List.School_List.Where(u => u.UNIVERSITY_NAME.Contains(obj));
                }
            }
            //var tem = OpenData_School_List.School_List.Where(x => keywordlist.Contains(x.UNIVERSITY_NAME)).ToList();


            return View("~/Views/OpenData/OpenData_School_List.cshtml", OpenData_School_List);
        }


		/// <summary>
		/// 處理快速查詢        
		/// </summary>
		/// <returns>快速查詢學校,20181016更新取IP動態值,20181204 加入高雄三校</returns>  
		[ValidateInput(false)]
		public ActionResult AjaxQuery(string KeyWord)
		{
			OpenData_School_List_ViewModel OpenData_School_List = new OpenData_School_List_ViewModel();
			var UniversityMtl = ContextManager.GetObjectSet(new IP_Web.DataAccess.IP.SBRD_UNIVERSITY_MTL(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).OrderBy(x => x.UNIVERSITY_SERIAL_KEY).AsNoTracking().ToList();

			OpenData_School_List.School_List = (from stat in HeipDb.OPENDATA_B_SBRD_UNIVERSITY_MTL
												where stat.UNIVERSITY_STATE.Equals("Current") && stat.UNIVERSITY_TYPE != "Air"
												 && !stat.UNIVERSITY_KEY.Equals("00001476A5D4")
												|| stat.UNIVERSITY_GROUP_KEY.Equals("00001476A5D4")
												select new UniversityListViewModel
												 {
													UNIVERSITY_KEY = (stat.UNIVERSITY_GROUP_KEY != "N" ? stat.UNIVERSITY_GROUP_KEY : stat.UNIVERSITY_KEY ),
													UNIVERSITY_ID = stat.STAT_UNIVERSITY_ID,
													 UNIVERSITY_KIND = stat.BUILD_TYPE,
													 UNIVERSITY_TYPE = stat.UNIVERSITY_TYPE,
													 UNIVERSITY_NAME = stat.UNIVERSITY_CHT_NAME
												 }).OrderBy(x=>x.UNIVERSITY_ID).AsQueryable().AsNoTracking();

			//依[學校名稱]取得[學校清單]
			List<string> keywordlist = new List<string>();
			if (!string.IsNullOrEmpty(KeyWord))
			{
				KeyWord = KeyWord.Trim();
				for (int i = 0; i < KeyWord.Length; i++)
				{
					char[] chs = KeyWord.ToCharArray();
					keywordlist.Add(chs[i].ToString());
				}
			}
			if (keywordlist.Count() != 0)
			{
				foreach (var obj in keywordlist)
				{
					OpenData_School_List.School_List = OpenData_School_List.School_List.Where(u => u.UNIVERSITY_NAME.Contains(obj));
				}
			}

			return View("~/Views/OpenData/OpenData_School_List.cshtml", OpenData_School_List);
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