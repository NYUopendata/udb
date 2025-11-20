using NPOI.SS.UserModel;
using System.Data;

namespace ImportExcel
{
    internal class Procedure
    {
        public struct OpenData
        {
            public struct System
            {
                public const string UniversityUserUpdate = "UniversityUserUpdate";
                public const string UniversityContactNotification = "UniversityContactNotification";
            }

            public struct Student
            {
                public struct Stat
                {
                    /// <summary>
                    /// 統計處大專校院學生人數資料(含畢業生)
                    /// </summary>
                    public const string STAT_STUDENT_STATISTICS = "STAT_STUDENT_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院境外學位生數(含畢業生)：外籍生、僑生、港澳生、陸生
                    /// </summary>
                    public const string STAT_FOREIGN_STUDENT_STATISTICS = "STAT_FOREIGN_STUDENT_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院各學系(所、學位學程)新生註冊率
                    /// </summary>
                    public const string STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS = "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院各學制新生註冊率
                    /// </summary>
                    public const string STAT_SYSTEM_REGISTRATION_RATE_STATISTICS = "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院全校性新生註冊率
                    /// </summary>
                    public const string STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS = "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院學生休學人數以校統計
                    /// </summary>
                    public const string STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS = "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院學生休學人數
                    /// </summary>
                    public const string STAT_SUSPEND_STUDENT_STATISTICS = "STAT_SUSPEND_STUDENT_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院學生退學人數以校統計
                    /// </summary>
                    public const string STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS = "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";

                    /// <summary>
                    /// 統計處大專校院學生退學人數
                    /// </summary>
                    public const string STAT_DROP_OUT_STUDENT_STATISTICS = "STAT_DROP_OUT_STUDENT_STATISTICS";

                    public const string StatStudentRetentionRateStatistics = "StatStudentRetentionRateStatistics";
                }

                public struct HedbAndTvedb
                {
                    /// <summary>
                    /// 本國學生出國進修、交流明細表
                    /// </summary>
                    public const string SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS = "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS";

                    /// <summary>
                    ///  修讀「雙聯學制」學生人數統計表
                    /// </summary>
                    public const string SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS = "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS";

                    /// <summary>
                    /// 跨國合作雙聯學制
                    /// </summary>
                    public const string SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION = "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION";

                    /// <summary>
                    /// 學生修習「校際選課、輔系、雙主修、學分學程」人數統計表
                    /// </summary>
                    public const string SIRD_STUDY_SITUATION_STATISTICS = "SIRD_STUDY_SITUATION_STATISTICS";

                    public const string SIRD_DELAY_GRADUATION_STATISTICS = "SIRD_DELAY_GRADUATION_STATISTICS";

                    /// <summary>
                    /// 學校學生住宿狀況表
                    /// </summary>
                    public const string SIRD_ACCOMMODATION_STATUS = "SIRD_ACCOMMODATION_STATUS";

                    /// <summary>
                    /// 大專校院弱勢學生助學計畫之其他助學措施人次統計表
                    /// </summary>
                    public const string SIRD_ASSISTANCES_FOR_STUDENT = "SIRD_ASSISTANCES_FOR_STUDENT";

                    /// <summary>
                    /// 日間學制學士班(含副學士)一年級入學新生來源表
                    /// </summary>
                    public const string SirdFreshmanSourceStatistics = "SirdFreshmanSourceStatistics";

                    /// <summary>
                    /// 在學學生參與競賽、論文出版等成效
                    /// </summary>
                    public const string SirdParticipationStatisticscs = "SirdParticipationStatisticscs";

                    /// <summary>
                    /// 高教日間學士班以下學生校外實習情形
                    /// </summary>
                    public const string SirdStudentOutSideSchoolTraining = "SirdStudentOutSideSchoolTraining";

                    /// <summary>
                    /// 學生輔導情形
                    /// </summary>
                    public const string SirdStudentCounselingAndGuidance = "SirdStudentCounselingAndGuidance";

                    /// <summary>
                    /// 畢業授予學位之中英文名稱及人數表
                    /// </summary>
                    public const string SirdCollegeGrandPeopleStatisticsAndDegreeInfo = "SirdCollegeGrandPeopleStatisticsAndDegreeInfo";

