using IP_Web.Domain.Report;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public static class StageList
    {
       public static List<string> FirstStage=> FirstStageReportList();
        public static List<string> FirstStagePublicReport => FirstStagePublicReportList();
        public static List<string> FirstStagePrivateReport => FirstStagePrivateReportList();


       
        public static List<string> FirstStageReportList()
       {
            var check = ConfigurationSettings.AppSettings["Check"];
            var exportList = ConfigurationSettings.AppSettings["ExportList"];
            if (check.Equals("Y"))
                return SingleCheck.ReportList();
            else if (exportList.Equals("all"))
                return AllList();
            else
                return FirstStageList();
         
        }

        private static List<string> AllList()
        {      
            List<string> ReportList = new List<string>() {
                //學生
            "StatStudent",
            "StatUniversityStudent",
            "StatGraduateStudent",
            "StatUniversityGraduateStudent",
            "SirdCollegeGrandPeople",
            "SirdGraudatedMasterAndDoctorateThesis",
            "SirdUniversityGraudatedMasterAndDoctorateThe",
            "StatOutlandStudent",
            "StatForeignStudent",
            "StatStudentOverseasHK",
            "StatStudentChina",
            "StatForeignGraduateStudent108",
            "StatUniversityForeignGraduateStudent108",
            "StatForeignStudentGroupByIdentity",
            "SirdProlongedStudyStudent",
            "SirdContinuingEducationAndExchangeStudent108",
            "SirdStudySituationInterscholastic",
            "SirdStudySituationMinor",
            "SirdStudySituationDoubleMajor",
            "SirdJointDualDegreeCase108",
            "SirdJointDualDegreeStudent108",
            "SirdJointDualTransnationalDegree108",
            "StatDepartmentRegistrationRate",
            "StatSystemRegistrationRate",
            "StatUniversityRegistrationRate",
            "StatSuspendStudent",
            "StatUniversitySuspendStudent",
            "StatDropOutStudent",
            "StatUniversityDropOutStudent",
            "SirdUniversityParticipation",
            "StudbUniversityStudentSchoolAttendanceRate",
            "SirdUniversityGraudatedMasterAndDoctorateThesis",
            "SirdUniversityAdjunctAssistant",
            "SirdUniversityPartTimeStipendSituation",
            "SirdUniversityAdjunctAssistantPaymentAmount",           
            "SirdInternshipSituation",
            "SirdInternshipRightsProtection",


            //教職
            "StatRegularTeacher",
            "StatUniversityRegularTeacher",
            "StatPartTimeTeacher",
            "StatUniversityPartTimeTeacher",
            "StatForeignTeacher",
            "StatForeignTeacherUniversity",
            "SirdRegularTeacherClassHour",
            "SirdUniversityRegularTeacherClassHour",
            "StatUniversityTeacherStudentRatio",
            "StatUniversityRegularTeacherYearRatio",
            "SirdUniversityFullTeacherLvUpAndRate",
            "SirdEmplotmentCounselor",
            "MoePrivateUniversityInsideRegularTeacherPayAndRate",
            "MoeUniversityOutsideRegularTeacherPayAndRate",
            "SirdUniversityOutsideTeacherAndRate",
            "SirdUniversityUnqualifiedAcadDirector",
            "StatUniversityRegularTeacherPreparedByTotal",
            "StatUniversityRegularTeacherPreparedByAge",
            "StatUniversityRegularTeacherPreparedByDegree",
            "StatUniversityPartTimeTeacherHourlyFee",
            "SirdUniversityRetirePrivateSchool",
            "SirdUniversityPartTimeTeacherEmploymentSituation",
            "SirdUniversityPartTimeTeacherNotRehireReasons",
            "SirdUniversityPaymentOfAcademic",
            "SirdPrivateUniversityBackPay",
            "SirdUniversityBasicTeachHours",
            "SirdActualTeachingMoreThanBasicTeachHours",
            "SirdReduceTeachingHours",
            "SirdUniversityReduceTeachingHours",


            //研究
            "SirdIndustryCooperativeResearchProjectRatio",
            "SirdIndustryCooperativeResearchProject",
            "SirdPatentAndAuthorizedCountRatio",
            "SirdIntellectualPropertyUse",
            "SirdRegularTeacherSurveyProjectFunds",
            "SirdDerivatives",
            "SirdSpinOutAndCooperativeEmployees",

            //財務
            "AccountingCashFlowsStatement",
            "AccountingTuitionsFeesIncome",
            "AccountingBalanceSheet",
            "AccountingFinanceUrl",
            "AccountingPublicFinanceRatio",
            "AccountingPublicFinancialStatusFollowUp",
            "AccountingPrivateCashFlowsStatement",
            "AccountingPrivateTuitionsFeesIncome",
            "AccountingPrivateBalanceSheet",
            "AccountingPrivateFinanceUrl",
            "AccountingPrivateFinanceRatio",
            "AccountingPrivateIncome",
            "AccountingPrivateCurrentExpenditure",
            "AccountingPrivateCapitalExpenditures",
            "AccountingPrivateFinancialStatusFollowUp",
            "AccountingPrivateBalanceOfPayments",
            "AccountingPrivateFinanceRatioAndMonitoringIndicator",

            //校務
            "SirdSchoolFeesChargesStandards",
            "SirdTuitionTollCollege",
            "SirdRequiredElectiveSubjectEarn",
            "SirdGraduateEarn",
            "SirdCoursesAndRatio",
            "StatLibary",
            "StatLibaryBookInforMationFunding",
            "StatSchoolBuildingsAndArea",
            "StatStudentDormitory",
            "StatAccommodationStatus",
            "SirdAssistancesForStudent",
            "SirdAssistancesForStudentResource",
            "MoeTuitionsFeesWavier",
            "SirdDirectorAndSupervisorList",
            "SirdIRWebsiteList",
            "SirdSchoolEstablishForeighnLanguageTeaching",
            "SirdMemberOfTheBoardRelativesByBlood"
            };

            return ReportList;
        }


        private static List<string> FirstStageList()
        {
            /* 第一階段檢核清單-表冊名稱
        學1-1.正式學籍在學學生人數-以「系(所)」統計	StatStudent
        學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計	StatUniversityStudent
        學2-1.畢業生-以「系(所)」統計	StatGraduateStudent
        學2-2.畢業生數-以「校(含學制班別)」統計	StatUniversityGraduateStudent
        學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)	SirdCollegeGrandPeople
        學2-4.畢業碩、博士學位論文資料-以「系(所)」統計(每年10月)	"SirdGraudatedMasterAndDoctorateThesis
       *學2-5.畢業碩、博士學位論文資料-以「校(含學制班別)」統計(每年10月)SirdUniversityGraudatedMasterAndDoctorateThesis
        學3-1.境外學位生數及其在學比率-以「系(所)」統計	StatOutlandStudent
        學3-2.外國學生數及其在學比率-以「系(所)」統計	StatForeignStudent
        學3-3.僑生、港澳生數及其在學比率-以「系(所)」統計	StatStudentOverseasHK
        學3-4.大陸學位生數及其在學比率-以「系(所)」統計	StatStudentChina
        學3-5.境外畢業生數-以「系(所)」統計(每年10月) 	StatForeignGraduateStudent108
        學3-6.境外畢業生數-以「校(含學制班別)」統計(每年10月)	StatUniversityForeignGraduateStudent108
        學3-7.境外學位生數(依身份類別呈現)- 以「校(含學制班別)」統計	StatForeignStudentGroupByIdentity
        學5.日間學制本國學生出國進修交流人數-以「系(所)」統計	SirdContinuingEducationAndExchangeStudent108
        學6.修讀校際選課人次-以「系(所)」統計	SirdStudySituationInterscholastic
        學7.修讀輔系人次-以「系(所)」統計	SirdStudySituationMinor
        學8.修讀雙主修人次-以「系(所)」統計	SirdStudySituationDoubleMajor
        學12-1.新生註冊率-以「系(所)」統計	StatDepartmentRegistrationRate
        學12-2.新生註冊率-以「校、學制」統計	StatSystemRegistrationRate
        學12-3.新生註冊率-以「校」統計	StatUniversityRegistrationRate
        學13-1.休學人數-以「系(所)」統計	StatSuspendStudent
        學13-2.休學人數-以「校」統計	StatUniversitySuspendStudent          
        學14-1.退學人數-以「系(所)」統計	StatDropOutStudent
        學14-2.退學人數-以「校」統計	StatUniversityDropOutStudent
        學16.學士班以下就學穩定率-以「校(含學制班別)」統計 StudbUniversityStudentSchoolAttendanceRate	
        學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 SirdUniversityAdjunctAssistant
        學18.學校執行工讀及生活助學金情形-以「校」統計(每年10月) SirdUniversityPartTimeStipendSituation
        學19.兼任助理平均每月支給金額人數統計表-以「校」統計(每年10月) SirdUniversityAdjunctAssistantPaymentAmount
        學20.學生實習情形-以「系(所)」統計(每年10月) SirdInternshipSituation
        學21.學生實習機構及權益保障-以「系(所)」統計(每年 10 月) SirdInternshipRightsProtection
    
        -------------------------------------------------------------------------------------------------------------
        教1-1.專任教師數-以「系(所)」統計	StatRegularTeacher
        教1-2.專任教師數-以「校」統計	StatUniversityRegularTeacher
        教1-3.專任教師數-以「校(編制內外)」統計(每年10月)StatUniversityRegularTeacherPreparedByTotal
        教1-4.專任教師數-以「校(編制內外、年齡組別)」統計(每年10月)StatUniversityRegularTeacherPreparedByAge
        教1-5.專任教師數-以「校(編制內外、學位別)」統計(每年10月)StatUniversityRegularTeacherPreparedByDegree
        教2-1.兼任教師數-以「系(所)」統計	StatPartTimeTeacher
        教2-2.兼任教師數-以「校」統計	StatUniversityPartTimeTeacher
        教3-1.外籍專任教師數-以「系(所)」統計	StatForeignTeacher
        教3-2.外籍專任教師數-以「校」統計	StatForeignTeacherUniversity
        教4-1.專任教師每週授課時數-以「系(所)」統計	SirdRegularTeacherClassHour
        教4-2.專任教師每週授課時數-以「校」統計	SirdUniversityRegularTeacherClassHour
        教8.專、兼任輔導人員數-以「校」統計	SirdEmplotmentCounselor
        教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 MoePrivateUniversityInsideRegularTeacherPayAndRate
        教10.公私立大專校院編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計(每年10月)	MoeUniversityOutsideRegularTeacherPayAndRate
        教11. 編制外專任教師數及其比率-以「校」統計	SirdUniversityOutsideTeacherAndRate
        教12. 學校學術主管不符合聘任資格統計表-以「校」統計	SirdUniversityUnqualifiedAcadDirector
        教13.私立學校兼任教師鐘點費-以「校」統計(每年10月)  StatUniversityPartTimeTeacherHourlyFee
       *教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計(每年10月) SirdUniversityRetirePrivateSchool
        教15.兼任教師聘任情形-以「校」統計(每年10月) SirdUniversityPartTimeTeacherEmploymentSituation
        教16.兼任教師不予再聘理由-以「校」統計(每年10月) SirdUniversityPartTimeTeacherNotRehireReasons
        教17.私立學校調整學術研究加給情形-以「校」統計    SirdUniversityPaymentOfAcademic
        教18.私立學校積欠教師薪資情形-以「校」統計 SirdPrivateUniversityBackPay    
        教19.專任教師基本授課時數-以「校」統計(每年3月、10月) SirdUniversityBasicTeachHours
        教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 SirdActualTeachingMoreThanBasicTeachHours	
        教20-2.專任教師實際授課時數大於規定職級之基本授課時數情形-以「校」統計	 SirdUniversityActualTeachingMoreThanBasicTeachHours
        教21-1.專任教師減授授課時數情形-以「系(所)」統計 SirdReduceTeachingHours
        教21-2.專任教師減授授課時數情形-以「校」統計	 SirdUniversityReduceTeachingHours

       *
      -------------------------------------------------------------------------------------------------------------
            
        研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計	SirdIndustryCooperativeResearchProjectRatio
        研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計	SirdIndustryCooperativeResearchProject
        研6.學校衍生企業-以「校」統計(每年3月) SirdDerivatives
        研7.學校合作企業新事業部門-以「校」統計(每年3月) SirdSpinOutAndCooperativeEmployees
        -------------------------------------------------------------------------------------------------------------
        財1-1.國立學校可用資金、本年度現金增減情形-以「校」統計	AccountingCashFlowsStatement
        財1-2.國立學校學雜費收入占總收入比率-以「校」統計	AccountingTuitionsFeesIncome
        財1-3.國立學校負債占總資產比率-以「校」統計	AccountingBalanceSheet
        財2-1.私立學校可用資金、本學年現金增減情形-以「校」統計	AccountingPrivateCashFlowsStatement
        財2-2.私立學校學雜費收入占總收入比率-以「校」統計	AccountingPrivateTuitionsFeesIncome
        財2-3.私立學校負債占總資產比率-以「校」統計	AccountingPrivateBalanceSheet
        -------------------------------------------------------------------------------------------------------------
        校8.提供學生住宿人數及其比率-以「校」統計	StatStudentDormitory
        校9.提供一年級學生住宿人數及其比率-以「校」統計	StatAccommodationStatus
        校11.學校以「自籌經費」提供學生之助學金額-以「校」統計	SirdAssistancesForStudentResource
        校16.私立學校董事會成員三親等於學校之任職情形-以「校」統計(每年10月) SirdMemberOfTheBoardRelativesByBlood

        -------------------------------------------------------------------------------------------------------------
        */
            List<string> ReportList = new List<string>() {
             //學生
            "StatStudent",
            "StatUniversityStudent",
            "StatGraduateStudent" ,
            "StatUniversityGraduateStudent",
            "SirdCollegeGrandPeople",
            "StatOutlandStudent",
            "StatForeignStudent",
            "StatStudentOverseasHK",
            "StatStudentChina",
            "StatForeignGraduateStudent108",
            "StatUniversityForeignGraduateStudent108",
            "StatForeignStudentGroupByIdentity",
            "SirdContinuingEducationAndExchangeStudent108",
            "SirdStudySituationInterscholastic",
            "SirdStudySituationMinor",
            "SirdStudySituationDoubleMajor",
            "StatDepartmentRegistrationRate",
            "StatSystemRegistrationRate",
            "StatUniversityRegistrationRate",
            "StatSuspendStudent",
            "StatUniversitySuspendStudent",
            "StatDropOutStudent",
            "StatUniversityDropOutStudent",
            "StudbUniversityStudentSchoolAttendanceRate",
            "SirdUniversityAdjunctAssistant",
            "SirdUniversityPartTimeStipendSituation",
            "SirdUniversityAdjunctAssistantPaymentAmount",
            "SirdGraudatedMasterAndDoctorateThesis", //2020 新表
            "SirdUniversityGraudatedMasterAndDoctorateThesis", //2020 新表
            "SirdInternshipSituation",
            "SirdInternshipRightsProtection",

            //教職
            "StatRegularTeacher",
            "StatUniversityRegularTeacher",
            "StatPartTimeTeacher",
            "StatUniversityPartTimeTeacher",
            "StatForeignTeacher",
            "StatForeignTeacherUniversity",
            "SirdRegularTeacherClassHour",
            "SirdUniversityRegularTeacherClassHour",
            "SirdEmplotmentCounselor",
            "MoePrivateUniversityInsideRegularTeacherPayAndRate",
            "MoeUniversityOutsideRegularTeacherPayAndRate",
            "SirdUniversityOutsideTeacherAndRate",
            "SirdUniversityUnqualifiedAcadDirector",

            "StatUniversityRegularTeacherPreparedByAge",
            "StatUniversityRegularTeacherPreparedByTotal",
            "StatUniversityRegularTeacherPreparedByDegree",
            "StatUniversityPartTimeTeacherHourlyFee",

            "SirdUniversityPaymentOfAcademic",
            "SirdPrivateUniversityBackPay",
            "SirdUniversityBasicTeachHours",
            "SirdActualTeachingMoreThanBasicTeachHours",
            "SirdUniversityActualTeachingMoreThanBasicTeachHours",
            "SirdReduceTeachingHours",
            "SirdUniversityReduceTeachingHours",
            "SirdUniversityRetirePrivateSchool",
            "SirdUniversityPartTimeTeacherEmploymentSituation",
            "SirdUniversityPartTimeTeacherNotRehireReasons",

            //研究
            "SirdIndustryCooperativeResearchProjectRatio",
            "SirdIndustryCooperativeResearchProject",
            "SirdDerivatives",
            "SirdSpinOutAndCooperativeEmployees",

            //財務
            "AccountingCashFlowsStatement",
            "AccountingTuitionsFeesIncome",
            "AccountingBalanceSheet",
            "AccountingPrivateCashFlowsStatement",
            "AccountingPrivateTuitionsFeesIncome",
            "AccountingPrivateBalanceSheet",

            //校務
            "StatStudentDormitory",
            "StatAccommodationStatus",
            "SirdAssistancesForStudentResource",
            "SirdMemberOfTheBoardRelativesByBlood",

            };

            return ReportList;
        }
       public static List<string> FirstStagePublicReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("MoePrivateUniversityInsideRegularTeacherPayAndRate");
            ReportList.Remove("AccountingPrivateCashFlowsStatement");
            ReportList.Remove("AccountingPrivateTuitionsFeesIncome");
            ReportList.Remove("AccountingPrivateBalanceSheet");
            ReportList.Remove("StatUniversityPartTimeTeacherHourlyFee");
            ReportList.Remove("MoePrivateUniversityInsideRegularTeacherPayAndRate");
            ReportList.Remove("SirdUniversityRetirePrivateSchool");
            ReportList.Remove("SirdUniversityPaymentOfAcademic");
            ReportList.Remove("SirdPrivateUniversityBackPay");
            ReportList.Remove("SirdMemberOfTheBoardRelativesByBlood");
            return ReportList;
        }

        private static List<string> FirstStagePrivateReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("AccountingCashFlowsStatement");
            ReportList.Remove("AccountingTuitionsFeesIncome");
            ReportList.Remove("AccountingBalanceSheet");
            return ReportList;
        }
    }
}
