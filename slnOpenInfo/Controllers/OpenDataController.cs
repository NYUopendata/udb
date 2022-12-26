using Infrastructure.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using OpenData.Models;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
            string pattern_parentheses_left = "[(]";      
            string replacement_left = "-";    
         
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
            BrowseView.EduSystem = _eduSystem.GetEduSystemList().Select(x => new EduSystemViewModel() {
                EDU_SYSTEM_KE = x.EDU_SYSTEM_KE,
                SORTING_CODE = x.SORTING_CODE,
                EDU_SYSTEM_SERIAL_KEY=x.EDU_SYSTEM_SERIAL_KEY,
                HEIP_EDU_SYSTEM = x.HEIP_EDU_SYSTEM,
                HEIP_EDU_SYSTEM_NAME = Regex.Replace(x.HEIP_EDU_SYSTEM_NAME, pattern_parentheses_left, replacement_left).Replace(")", ""),
                LEVEL=x.LEVEL,
                BASIC_EDU_SYSTEM=x.BASIC_EDU_SYSTEM
            }) ;
            //當年度全校註冊率
            BrowseView.UniversityRegistrationRateList = _universityRegistrationRate.GetRegistationRate();
            ViewBag.CrrentYear = _universityRegistrationRate.GetRegistationRate().Select(x => x.YEAR).FirstOrDefault();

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
                new StatCard("First","All","Student","StatStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","StatGraduateStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","StatOutlandStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","StatForeignStudent",new string[]{"University","Department", "EduSystem" }){  },
                new StatCard("First","All","Student","StatStudentOverseasHK",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","StatStudentChina",new string[]{"University","Department", "EduSystem" } ),
                new StatCard("First","All","Student","StatForeignGraduateStudent108",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","SirdProlongedStudyStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","SirdContinuingEducationAndExchangeStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","SirdStudySituationInterscholastic",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","SirdStudySituationMinor",new string[]{"University","Department", "EduSystem" }),
                new StatCard("First","All","Student","SirdStudySituationDoubleMajor",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","SirdJointDualDegreeCase108",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","SirdJointDualDegreeStudent108",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","SirdJointDualTransnationalDegree108",new string[]{"University" }),
                new StatCard("First","All","Student","StatDepartmentRegistrationRate",new string[]{"Department" }),
                new StatCard("First","All","Student","StatSystemRegistrationRate",new string[]{ "EduSystem" }),
                new StatCard("First","All","Student","StatUniversityRegistrationRate",new string[]{"University" }),
                new StatCard("Second","All","Student","StatSuspendStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","StatDropOutStudent",new string[]{"University","Department", "EduSystem" }),
                new StatCard("Second","All","Student","SirdUniversityParticipation",new string[]{"University", "EduSystem" }),
                new StatCard("First","All","Student","StudbUniversityStudentSchoolAttendanceRate",new string[]{"University", "EduSystem" }),
                new StatCard("First","All","Student","SirdInternshipSituation",new string[]{"University"/* , "Department", "EduSystem"*/  }),
                //new StatCard("First","All","Student","SirdInternshipRightsProtection",new string[]{"University", "Department", "EduSystem" }),

                new StatCard("First", "All","Teacher","StatRegularTeacher",new string[]{"University", "Department" }),
                new StatCard("First","All","Teacher","StatPartTimeTeacher",new string[]{"University", "Department" }),
                new StatCard("First","All","Teacher","StatForeignTeacher",new string[]{"University", "Department" }),
                new StatCard("First","All","Teacher","SirdUniversityRegularTeacherClassHour",new string[]{"University"}),
                new StatCard("Second","All","Teacher","StatUniversityTeacherStudentRatio",new string[]{"University", "EduSystem" }),
                new StatCard("Second","All","Teacher","SirdUniversityFullTeacherLvUpAndRate",new string[]{"University" }),
                new StatCard("First","All","Teacher","SirdEmplotmentCounselor",new string[]{"University" }),
                new StatCard("First","Private","Teacher","MoePrivateUniversityInsideRegularTeacherPayAndRate",new string[]{"University" }),
                new StatCard("First","All","Teacher","MoeUniversityOutsideRegularTeacherPayAndRate",new string[]{"University" }),
                new StatCard("First","All","Teacher","SirdUniversityOutsideTeacherAndRate",new string[]{"University" }),
                new StatCard("First","All","Teacher","SirdUniversityUnqualifiedAcadDirector",new string[]{"University" }),
                new StatCard("First","Private","Teacher","StatUniversityPartTimeTeacherHourlyFee",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdUniversityRetirePrivateSchool",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdUniversityPartTimeTeacherEmploymentSituation",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdUniversityPartTimeTeacherNotRehireReasons",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdUniversityPaymentOfAcademic",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdPrivateUniversityBackPay",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdUniversityBasicTeachHours",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdActualTeachingMoreThanBasicTeachHours",new string[]{"University", "Department" }),
                //new StatCard("First","All","Teacher","SirdUniversityActualTeachingMoreThanBasicTeachHours",new string[]{"University" }),
                //new StatCard("First","All","Teacher","SirdReduceTeachingHours",new string[]{"University", "Department" }),
                //new StatCard("First","All","Teacher","SirdUniversityReduceTeachingHours",new string[]{"University" }),

                new StatCard("First","All","Research","SirdIndustryCooperativeResearchProjectRatio",new string[]{"University"}),
                new StatCard("First","All","Research","SirdIndustryCooperativeResearchProject",new string[]{"University" }),
                new StatCard("Second","All","Research","SirdPatentAndAuthorizedCountRatio",new string[]{"University" }),
                new StatCard( "Second","All","Research","SirdIntellectualPropertyUse",new string[]{"University" }),
                new StatCard( "Second", "All",  "Research","SirdRegularTeacherSurveyProjectFunds",new string[]{"University" }),
                new StatCard( "First", "All",  "Research","SirdDerivatives",new string[]{"University" }),
                new StatCard( "First", "All",  "Research","SirdSpinOutAndCooperativeEmployees",new string[]{"University" }),

                new StatCard( "Second","All","School","SirdSchoolFeesChargesStandards",new string[]{"University" }),
                new StatCard( "Second","All","School","SirdTuitionTollCollege",new string[]{"University" }),
                new StatCard( "Second","All","School","SirdRequiredElectiveSubjectEarn",new string[]{"University", "Department", "EduSystem" }),
                new StatCard("Second", "All","School","SirdGraduateEarn",new string[]{"University" , "Department", "EduSystem" }),
                new StatCard("Second","All","School","SirdCoursesAndRatio",new string[]{"University", "EduSystem" }),
                new StatCard("Second", "All","School","StatLibary",new string[]{"University" }),
                new StatCard("Second", "All","School","StatSchoolBuildingsAndArea",new string[]{"University" }),
                new StatCard("First", "All","School","StatStudentDormitory",new string[]{"University" }),
                new StatCard( "First","All","School","StatAccommodationStatus",new string[]{"University" }),
                new StatCard( "Second","All","School","SirdAssistancesForStudent",new string[]{"University" }),
                new StatCard( "First","All","School","SirdAssistancesForStudentResource",new string[]{"University" }),
                new StatCard( "Second","All","School","MoeTuitionsFeesWavier",new string[]{"University" }),
                new StatCard( "Second","Private","School","SirdDirectorAndSupervisorList",new string[]{"University" }),
                new StatCard( "Second","All","School","SirdIRWebsiteList",new string[]{"University" }),
                new StatCard( "First","All","School","SirdSchoolEstablishForeighnLanguageTeaching",new string[]{"University" , "Department", "EduSystem"}),
                new StatCard( "First","Private","School","SirdMemberOfTheBoardRelativesByBlood",new string[]{"University" }),

                new StatCard( "First","Public","Finance","AccountingCashFlowsStatement",new string[]{"University"}),
                new StatCard( "First","Public","Finance","AccountingTuitionsFeesIncome",new string[]{"University" }),
                new StatCard( "First","Public","Finance","AccountingBalanceSheet",new string[]{"University" }),
                new StatCard( "Second","Public","Finance","AccountingFinanceUrl",new string[]{"University" }),
                new StatCard( "Second","Public","Finance","AccountingPublicFinanceRatio",new string[]{"University" }),
                new StatCard( "Second","Public","Finance","AccountingPublicFinancialStatusFollowUp",new string[]{"University" }),
                new StatCard( "First","Private","Finance","AccountingPrivateCashFlowsStatement",new string[]{"University" }),
                new StatCard( "First","Private","Finance","AccountingPrivateTuitionsFeesIncome",new string[]{"University" }),
                new StatCard( "First","Private","Finance","AccountingPrivateBalanceSheet",new string[]{"University" }),
                 new StatCard( "Second","Private","Finance","AccountingPrivateFinanceUrl",new string[]{"University" }),
                new StatCard( "Second","Private","Finance","AccountingPrivateIncome",new string[]{"University" }),
                new StatCard( "Second","Private","Finance","AccountingPrivateCurrentExpenditure",new string[]{"University" }),
                new StatCard( "Second","Private","Finance","AccountingPrivateCapitalExpenditures",new string[]{"University" }),
                new StatCard( "Second","Private","Finance","AccountingPrivateFinancialStatusFollowUp",new string[]{"University" }),
                new StatCard( "Second","Private","Finance","AccountingPrivateBalanceOfPayments",new string[]{"University" }),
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
            model.IsPublic = _universityMtl.Query(x => x.STAT_UNIVERSITY_ID.Equals(Parameter.UniversityId,StringComparison.CurrentCulture)).FirstOrDefault().BUILD_TYPE.Equals("Public", StringComparison.CurrentCulture);
            string[] filterList;
            if (model.IsPublic)
                filterList = new string[] { "All", "Public" };
            else
                filterList = new string[] { "All", "Private" };
            model.CardList = CardList.Where(x => x.StatCardType.Contains(model.CurrentCardType) && filterList.Contains(x.BuildType) ).ToList();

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