                    /// <summary>
                    /// 畢業碩、博士學位論文資料
                    /// </summary>
                    public const string SirdGraudatedMasterAndDoctorateThesis = "SirdGraudatedMasterAndDoctorateThesis";

                    /// <summary>
                    /// 學生修讀程式設計課程情形
                    /// </summary>
                    public const string SirdStudyProgramingSituation = "SirdStudyProgramingSituation";
                }

                public struct Moe
                {
                    public const string MoePartTimeStudentAssistant = "MoePartTimeStudentAssistant";

                    public const string MoePartTimeStudentAssistantImplementation = "MoePartTimeStudentAssistantImplementation";

                    public const string MoePartTimeStudentAssistantAvgSalary = "MoePartTimeStudentAssistantAvgSalary";

                    public const string StudentInternshipInstitution = nameof(StudentInternshipInstitution);
                    public const string StudentInternshipSituation = nameof(StudentInternshipSituation);
                }

                public struct StuDB
                {
                    public const string StatStudentRetentionRate = "StatStudentRetentionRate";

                    public const string StudbFllowUpOfStudentStatus = "StudbFllowUpOfStudentStatus";

                    public const string StudbFllowUpOfDropOutStudent = "StudbFllowUpOfDropOutStudent";
                    public const string StudbStudentStatistics = "StudbStudentStatistics";
                }
            }

            public struct Teacher
            {
                public struct HedbAndTvedb
                {
                    /// <summary>
                    /// 專兼任教師
                    /// </summary>
                    public const string SIRD_TEACHER_STATISTICS = "SIRD_TEACHER_STATISTICS";

                    /// <summary>
                    /// 輔導人員統計表
                    /// </summary>
                    public const string SIRD_EMPLOYMENT_COUNSELOR = "SIRD_EMPLOYMENT_COUNSELOR";

                    /// <summary>
                    /// 編制內專任教師平均支給數額與公立學校支給數額比較表
                    /// </summary>
                    public const string SirdUniversityOutsideTeachingStaffPayAndRate = "SirdUniversityOutsideTeachingStaffPayAndRate";

                    /// <summary>
                    /// 編制外專任教師平均支給數額與公立學校支給數額比較表
                    /// </summary>
                    public const string SirdUniversityOutsideTechnicianPayAndRate = "SirdUniversityOutsideTechnicianPayAndRate";

                    /// <summary>
                    /// 編制外專任教師數及其比率
                    /// </summary>
                    public const string SirdUniversityOutsideTeacherAndRate = "SirdUniversityOutsideTeacherAndRate";

                    /// <summary>
                    /// 專任研究人員及博士後研究人員表
                    /// </summary>
                    public const string SirdUniversityRegularResearchers = "SirdUniversityRegularResearchers";

                    /// <summary>
                    /// 專任教師升等通過人數及其通過比率
                    /// </summary>
                    public const string SirdRegularTeacherPromotionStatistics = "SirdRegularTeacherPromotionStatistics";

                    /// <summary>
                    /// 私立學校兼任教師鐘點費
                    /// </summary>
                    public const string SirdPartTimeTeacherHourlyFare = "SirdPartTimeTeacherHourlyFare";

                    /// <summary>
                    /// 專任教師積欠薪資情形
                    /// </summary>
                    public const string SirdFullTimeTeacherArrears = "SirdFullTimeTeacherArrears";
                }

                public struct Stat
                {
                    /// <summary>
                    /// 大專校院校別專兼任教師數以校統計
                    /// </summary>
                    public const string STAT_UNIVERSITY_TEACHER_STATISTICS = "STAT_UNIVERSITY_TEACHER_STATISTICS";

                    /// <summary>
                    /// 大專校院校別專兼任教師數
                    /// </summary>
                    public const string STAT_TEACHER_STATISTICS = "STAT_TEACHER_STATISTICS";

                    /// <summary>
                    /// 大專校院校別專任外籍教師數
                    /// </summary>
                    public const string STAT_FOREIGN_TEACHER_STATISTICS = "STAT_FOREIGN_TEACHER_STATISTICS";

                    /// <summary>
                    /// 大專校院近3年專任教師數增減比率
                    /// </summary>
                    public const string STAT_REGULAR_TEACHER_GROWTH_RATE = "STAT_REGULAR_TEACHER_GROWTH_RATE";

