using Infrastructure.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using OpenData.Models;
using OpenData.Models.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers
{
    [HandleError]
    public class OpenDataController : Controller
    {
        private readonly IUniversityMtlService _universityMtl;
        private readonly IStatIscedService _statIsced;
        private readonly IAreaSchoolService _area;
        private readonly IEduSystemService _eduSystem;
        private readonly IUniversitybyEduSystemService _universitybyEduSystem;
        private readonly IStatUniversityRegistrationRateService _universityRegistrationRate;
        private readonly IUniversitybyISCEDService _universitybyISCED;
        private readonly ISirdParticipationService _sirdParticipation;
        private readonly IndexViewModel BrowseView = new IndexViewModel();

        public OpenDataController(
            IUniversityMtlService universityMtlService,
            IStatIscedService statIscedService,
            IAreaSchoolService areaSchoolService,
            IEduSystemService eduSystemService,
            IUniversitybyEduSystemService universitybyEduSystemService,
            IStatUniversityRegistrationRateService universityRegistrationRateService,
            IUniversitybyISCEDService universitybyISCEDService,
            ISirdParticipationService sirdParticipationService)
        {
            _sirdParticipation = sirdParticipationService;
            _universityMtl = universityMtlService;
            _statIsced = statIscedService;
            _area = areaSchoolService;
            _eduSystem = eduSystemService;
            _universitybyEduSystem = universitybyEduSystemService;
            _universityRegistrationRate = universityRegistrationRateService;
            _universitybyISCED = universitybyISCEDService;
        }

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
            BrowseView.StatISCEDLevel1 = _statIsced.GetISCEDbyLevel(1);
            //學類
            BrowseView.StatISCEDLevel2 = _statIsced.GetISCEDbyLevel(2);
            //學校清單
            BrowseView.UniversityList = _universityMtl.GetCurrentUniversityList();
            //地區&縣市
            BrowseView.AreaList = _area.GetAreaList();
            //學制
            BrowseView.EduSystem = _eduSystem.GetEduSystemList();
            //當年度全校註冊率
            BrowseView.UniversityRegistrationRateList = _universityRegistrationRate.GetRegistationRate();

            return View(BrowseView);
        }

        /// <summary>
        /// 校務資料介紹
        /// </summary>
        /// <returns></returns>

        public ActionResult ISCEDDetailedList(string ISCEDId)
        {
            StatIscedViewModel TotaISCEDlList = _statIsced.GetISCEDLevelList().Where(x => x.ISCED_ID.Equals(ISCEDId)).FirstOrDefault();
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
                GetFinUniversitybyISCEDList = _universitybyISCED.GetUniversitybyISCEDList(ClassId)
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
                UniversityList = _area.GetUniversityListByCityId(City_id)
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
                GetUniversitybyEduSystemList = _universitybyEduSystem.GetUniversitybyEduSystemList(HEIP_SYSTEM_ID)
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
            List<StatCard> CardList = new List<StatCard>
            {
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatGraduateStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatOutlandSt udent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="StatForeignStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="StatStudentOverseasHK",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="StatStudentChina",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="StatForeignGraduateStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdProlongedStudyStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdContinuingEducationAndExchangeStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdStudySituationInterscholastic",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdStudySituationMinor",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdStudySituationDoubleMajor",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdJointDualDegreeCase",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdJointDualDegreeStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdJointDualTransnationalDegree",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatDepartmentRegistrationRate",StatCardType=new string[]{"Department" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatSystemRegistrationRate",StatCardType=new string[]{ "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatUniversityRegistrationRate",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatSuspendStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                new StatCard{ ReportType="Student",BuildType="All",ReportName="StatDropOutStudent",StatCardType=new string[]{"University","Department", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="SirdUniversityParticipation",StatCardType=new string[]{"University", "EduSystem" } },
                //new StatCard{ ReportType="Student",BuildType="All",ReportName="StudbUniversityStudentSchoolAttendanceRate",StatCardType=new string[]{"University", "EduSystem" } },

                new StatCard{ ReportType="Teacher",BuildType="All",ReportName="StatRegularTeacher",StatCardType=new string[]{"University", "Department" } },
                new StatCard{ ReportType="Teacher",BuildType="All",ReportName="StatPartTimeTeacher",StatCardType=new string[]{"University", "Department" } },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="StatForeignTeacher",StatCardType=new string[]{"University", "Department" } },
                new StatCard{ ReportType="Teacher",BuildType="All",ReportName="SirdUniversityRegularTeacherClassHour",StatCardType=new string[]{"University"} },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="StatUniversityTeacherStudentRatio",StatCardType=new string[]{"University", "EduSystem" } },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="SirdUniversityFullTeacherLvUpAndRate",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Teacher",BuildType="All",ReportName="SirdEmplotmentCounselor",StatCardType=new string[]{"University" } },
                // new StatCard{ ReportType="Teacher",BuildType="Private",ReportName="MoePrivateUniversityInsideRegularTeacherPayAndRate",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="MoeUniversityOutsideRegularTeacherPayAndRate",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="SirdUniversityOutsideTeacherAndRate",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Teacher",BuildType="All",ReportName="SirdUniversityUnqualifiedAcadDirector",StatCardType=new string[]{"University" } },

                //new StatCard{ ReportType="Research",BuildType="All",ReportName="SirdIndustryCooperativeResearchProjectRatio",StatCardType=new string[]{"University"} },
                new StatCard{ ReportType="Research",BuildType="All",ReportName="SirdIndustryCooperativeResearchProject",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Research",BuildType="All",ReportName="SirdPatentAndAuthorizedCountRatio",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Research",BuildType="All",ReportName="SirdIntellectualPropertyUse",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Research",BuildType="All",ReportName="SirdRegularTeacherSurveyProjectFunds",StatCardType=new string[]{"University" } },

                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdSchoolFeesChargesStandards",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdTuitionTollCollege",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdRequiredElectiveSubjectEarn",StatCardType=new string[]{"University", "Department", "EduSystem" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdGraduateEarn",StatCardType=new string[]{"University" , "Department", "EduSystem" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdCoursesAndRatio",StatCardType=new string[]{"University", "EduSystem" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="StatLibary",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="StatSchoolBuildingsAndArea",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="StatStudentDormitory",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="School",BuildType="All",ReportName="StatAccommodationStatus",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdAssistancesForStudent",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="School",BuildType="All",ReportName="SirdAssistancesForStudentResource",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="MoeTuitionsFeesWavier",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="Private",ReportName="SirdDirectorAndSupervisorList",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="School",BuildType="All",ReportName="SirdIRWebsiteList",StatCardType=new string[]{"University" } },

                new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingCashFlowsStatement",StatCardType=new string[]{"University"} },
                new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingTuitionsFeesIncome",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingBalanceSheet",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingFinanceUrl",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingPublicFinanceRatio",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Public",ReportName="AccountingPublicFinancialStatusFollowUp",StatCardType=new string[]{"University" } },

                new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateCashFlowsStatement",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateTuitionsFeesIncome",StatCardType=new string[]{"University" } },
                new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateBalanceSheet",StatCardType=new string[]{"University" } },
                // new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateFinanceUrl",StatCardType=new string[]{"University" } },

                //new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateIncome",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateCurrentExpenditure",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateCapitalExpenditures",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateFinancialStatusFollowUp",StatCardType=new string[]{"University" } },
                //new StatCard{ ReportType="Finance",BuildType="Private",ReportName="AccountingPrivateBalanceOfPayments",StatCardType=new string[]{"University" } },
            };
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
            StatCardViewModel model = new StatCardViewModel
            {
                CurrentCardType = GetCurrentCardType(Parameter.UniversityId, Parameter.IscedId, Parameter.EduSystemId),
                Parameter = Parameter
            };
            model.IsPublic = _universityMtl.Query(x => x.STAT_UNIVERSITY_ID.Equals(Parameter.UniversityId)).FirstOrDefault().BUILD_TYPE.Equals("Public");
            string[] filterList;
            if (model.IsPublic)
                filterList = new string[] { "All", "Public" };
            else
                filterList = new string[] { "All", "Private" };
            model.CardList = CardList.Where(x => x.StatCardType.Contains(model.CurrentCardType) && filterList.Contains(x.BuildType)).ToList();

            return View(model);
        }

        private string GetCurrentCardType(string universityId, string iscedId, string eduSystemId)
        {
            string cardType = "University";
            if (!universityId.Equals("N"))
            {
                if (!iscedId.Equals("N"))
                {
                    if (!eduSystemId.Equals("N"))
                        cardType = "EduSystem";
                    else
                        cardType = "Department";
                }
                else if (!eduSystemId.Equals("N"))
                    cardType = "EduSystem";
            }
            return cardType;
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
                GetUniversityMtlList = _universityMtl.GetUniversityList(KeyWord)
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