                    /// <summary>
                    /// 專、兼任教師類別統計表
                    /// </summary>
                    public const string StatUniversityTeacherType = "StatUniversityTeacherType";

                    public const string StatUniversityTeacherStudentRatio = "StatUniversityTeacherStudentRatio";

                    /// <summary>
                    /// 專、兼任教師新版整合
                    /// </summary>
                    public const string StatTeacherIntegation = "StatTeacherIntegation";

                    /// <summary>
                    /// 教師流水號
                    /// </summary>
                    public const string StatTeacherSerialNumber = "StatTeacherSerialNumber";
                }

                public struct Moe
                {
                    public const string MoeNonRegularTeacherAvgSalary = "MoeNonRegularTeacherAvgSalary";

                    public const string MoeNonRegularTeacherStatistics = "MoeNonRegularTeacherStatistics";

                    /// <summary>
                    /// 學校學術主管不符合聘任資格統計表
                    /// </summary>
                    public const string SirdUniversityUnqualifiedAcadDirector = "SirdUniversityUnqualifiedAcadDirector";

                    public const string MoePartTimeTeacherEmploymentSituation = "MoePartTimeTeacherEmploymentSituation";

                    public const string RegularTeacherReducingTeachingHours = nameof(RegularTeacherReducingTeachingHours);

                    public const string RegularTeacherTeachingHoursGreaterThanRules = nameof(RegularTeacherTeachingHoursGreaterThanRules);

                    public const string RegularTeacherTeachingHours = nameof(RegularTeacherTeachingHours);

                    public const string PaymentOfAcademic = nameof(PaymentOfAcademic);

                    public const string PrivateUniversityBackPay = nameof(PrivateUniversityBackPay);

                    public const string PartTimeTeacherNotRehireReason = nameof(PartTimeTeacherNotRehireReason);

                    public const string PartTimeTeacherRecruitment = nameof(PartTimeTeacherRecruitment);

                    public const string WorkingAfterRetirement = nameof(WorkingAfterRetirement);

                    public const string StatTeacherTeachingRatio = nameof(StatTeacherTeachingRatio);
                }
            }

            public struct School
            {
                public struct HedbAndTvedb
                {
                    /// <summary>
                    /// 系所專業必、選修實際開設學分數統計表
                    /// </summary>
                    public const string SIRD_COMPULSORY_COURSE_CREDITS = "SIRD_COMPULSORY_COURSE_CREDITS";

                    /// <summary>
                    /// 畢業學分結構表
                    /// </summary>
                    public const string SIRD_GRADUATE_CREDIT_STRUCTURE = "SIRD_GRADUATE_CREDIT_STRUCTURE";

                    /// <summary>
                    /// 私立學校董事、監察人名單及其任期資訊
                    /// </summary>
                    public const string SirdDirectorAndSupervisorList = "SirdDirectorAndSupervisorList";

                    /// <summary>
                    /// 學校課程、採購及校務資訊公開網址
                    /// </summary>
                    public const string SirdOpenDataWebSiteList = "SirdOpenDataWebSiteList";

                    /// <summary>
                    /// 本國籍日間學士班以下學費、雜費收費基準
                    /// </summary>
                    public const string SirdSchoolFeesChargesStandards = "SirdSchoolFeesChargesStandards";

                    /// <summary>
                    /// 學校開設全英/外語學程授課人數統計
                    /// </summary>
                    public const string ForeignLanguageTeacherAndStudent = "ForeignLanguageTeacherAndStudent";
                }

                public struct Stat
                {
                    /// <summary>
                    /// 日間學士班以下學費、雜費收費基準-以「學院」統計
                    /// </summary>
                    public const string MOE_TUITION_FEE_STANDARD = "MOE_TUITION_FEE_STANDARD";

                    /// <summary>
                    /// 大專校院學校提供一年級學生住宿人數及其比例
                    /// </summary>
                    public const string STAT_ACCOMMODATION_STATUS = "STAT_ACCOMMODATION_STATUS";

                    /// <summary>
                    /// 圖書館統計
                    /// </summary>
                    public const string STAT_UNIVERSITY_LIBEARY = "STAT_UNIVERSITY_LIBEARY";

                    /// <summary>
                    /// 近3年(學年度)學校購買圖書資料費及其每生平均經費
                    /// </summary>
                    public const string STAT_UNIVERSITY_LIBEARY_AVG_FEE = "STAT_UNIVERSITY_LIBEARY_AVG_FEE";

                    /// <summary>
                    /// 大專校院校舍及校地面積
                    /// </summary>
                    public const string STAT_UNIVERSITY_AREA_OF_LAND = "STAT_UNIVERSITY_AREA_OF_LAND";
                }

                public struct Moe
                {
                    /// <summary>
                    /// 校務類8.就學優待減免學雜費補助統計表
                    /// </summary>
                    public const string MOE_TUITION_REMISSION = "MOE_TUITION_REMISSION";

                    public const string TuitionAndMiscellaneousFeesExemption = "TuitionAndMiscellaneousFeesExemption";

                    public const string MoeLectureInfo = "MoeLectureInfo";

                    public const string MemberOfTheBoardRelativeByBlood = nameof(MemberOfTheBoardRelativeByBlood);
                }
            }

            public struct Research
            {
                public struct HedbAndTvedb
                {
                    /// <summary>
                    /// 學校承接各單位資助「產學合作」計畫經費
                    /// </summary>
                    public const string SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT = "SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT";

                    // <summary>
                    /// 專利、新品種、授權件數表
                    /// </summary>
                    public const string SIRD_RESEARCH_AUTHORIZATION_STATISTIC = "SIRD_RESEARCH_AUTHORIZATION_STATISTICS";

                    /// <summary>
                    /// 各種智慧財產權衍生運用總金額表
                    /// </summary>
                    public const string SIRD_INTELLECTUAL_PROPERTY_STATISTICS = "SIRD_INTELLECTUAL_PROPERTY_STATISTICS";

                    /// <summary>
                    /// 專任教師承接學術研究計畫成效統計表
                    /// </summary>
                    public const string SIRD_TEACHER_RESEARCH_SPONSOR = "SIRD_TEACHER_RESEARCH_SPONSOR";

                    /// <summary>
                    /// 學校及專任教師學術交流活動情形表
                    /// </summary>
                    public const string SirdFullTeacherAndForeignExpertAcadExchange = "SirdFullTeacherAndForeignExpertAcadExchange";

                    /// <summary>
                    /// 學校辦理國際及兩岸學術交流活動統計
                    /// </summary>
                    public const string SirdInternationalAndCorssStraitSeminar = "SirdInternationalAndCorssStraitSeminar";

                    /// <summary>
                    /// 專任教師展演活動
                    /// </summary>
                    public const string SirdRegularTeacherActivities = "SirdRegularTeacherActivities";

                    /// <summary>
                    /// 學校建立跨國學位合作（雙聯學制）之校數-以「校」統計
                    /// </summary>
                    public const string SirdInternationalUniversityCollaboration = "SirdInternationalUniversityCollaboration";
                }

                public struct Stat
                {
                }

                public struct Moe
                {
                    public const string SirdSpinOutAndCooperative = nameof(SirdSpinOutAndCooperative);
                }
            }

            public struct Financial
            {
                public struct Accounting
                {
                    /// <summary>
                    /// 可用資金與本年度現金及約當現金淨流入(出)數
                    /// </summary>
                    public const string ACCOUNTING_CASH_FLOWS_STATEMENT = "ACCOUNTING_CASH_FLOWS_STATEMENT";

                    /// <summary>
                    /// 學雜費占總收入比率
                    /// </summary>
                    public const string ACCOUNTING_TUITIONS_FEES_INCOME = "ACCOUNTING_TUITIONS_FEES_INCOME";

                    /// <summary>
                    /// 負債占資產比例比率
                    /// </summary>
                    public const string ACCOUNTING_BALANCE_SHEET = "ACCOUNTING_BALANCE_SHEET";

                    /// <summary>
                    /// 私立大專校院各項收入情形
                    /// </summary>
                    public const string ACCOUNTING_PRIVATE_ALL_INCOMES = "ACCOUNTING_PRIVATE_ALL_INCOMES";

                    /// <summary>
                    /// 私立大專校院各項經常支出情形
                    /// </summary>
                    public const string ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE = "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";

                    /// <summary>
                    /// 私立大專校院資本支出情形
                    /// </summary>
                    public const string ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE = "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";

                    /// <summary>
                    /// 學校財務報表公告網址
                    /// </summary>
                    public const string ACCOUNTING_WEB_ADDRESS = "ACCOUNTING_WEB_ADDRESS";

                    /// <summary>
                    /// 國立學校財務相關比率-以「校」統計
                    /// </summary>
                    public const string ACCOUNTING_RELATED_RATIO = "ACCOUNTING_RELATED_RATIO";

                    /// <summary>
                    /// 查核公立各校財務狀況之結果-以「校」統計
                    /// </summary>
                    public const string ACCOUNTING_FINANCIAL_SITUATION = "ACCOUNTING_FINANCIAL_SITUATION";

                    /// <summary>
                    /// 財務比率及燈號
                    /// </summary>
                    public const string ACCOUNTING_FINANCIAL_RATIO = "ACCOUNTING_FINANCIAL_RATIO";

                    /// <summary>
                    /// 私校收支餘絀情形表
                    /// </summary>
                    public const string ACCOUNTING_BALANCE_OF_PAYMENTS = "ACCOUNTING_BALANCE_OF_PAYMENTS";
                }
            }

            public struct Evaluation
            {
                public const string InstituionalEvaluation = "InstituionalEvaluation";
            }
        }

        #region
        public const string StatISCED_F = "StatISCED_F";
        public const string STAT_ISCED_MTL = "STAT_ISCED_MTL";
        #endregion
        #region 學生類

        public const string Heip_Rpt_Student1Agent = "HRS1";
        public const string Heip_Rpt_Student2Agent = "HRS2";
        public const string Heip_Rpt_Student3Agent = "HRS3";
        public const string Heip_Rpt_Student4Agent = "HRS4";
        public const string Heip_Rpt_Student5Agent = "HRS5";
        public const string Heip_Rpt_Student6_1Agent = "HRS6-1";
        public const string Heip_Rpt_Student6_2Agent = "HRS6-2";
        public const string Heip_Rpt_Student7Agent = "HRS7";
        public const string Heip_Rpt_Student8Agent = "HRS8";
        public const string Heip_Rpt_Student8DetAgent = "HRS8D";
        public const string Heip_Rpt_Student9Agent = "HRS9";
        public const string Heip_Rpt_Student10Agent = "HRS10";
        public const string Heip_Rpt_Student11Agent = "HRS11";
        public const string Heip_Rpt_Student12Agent = "HRS12";
        public const string Heip_Rpt_Student13_1Agent = "HRS13-1";
        public const string Heip_Rpt_Student13_2Agent = "HRS13-2";
        public const string Heip_Rpt_Student13_3Agent = "HRS13-3";
        public const string Heip_Rpt_Student13_4Agent = "HRS13-4";
        public const string Heip_Rpt_Student14Agent = "HRS14";
        public const string Heip_Rpt_Student14_1Agent = "HRS14_1";
        public const string Heip_Rpt_Student14_2Agent = "HRS14_2";
        public const string Heip_Rpt_Student14_3Agent = "HRS14_3";
        public const string Heip_Rpt_Student15Agent = "HRS15";
        public const string Heip_Rpt_Student16Agent = "HRS16";
        public const string Heip_Rpt_Student18Agent = "HRS18";
        public const string Heip_Rpt_Student19Agent = "HRS19";
        public const string Heip_Rpt_Student20Agent = "HRS20";
        public const string Heip_Rpt_Student21Agent = "HRS21";
        public const string Heip_Rpt_Student21DetAgent = "HRS21D";
        public const string Heip_Rpt_StudentIdentityStatImport = "HRSISI";
        public const string SBR_REQUIREMENT_FOR_GRADUATION = "HRS_SRFG";
        public const string SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION = "HRS_SDRFG";
        public const string SBR_STUDENT_PARTICIPATE = "HRS_SSP";
        #endregion 學生類

        #region 學生類_view

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S1_SUM_VIEW_Agent = "HRSSV1";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S2_SUM_VIEW_Agent = "HRSSV2";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S3_SUM_VIEW_Agent = "HRSSV3";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S4_SUM_VIEW_Agent = "HRSSV4";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S5_SUM_VIEW_Agent = "HRSSV5";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S6_SUM_VIEW_Agent = "HRSSV6";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S7_SUM_VIEW_Agent = "HRSSV7";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S8_SUM_VIEW_Agent = "HRSSV8";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S9_SUM_VIEW_Agent = "HRSSV9";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S10_SUM_VIEW_Agent = "HRSSV10";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S11_SUM_VIEW_Agent = "HRSSV11";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S12_SUM_VIEW_Agent = "HRSSV12";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S13_SUM_VIEW_Agent = "HRSSV13";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S14_SUM_VIEW_Agent = "HRSSV14";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S15_SUM_VIEW_Agent = "HRSSV15";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S16_SUM_VIEW_Agent = "HRSSV16";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S17_SUM_VIEW_Agent = "HRSSV17";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S18_SUM_VIEW_Agent = "HRSSV18";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S19_SUM_VIEW_Agent = "HRSSV19";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S20_SUM_VIEW_Agent = "HRSSV20";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S21_SUM_VIEW_Agent = "HRSSV21";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_S22_SUM_VIEW_Agent = "HRSSV22";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_University_Department_Stat_Agent = "HRUDS";

        #endregion 學生類_view

        #region 教職類

        public const string Heip_Rpt_Teacher1_Agent = "HRT1";
        public const string Heip_Rpt_Job1_Agent = "HRJ1";
        public const string Heip_Rpt_Job2_Agent = "HRJ2";
        public const string Heip_Rpt_Teacher4_Agent = "HRT4";
        public const string Heip_Rpt_EMPLOYMENT_COUNSELOR = "HREC";
        public const string Heip_Rpt_EMPLOYMENT_COUNSELOR_TRANSFER = "HRECT";
        public const string SBR_COURSES_TAUGHT_IN_ENGLISH = "SBR_COURSES_TAUGHT_IN_ENGLISH";
        public const string SBR_ADJUNT_TEACHER_HIRING_STATISTICS = "SBR_ADJUNT_TEACHER_HIRING_STATISTICS";
        public const string SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER = "SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER";

        #endregion 教職類

        #region 教職類_view

        public const string Heip_Rpt_T1_Sum_View_Agent = "HRTSV1";

        /// <summary>
        /// 聘書職級」之專任講師以上教師任職狀態統計表
        /// </summary>
        public const string Heip_Rpt_T1_Work_Status_Sum_View_Agent = "HRTWSSV1";

        /// <summary>
        /// 「聘書職級」之教師授課時數明細表]
        /// </summary>
        public const string Heip_Rpt_T1_Teach_Hour__Sum_View_Agent = "HRTTHSV1";

        /// <summary>
        /// 「聘書職級」之專任講師以上教師借調狀態統計表
        /// </summary>
        public const string Heip_Rpt_T1_Secondment_Sum_View_Agent = "HRTSSV1";

        /// <summary>
        /// 大專校院「聘書職級」及「部頒教師證書」之專、兼任教師表
        /// </summary>
        public const string Heip_Rpt_T2_Teach_Sum_View_Agent = "HRTSV2";

        /// <summary>
        /// 大專校院「聘書職級」之任教中專、兼任教師表
        /// </summary>
        public const string Heip_Rpt_T3_Teach_Sum_View_Agent = "HRTSV3";

        /// <summary>
        /// 大專校院專任教師數-按單齡資料分布
        /// </summary>
        public const string Heip_Rpt_Teach_Age_View_Agent = "HRTAV";

        /// <summary>
        /// 大專校院專、兼任教師表-以「學校體系、學校類別」統計
        /// </summary>
        public const string Heip_Rpt_Teach_TYPE_View_Agent = "HRTTV";

        #endregion 教職類_view

        #region 校務類

        public const string Heip_Rpt_School1Agent = "HRSC1";
        public const string Heip_Rpt_School2Agent = "HRSC2";
        public const string Heip_Rpt_School3Agent = "HRSC3";
        public const string Heip_Rpt_School4Agent = "HRSC4";
        public const string Heip_Rpt_School5Agent = "HRSC5";
        public const string Heip_Rpt_School6Agent = "HRSC6";
        public const string Heip_Rpt_School7Agent = "HRSC7";
        public const string Heip_Rpt_School8Agent = "HRSC8";
        public const string Heip_Rpt_School9Agent = "HRSC9";
        public const string Heip_Rpt_School10Agent = "HRSC10";
        public const string SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC = "SBR_FTS";
        public const string SBR_COMPULSORY_COURSE_CREDITS = "SBR_CCCS";
        public const string SBR_GRADUATE_CREDIT_STRUCTURE = "SBR_GCS";
        public const string SBR_GENDER_EQUITY_EDUCATION_COMMITTEE = "SBR_GEEC";
        public const string SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE = "SBR_UFMC";
        public const string SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE = "SBR_PTAES";
        public const string SBR_STIPEND_IMPLEMENTATION_EFFECT = "SBR_SIE";
        public const string SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT = "SBR_AVMEOA";
        public const string SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL = "SBR_MOQFSP";
        public const string SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE = "SBR_PTAAE";
        #endregion 校務類

        #region 研究類

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research2Agent = "HRR2";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research3Agent = "HRR3";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research4Agent = "HRR4";

        public const string Heip_Rpt_Research5Agent = "HRR5";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_ResearchTeacherResearchSponsor = "HRRTRS";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research6Agent = "HRR6";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research7Agent = "HRR7";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research8Agent = "HRR8";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research9Agent = "HRR9";

        public const string Heip_Rpt_ResearchAuthorization = "HRRA";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research10Agent = "HRR10";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research11Agent = "HRR11";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research12Agent = "HRR12";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research13Agent = "HRR13";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research14Agent = "HRR14";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research15Agent = "HRR15";

        /// <summary>
        ///
        /// </summary>
        public const string Heip_Rpt_Research16Agent = "HRR16";

        /// <summary>
        /// 大學校院推動創新育成及技術移轉績效表
        /// </summary>
        public const string Heip_Rpt_Research17Agent = "HRR17";

        /// <summary>
        /// 獲得政府補助（含委辦）計畫
        /// </summary>
        public const string Heip_Rpt_Research18Agent = "HRR18";

        /// <summary>
        /// 學校師生創新創業明細表(3月)
        /// </summary>
        public const string Heip_Rpt_Research19Agent = "HRR19";

        /// <summary>
        /// 學校師生創新創業明細表(3月)育成中心明細
        /// </summary>
        public const string Heip_Rpt_Research19AgentDet = "HRR19Det";

        /// <summary>
        /// 學校師生創新創業明細表(3月)改表轉換
        /// </summary>
        public const string Heip_Rpt_Research19AgentTransfer = "HRR19T";

        /// <summary>
        /// 學校衍生企業明細表(3月)
        /// </summary>
        public const string Heip_Rpt_Research20Agent = "HRR20";

        /// <summary>
        /// 專任教師發表研討會論文統計
        /// </summary>
        public const string Heip_Rpt_ResearchSeminarStat = "HRRSS";

        #endregion 研究類

        #region 財務類

        public const string Heip_Rpt_Financial1Agent = "HRF1";

        public const string Heip_Rpt_Financial8Agent = "HRF8";
        public const string Heip_Rpt_Financial24Agent = "HRF24";

        #endregion 財務類

        #region 圖表

        public const string Heip_Chart_Research6Agent = "HCR6";

        #endregion 圖表

        #region 一覽表

        /// <summary>
        /// 刪除學制狀態為N
        /// </summary>
        public const string Query_Stop = "QS1";

        public const string Query_Book = "QB";
        public const string QueryBookbyGemBox = "GemBoxBook";
        public const string Query_Import = "QI";
        public const string Query_stringCHeck = "QSC";
        public const string Query_TeacherImport = "QTI";
        public const string Query_TeacherImportExpertiseDifferent = "QTIED";
        public const string SYS_B_POSTAL_CODE = "SYS_B_POSTAL_CODE";

        public const string UlistErrorExport = "UlistErrorExport";
        public const string UlistWebAddressExport = "UlistWebAddressExport";

        #endregion 一覽表
    }

    internal interface ImportAction
    {
        bool ProcessSummary();

        bool StudentImport(ISheet Sheet, ref DataTable dt);

        void SqlExecute(DataTable data);

        DataTable Data();
    }
}