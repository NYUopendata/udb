using ImportExcel.HEIP.Research;
using ImportExcel.HEIP.Teacher;
using ImportExcel.Interface;
using ImportExcel.OpenData;
using ImportExcel.OpenData.Evaluation;
using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.School;
using ImportExcel.OpenData.Student;
using ImportExcel.OpenData.SystemSetting;
using ImportExcel.OpenData.Teacher;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.StatService;
using ImportExcel.Ulist;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel
{
    public enum ConnectionName
    {
        None = 0,
        IP_Conn = 1,
        HEIP_Conn = 2,
    }

    public partial class RptImportTime : Form
    {
        public string strSumType = "";         //補登類型
        private string strFormName = "";                //畫面名稱
        private Dictionary<string, string> DynamicArgList;
        private Agent_Conn AC = new Agent_Conn();
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        private InputDataAction<STAT_STUDENT_STATISTICS> _statStudentStatistics;
        private ISysSequenceService _sysSequence;
        public RptImportTime(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            InputDataAction<STAT_STUDENT_STATISTICS> FrmStatStudentStatistics,
            ISysSequenceService sysSequence
            )
        {
            _university = universityQueryService;
            _sysSequence = sysSequence;
            string defaultConnection = ConfigurationManager.AppSettings["DefaultConnectionStringName"];
            if (defaultConnection == ConnectionName.HEIP_Conn.ToString())
            {
                
                _eduSystem = new EduSystemQuerySerivce();
                _period = periodQueryService;
            }
            InitializeComponent();
            _statStudentStatistics = FrmStatStudentStatistics;
        }

        #region Close Form

        private void CloseForm(string strErrType)
        {
            if (strErrType == "Err")
            {
                MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (strErrType == "OK")
            {
                MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        #endregion Close Form

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (!AC.DisConnDB())
            {
                CloseForm("Err");
                return;
            }

            AC.SetErrMsg(strFormName + "結束");
            AC.WriteLog();
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AC.SetErrMsg(strFormName + " Agent Start!");
            AC.WriteLog();

            #region CheckData

            if (!CheckData())
            {
                CloseForm("Err");
                return;
            }

            #endregion CheckData

            #region PROCESS RESUMMARY

            ProcessDate(sender, e);

            #endregion PROCESS RESUMMARY
        }

        private void ProcessDate(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            switch (strSumType)
            {
                case "HRSSV1":
                    FrmS1_SUM_VIEW S1_SUM_VIEW = new FrmS1_SUM_VIEW
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S1_SUM_VIEW.ProcessSummary();
                    break;

                case "HRSSV2":
                    FrmRptS2SumView S2SumView = new FrmRptS2SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S2SumView.ProcessSummary();
                    break;

                case "HRSSV3":
                    FrmRptAboriginalStudentStatView S3SumView = new FrmRptAboriginalStudentStatView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S3SumView.ProcessSummary();
                    break;

                case "HRSSV4":
                    FrmRptS4SumView S4SumView = new FrmRptS4SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S4SumView.ProcessSummary();
                    break;

                case "MOE_TUITION_FEE_STANDARD":
                    FrmMoeTuitionFeeStandard MoeTuitionFeeStandard = new FrmMoeTuitionFeeStandard
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    MoeTuitionFeeStandard.ProcessSummary();
                    break;

                case "TuitionAndMiscellaneousFeesExemption":
                    FrmTuitionAndMiscellaneousFeesExemption TuitionAndMiscellaneousFeesExemption = new FrmTuitionAndMiscellaneousFeesExemption
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    TuitionAndMiscellaneousFeesExemption.ProcessSummary();
                    break;

                case "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS":
                    FrmSirdJointDualDegreeStudentsStatistics SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS = new FrmSirdJointDualDegreeStudentsStatistics(_university, _eduSystem, _period, AC);
                    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.ProcessSummary();
                    break;

                case "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION":
                    FrmSirdInterNationalUniversityCooperation SirdInterNationalUniversityCooperation = new FrmSirdInterNationalUniversityCooperation
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdInterNationalUniversityCooperation.ProcessSummary();
                    break;

                case "SIRD_STUDY_SITUATION_STATISTICS":
                    FrmSirdStudySituationStatistics SIRD_STUDY_SITUATION_STATISTICS = new FrmSirdStudySituationStatistics(_university, _eduSystem, _period, AC);
                    SIRD_STUDY_SITUATION_STATISTICS.ProcessSummary();
                    break;

                case "SIRD_DELAY_GRADUATION_STATISTICS":
                    FrmSirdDelayGraduation SirdDelayGraduation = new FrmSirdDelayGraduation(_university, _eduSystem, _period, AC);
                    SirdDelayGraduation.ProcessSummary();
                    break;

                case "SIRD_ACCOMMODATION_STATUS":
                    FrmSirdAccommodationStatus SIRD_ACCOMMODATION_STATUS = new FrmSirdAccommodationStatus
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SIRD_ACCOMMODATION_STATUS.ProcessSummary();
                    break;

                case "SIRD_ASSISTANCES_FOR_STUDENT":
                    FrmSirdAssistancesForStudent SIRD_ASSISTANCES_FOR_STUDENT = new FrmSirdAssistancesForStudent
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SIRD_ASSISTANCES_FOR_STUDENT.ProcessSummary();
                    break;

                case "SIRD_EMPLOYMENT_COUNSELOR":
                    FrmSirdEmployMentCounselor SIRD_EMPLOYMENT_COUNSELOR
                        = new FrmSirdEmployMentCounselor(_university, _period, AC);
                    SIRD_EMPLOYMENT_COUNSELOR.ProcessSummary();
                    break;

                case "SIRD_TEACHER_STATISTICS":
                    FrmSirdTeacherStatistics SIRD_TEACHER_STATISTICS = new FrmSirdTeacherStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SIRD_TEACHER_STATISTICS.ProcessSummary();
                    break;

                case "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS":
                    FrmSirdContinuingEducationAndExchangeStudentStatistics SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS = new FrmSirdContinuingEducationAndExchangeStudentStatistics("")

                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.ProcessSummary();
                    break;

                case "MemberOfTheBoardRelativeByBlood":
                    FrmMemberOfTheBoardRelativeByBlood sirdMemberOfTheBoardRelativeByBlood = new FrmMemberOfTheBoardRelativeByBlood();
                    sirdMemberOfTheBoardRelativeByBlood.ProcessSummary();
                    break;

                case "SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT":
                    FrmSirdIndustryCooperativeResearchProject SirdIndustryCooperativeResearchProject = new FrmSirdIndustryCooperativeResearchProject
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdIndustryCooperativeResearchProject.ProcessSummary();
                    break;

                case "SIRD_RESEARCH_AUTHORIZATION_STATISTICS":
                    FrmSirdResearchAuthorization SirdResearchAuthorization = new FrmSirdResearchAuthorization
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdResearchAuthorization.ProcessSummary();
                    break;

                case "SIRD_INTELLECTUAL_PROPERTY_STATISTICS":
                    FrmSirdIntellectualProperty SirdIntellectualProperty = new FrmSirdIntellectualProperty
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdIntellectualProperty.ProcessSummary();
                    break;

                case "SIRD_TEACHER_RESEARCH_SPONSOR":
                    FrmSirdTeacherResearchSponsor SirdTeacherResearchSponsor = new FrmSirdTeacherResearchSponsor
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdTeacherResearchSponsor.ProcessSummary();
                    break;

                case "SIRD_COMPULSORY_COURSE_CREDITS":
                    FrmSirdCompulsoryCourseCredits SirdCompulsoryCourseCredits = new FrmSirdCompulsoryCourseCredits
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdCompulsoryCourseCredits.ProcessSummary();
                    break;

                case "SIRD_GRADUATE_CREDIT_STRUCTURE":
                    FrmSirdGraduateCreditStructure SirdGraduateCreditStructure = new FrmSirdGraduateCreditStructure
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SirdGraduateCreditStructure.ProcessSummary();
                    break;

                case "SirdFreshmanSourceStatistics":
                    FrmSirdFreshmanSource FreshmanSource = new FrmSirdFreshmanSource();
                    FreshmanSource.ProcessSummary();
                    break;

                case "UniversityUserUpdate":
                    FrmUniversityUserUpdate UniversityUserUpdate = new FrmUniversityUserUpdate();
                    UniversityUserUpdate.ProcessSummary();
                    break;

                case "UniversityContactNotification":
                    FrmOpendataUserNotification userNotification = new FrmOpendataUserNotification();
                    userNotification.ProcessSummary();
                    break;

                case "StudbFllowUpOfStudentStatus":
                    FrmStudbFllowUpOfStudentStatus StudbFllowUpOfStudentStatus = new FrmStudbFllowUpOfStudentStatus();
                    StudbFllowUpOfStudentStatus.ProcessSummary();
                    break;

                case "StudbFllowUpOfDropOutStudent":
                    FrmStudbFllowUpOfDropOutStudent StudbFllowUpOfDropOutStudent = new FrmStudbFllowUpOfDropOutStudent();
                    StudbFllowUpOfDropOutStudent.ProcessSummary();
                    break;

                case "StudbStudentStatistics":
                    FrmStudbStudentStatistics StudbStudentStatistics = new FrmStudbStudentStatistics();
                    StudbStudentStatistics.ProcessSummary();
                    break;

                case "RegularTeacherReducingTeachingHours":
                    FrmRegularTeacherReducingTeachingHours regularTeacherReducingTeachingHours = new FrmRegularTeacherReducingTeachingHours();
                    regularTeacherReducingTeachingHours.ProcessSummary();
                    break;

                case "SirdParticipationStatisticscs":
                    FrmSirdParticipation Participation = new FrmSirdParticipation();
                    Participation.ProcessSummary();
                    break;

                case "SirdUniversityOutsideTeachingStaffPayAndRate":
                    FrmSirdUniversityOutsideTeachingStaffPayAndRate OutsideTeachingStaffPayAndRate = new FrmSirdUniversityOutsideTeachingStaffPayAndRate();
                    OutsideTeachingStaffPayAndRate.ProcessSummary();
                    break;

                case "SirdUniversityOutsideTechnicianPayAndRate":
                    FrmSirdUniversityOutsideTechnicianPayAndRate OutsideTechnicianPayAndRate = new FrmSirdUniversityOutsideTechnicianPayAndRate();
                    OutsideTechnicianPayAndRate.ProcessSummary();
                    break;

                case "StatUniversityTeacherType":
                    FrmStatUniversityTeacherType StatUniversityTeacherType = new FrmStatUniversityTeacherType();
                    StatUniversityTeacherType.ProcessSummary();
                    break;

                case "SirdUniversityOutsideTeacherAndRate":
                    FrmSirdUniversityOutsideTeacherAndRate OutsideTeacherAndRate = new FrmSirdUniversityOutsideTeacherAndRate();
                    OutsideTeacherAndRate.ProcessSummary();
                    break;

                case "SirdUniversityUnqualifiedAcadDirector":
                    FrmSirdUniversityUnqualifiedAcadDirector SirdUniversityUnqualifiedAcadDirector = new FrmSirdUniversityUnqualifiedAcadDirector();
                    SirdUniversityUnqualifiedAcadDirector.ProcessSummary();
                    break;

                case "MoePartTimeTeacherEmploymentSituation":
                    FrmMoePartTimeTeacherEmploymentSituation MoePartTimeTeacherEmploymentSituation = new FrmMoePartTimeTeacherEmploymentSituation();
                    MoePartTimeTeacherEmploymentSituation.ProcessSummary();
                    break;

                case "SirdUniversityRegularResearchers":
                    FrmSirdUniversityRegularResearchers SirdUniversityRegularResearchers = new FrmSirdUniversityRegularResearchers();
                    SirdUniversityRegularResearchers.ProcessSummary();
                    break;

                case "SirdFullTeacherAndForeignExpertAcadExchange":
                    FrmSirdFullTeacherAndForeignExpertAcadExchange SirdFullTeacherAndForeignExpertAcadExchange = new FrmSirdFullTeacherAndForeignExpertAcadExchange();
                    SirdFullTeacherAndForeignExpertAcadExchange.ProcessSummary();
                    break;

                case "SirdInternationalAndCorssStraitSeminar":
                    FrmSirdInternationalAndCorssStraitSeminar SirdInternationalAndCorssStraitSeminar = new FrmSirdInternationalAndCorssStraitSeminar();
                    SirdInternationalAndCorssStraitSeminar.ProcessSummary();
                    break;

                case "RegularTeacherTeachingHoursGreaterThanRules":
                    FrmRegularTeacherTeachingHoursGreaterThanRules regularTeacherTeachingHoursGreaterThanRules = new FrmRegularTeacherTeachingHoursGreaterThanRules();
                    regularTeacherTeachingHoursGreaterThanRules.ProcessSummary();
                    break;

                case "SirdRegularTeacherActivities":
                    FrmSirdRegularTeacherActivities SirdRegularTeacherActivities = new FrmSirdRegularTeacherActivities();
                    SirdRegularTeacherActivities.ProcessSummary();
                    break;

                case "SirdRegularTeacherPromotionStatistics":
                    FrmSirdRegularTeacherPromotionStatistics SirdRegularTeacherPromotionStatistics = new FrmSirdRegularTeacherPromotionStatistics();
                    SirdRegularTeacherPromotionStatistics.ProcessSummary();
                    break;

                case "SirdPartTimeTeacherHourlyFare":
                    FrmSirdPartTimeTeacherHourlyFare SirdPartTimeTeacherHourlyFare = new FrmSirdPartTimeTeacherHourlyFare();
                    SirdPartTimeTeacherHourlyFare.ProcessSummary();
                    break;

                case "SirdFullTimeTeacherArrears":
                    FrmFullTimeTeacherArrears SirdFullTimeTeacherArrears = new FrmFullTimeTeacherArrears();
                    SirdFullTimeTeacherArrears.ProcessSummary();
                    break;

                case "SirdDirectorAndSupervisorList":
                    FrmSirdDirectorAndSupervisorList SirdDirectorAndSupervisorList = new FrmSirdDirectorAndSupervisorList();
                    SirdDirectorAndSupervisorList.ProcessSummary();
                    break;

                case "SirdOpenDataWebSiteList":
                    FrmSirdOpenDataWebSiteList SirdOpenDataWebSiteList = new FrmSirdOpenDataWebSiteList();
                    SirdOpenDataWebSiteList.ProcessSummary();
                    break;

                case "SirdSchoolFeesChargesStandards":
                    FrmSirdSchoolFeesChargesStandards SirdSchoolFeesChargesStandards = new FrmSirdSchoolFeesChargesStandards();
                    SirdSchoolFeesChargesStandards.ProcessSummary();
                    break;

                case "ForeignLanguageTeacherAndStudent":
                    ImportExcel.OpenData.School.FrmForeignLanguageTeacherAndStudent ForeignLanguageTeacherAndStudent = new ImportExcel.OpenData.School.FrmForeignLanguageTeacherAndStudent();
                    ForeignLanguageTeacherAndStudent.ProcessSummary();
                    break;

                case "SirdInternationalUniversityCollaboration":
                    FrmSirdInternationalUniversityCollaboration SirdInternationalUniversityCollaboration = new FrmSirdInternationalUniversityCollaboration();
                    SirdInternationalUniversityCollaboration.ProcessSummary();
                    break;

                case "SirdStudentOutSideSchoolTraining":
                    FrmSirdStudentOutSideSchoolTraining SirdStudentOutSideSchoolTraining = new FrmSirdStudentOutSideSchoolTraining();
                    SirdStudentOutSideSchoolTraining.ProcessSummary();
                    break;

                case "StudentInternshipInstitution":
                    FrmStudentInternshipInstitution studentInternshipInstitution = new FrmStudentInternshipInstitution();
                    studentInternshipInstitution.ProcessSummary();
                    break;

                case "SirdStudentCounselingAndGuidance":
                    FrmSirdStudentCounselingAndGuidance SirdStudentCounselingAndGuidance = new FrmSirdStudentCounselingAndGuidance();
                    SirdStudentCounselingAndGuidance.ProcessSummary();
                    break;

                case "SirdCollegeGrandPeopleStatisticsAndDegreeInfo":
                    FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo SirdCollegeGrandPeopleStatisticsAndDegreeInfo = new FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo();
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfo.ProcessSummary();
                    break;

                case "SirdGraudatedMasterAndDoctorateThesis":
                    FrmSirdGraudatedMasterAndDoctorateThesis SirdGraudatedMasterAndDoctorateThesis = new FrmSirdGraudatedMasterAndDoctorateThesis();
                    SirdGraudatedMasterAndDoctorateThesis.ProcessSummary();
                    break;

                case "SirdStudyProgramingSituation":
                    FrmSirdStudyProgramingSituation SirdStudyProgramingSituation = new FrmSirdStudyProgramingSituation();
                    SirdStudyProgramingSituation.ProcessSummary();
                    break;

                case "PartTimeTeacherRecruitment":
                    FrmPartTimeTeacherRecruitment partTimeTeacherRecruitment = new FrmPartTimeTeacherRecruitment();
                    partTimeTeacherRecruitment.ProcessSummary();
                    break;

                case "MoePartTimeStudentAssistant":
                    FrmMoePartTimeStudentAssistant MoePartTimeStudentAssistant = new FrmMoePartTimeStudentAssistant();
                    MoePartTimeStudentAssistant.ProcessSummary();
                    break;

                case "PaymentOfAcademic":
                    FrmPaymentOfAcademic paymentOfAcademic = new FrmPaymentOfAcademic();
                    paymentOfAcademic.ProcessSummary();
                    break;

                case "PrivateUniversityBackPay":
                    FrmPrivateUniversityBackPay privateUniversityBackPay = new FrmPrivateUniversityBackPay();
                    privateUniversityBackPay.ProcessSummary();
                    break;

                case "WorkingAfterRetirement":
                    FrmWorkingAfterRetirement workingAfterRetirement = new FrmWorkingAfterRetirement();
                    workingAfterRetirement.ProcessSummary();
                    break;

                case "StatTeacherTeachingRatio":
                    FrmStatTeacherTeachingRatio frmStatTeacherTeachingRatio = new FrmStatTeacherTeachingRatio();
                    frmStatTeacherTeachingRatio.ProcessSummary();
                    break;

                case "MoePartTimeStudentAssistantImplementation":
                    FrmMoePartTimeStudentAssistantImplementation MoePartTimeStudentAssistantImplementation = new FrmMoePartTimeStudentAssistantImplementation();
                    MoePartTimeStudentAssistantImplementation.ProcessSummary();
                    break;

                case "StudentInternshipSituation":
                    FrmStudentInternshipSituation studentInternshipSituation = new FrmStudentInternshipSituation();
                    studentInternshipSituation.ProcessSummary();
                    break;

                case "MoePartTimeStudentAssistantAvgSalary":
                    FrmMoePartTimeStudentAssistantAvgSalary MoePartTimeStudentAssistantAvgSalary = new FrmMoePartTimeStudentAssistantAvgSalary();
                    MoePartTimeStudentAssistantAvgSalary.ProcessSummary();
                    break;

                case "StatStudentRetentionRateStatistics":
                    FrmStatStudentRetentionRateStatistics StatStudentRetentionRateStatistics = new FrmStatStudentRetentionRateStatistics();
                    StatStudentRetentionRateStatistics.ProcessSummary();
                    break;

                case "PartTimeTeacherNotRehireReason":
                    FrmPartTimeTeacherNotRehireReasons paymentOfAcademicResearchAndBackPay = new FrmPartTimeTeacherNotRehireReasons();
                    paymentOfAcademicResearchAndBackPay.ProcessSummary();
                    break;

                case "MoeNonRegularTeacherAvgSalary":
                    FrmMoeNonRegularTeacherAvgSalary MoeNonRegularTeacherAvgSalary = new FrmMoeNonRegularTeacherAvgSalary(_university, AC);
                    MoeNonRegularTeacherAvgSalary.ProcessSummary();
                    break;

                case "MoeNonRegularTeacherStatistics":
                    FrmMoeNonRegularTeacherStatistics MoeNonRegularTeacherStatistics = new FrmMoeNonRegularTeacherStatistics();
                    MoeNonRegularTeacherStatistics.ProcessSummary();
                    break;

                case "StatStudentRetentionRate":
                    FrmStatStudentRetentionRateStatistics StatStudentRetentionRate = new FrmStatStudentRetentionRateStatistics();
                    StatStudentRetentionRate.ProcessSummary();
                    break;

                case "StatUniversityTeacherStudentRatio":
                    FrmStatUniversityTeacherStudentRatio StatUniversityTeacherStudentRatio = new FrmStatUniversityTeacherStudentRatio();
                    StatUniversityTeacherStudentRatio.ProcessSummary();
                    break;

                case "RegularTeacherTeachingHours":
                    FrmRegularTeacherTeachingHours RegularTeacherTeachingHours = new FrmRegularTeacherTeachingHours();
                    RegularTeacherTeachingHours.ProcessSummary();
                    break;

                case "MoeLectureInfo":
                    FrmMoeLectureInfo MoeLectureInfo = new FrmMoeLectureInfo(_university);
                    MoeLectureInfo.ProcessSummary();
                    break;

                case "UlistErrorExport":
                    FrmUlistErrorExport UlistErrorExport = new FrmUlistErrorExport();
                    UlistErrorExport.ProcessSummary();
                    break;

                case "UlistWebAddressExport":
                    FrmWebAddressError WebAddressError = new FrmWebAddressError();
                    WebAddressError.ProcessSummary();
                    break;

                case "MOE_TUITION_REMISSION":
                    FrmMoeTuitionRemission MoeTuitionRemission = new FrmMoeTuitionRemission();
                    MoeTuitionRemission.ProcessSummary();
                    break;

                case "STAT_STUDENT_STATISTICS":
                    //FrmStatStudentStatistics STAT_STUDENT_STATISTICS = new FrmStatStudentStatistics(_university);
                    _statStudentStatistics.ProcessSummary();
                    break;

                case "STAT_FOREIGN_STUDENT_STATISTICS":
                    FrmStatForeignStudentStatistics STAT_FOREIGN_STUDENT_STATISTICS = new FrmStatForeignStudentStatistics(_university);
                    STAT_FOREIGN_STUDENT_STATISTICS.ProcessSummary();
                    break;

                case "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS":
                    FrmStatDepartmentRegistrationRateStatistics StatDepartmentRegistrationRateStatistics = new FrmStatDepartmentRegistrationRateStatistics(_university, _period, AC);
                    StatDepartmentRegistrationRateStatistics.ProcessSummary();
                    break;

                case "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS":
                    FrmStatSystemRegistrationRateStatistics StatSystemRegistrationRateStatistics = new FrmStatSystemRegistrationRateStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatSystemRegistrationRateStatistics.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS":
                    FrmStatUniversityRegistrationRateStatistics StatUniversityRegistrationRateStatistics = new FrmStatUniversityRegistrationRateStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversityRegistrationRateStatistics.ProcessSummary();
                    break;

                case "SirdSpinOutAndCooperative":
                    FrmSirdSpinOutAndCooperativeInfo sirdSpinOutAndCooperativeInfo = new FrmSirdSpinOutAndCooperativeInfo(_period, _university, _sysSequence);
                    sirdSpinOutAndCooperativeInfo.ProcessSummary();
                    break;

                case "STAT_SUSPEND_STUDENT_STATISTICS":
                    FrmStatSuspendStudentStatistics StatSuspendStudentStatistics = new FrmStatSuspendStudentStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatSuspendStudentStatistics.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS":
                    FrmStatUniversitySuspendStudentStatistics StatUniversitySuspendStudentStatistics = new FrmStatUniversitySuspendStudentStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversitySuspendStudentStatistics.ProcessSummary();
                    break;

                case "STAT_DROP_OUT_STUDENT_STATISTICS":
                    OpenData.FrmStatDropOutStudentStatistics StatDropOutStudentStatistics = new OpenData.FrmStatDropOutStudentStatistics(_university);
                    StatDropOutStudentStatistics.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS":
                    FrmStatUniversityDropOutStudentStatistics StatUniversityDropOutStudentStatistics = new FrmStatUniversityDropOutStudentStatistics(_university);
                    StatUniversityDropOutStudentStatistics.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_TEACHER_STATISTICS":
                    FrmStatUniversityTeacherStatistics StatUniversityTeacherStatistics = new FrmStatUniversityTeacherStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversityTeacherStatistics.ProcessSummary();
                    break;

                case "StatTeacherIntegation":
                    FrmStatTeacherIntegation frmStatTeacherIntegation = new FrmStatTeacherIntegation();
                    frmStatTeacherIntegation.ProcessSummary();
                    break;

                case "StatTeacherSerialNumber":
                    FrmStatTeacherSerialNumber frmStatTeacherSerialNumber = new FrmStatTeacherSerialNumber();
                    frmStatTeacherSerialNumber.ProcessSummary();
                    break;

                case "STAT_TEACHER_STATISTICS":
                    FrmStatTeacherStatistics StatTeacherStatistics = new FrmStatTeacherStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatTeacherStatistics.ProcessSummary();
                    break;

                case "STAT_FOREIGN_TEACHER_STATISTICS":
                    FrmStatForeignTeacherStatistics StatForeignTeacherStatistics = new FrmStatForeignTeacherStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatForeignTeacherStatistics.ProcessSummary();
                    break;

                case "STAT_REGULAR_TEACHER_GROWTH_RATE":
                    FrmStatRegularTeacherGrowthRate RegularTeacherGrowthRate = new FrmStatRegularTeacherGrowthRate
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    RegularTeacherGrowthRate.ProcessSummary();
                    break;

                case "STAT_ACCOMMODATION_STATUS":
                    FrmStatAccommodationStatus SataAccommodationStatus = new FrmStatAccommodationStatus
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SataAccommodationStatus.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_LIBEARY":
                    FrmStatUniversityLibeary StatUniversityLibeary = new FrmStatUniversityLibeary
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversityLibeary.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_LIBEARY_AVG_FEE":
                    FrmStatUniversityLibearyAvgFee StatUniversityLibearyAvgFee = new FrmStatUniversityLibearyAvgFee
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversityLibearyAvgFee.ProcessSummary();
                    break;

                case "STAT_UNIVERSITY_AREA_OF_LAND":
                    FrmStatUniversityAreaOfLand StatUniversityAreaOfLand = new FrmStatUniversityAreaOfLand
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatUniversityAreaOfLand.ProcessSummary();
                    break;

                case "ACCOUNTING_CASH_FLOWS_STATEMENT":
                    FrmAccountingCashFlowsStatement AccountingCashFlowsStatement = new FrmAccountingCashFlowsStatement
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingCashFlowsStatement.ProcessSummary();
                    break;

                case "ACCOUNTING_TUITIONS_FEES_INCOME":
                    FrmAccountingTuitionsFeesIncome AccountingTuitionsFeesIncome = new FrmAccountingTuitionsFeesIncome
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingTuitionsFeesIncome.ProcessSummary();
                    break;

                case "ACCOUNTING_BALANCE_SHEET":
                    FrmAccountingBalanceSheet AccountingBalanceSheet = new FrmAccountingBalanceSheet
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingBalanceSheet.ProcessSummary();
                    break;

                case "ACCOUNTING_PRIVATE_ALL_INCOMES":
                    FrmAccountingPrivateAllIncomes AccountingPrivateAllIncomes = new FrmAccountingPrivateAllIncomes
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingPrivateAllIncomes.ProcessSummary();
                    break;

                case "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE":
                    FrmAccountingPrivateCurrentExpenditure PrivateCurrentExpenditure = new FrmAccountingPrivateCurrentExpenditure
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    PrivateCurrentExpenditure.ProcessSummary();
                    break;

                case "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE":
                    FrmAccountingPrivateCapitalExpenditure AccountingPrivateCapitalExpenditure = new FrmAccountingPrivateCapitalExpenditure
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingPrivateCapitalExpenditure.ProcessSummary();
                    break;

                case "ACCOUNTING_WEB_ADDRESS":
                    FrmAccountingWebAddress AccountingWebAddress = new FrmAccountingWebAddress
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingWebAddress.ProcessSummary();
                    break;

                case "ACCOUNTING_RELATED_RATIO":
                    FrmAccountingRelatedRatio AccountingRelatedRatio = new FrmAccountingRelatedRatio
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingRelatedRatio.ProcessSummary();
                    break;

                case "ACCOUNTING_FINANCIAL_SITUATION":
                    FrmAccountingFinancialSituation AccountingFinancialSituation = new FrmAccountingFinancialSituation
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingFinancialSituation.ProcessSummary();
                    break;

                case "ACCOUNTING_FINANCIAL_RATIO":
                    FrmAccountingFinancialRatio AccountingFinancialRatio = new FrmAccountingFinancialRatio
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    AccountingFinancialRatio.ProcessSummary();
                    break;

                case "ACCOUNTING_BALANCE_OF_PAYMENTS":
                    FrmAccountingBalanceOfPayments AccountingBalanceOfPayments = new FrmAccountingBalanceOfPayments(_period, _university,_sysSequence);
                    AccountingBalanceOfPayments.ProcessSummary();
                    break;
                case "InstituionalEvaluation":
                    FrmInstituionalEvaluation instituionalEvaluation = new FrmInstituionalEvaluation(_period, _university, _sysSequence);
                    instituionalEvaluation.ProcessSummary();
                    break;

                case "HRSSV7":
                    FrmRptForeignStudentStatView S7SumView = new FrmRptForeignStudentStatView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S7SumView.ProcessSummary();
                    break;

                case "HRSSV8":
                    FrmRptS8SumView S8SumView = new FrmRptS8SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S8SumView.ProcessSummary();
                    break;

                case "HRSSV9":
                    FrmRptS9SumView S9SumView = new FrmRptS9SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S9SumView.ProcessSummary();
                    break;

                case "HRSSV10":
                    FrmRptS10SumView S10SumView = new FrmRptS10SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S10SumView.ProcessSummary();
                    break;

                case "HRSSV11":
                    FrmRptS11SumView S11SumView = new FrmRptS11SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S11SumView.ProcessSummary();
                    break;

                case "StatISCED_F":
                    FrmStatISCED_FService StatISCED_F = new FrmStatISCED_FService
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    StatISCED_F.ProcessSummary();
                    break;

                case "STAT_ISCED_MTL":
                    FrmStatISCED_F_DetialService STAT_ISCED_MTL = new FrmStatISCED_F_DetialService
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    STAT_ISCED_MTL.ProcessSummary();
                    break;

                case "HRSSV12":
                    FrmRptS12SumView S12SumView = new FrmRptS12SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S12SumView.ProcessSummary();
                    break;

                case "HRSSV13":
                    FrmRptS13SumView S13SumView = new FrmRptS13SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S13SumView.ProcessSummary();
                    break;

                case "HRSSV14":
                    FrmRptS14SumView S14SumView = new FrmRptS14SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S14SumView.ProcessSummary();
                    break;

                case "HRSSV15":
                    FrmRptS15SumView S15SumView = new FrmRptS15SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S15SumView.ProcessSummary();
                    break;

                case "HRSSV16":
                    FrmRptS16SumView S16SumView = new FrmRptS16SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S16SumView.ProcessSummary();
                    break;

                case "HRSSV17":
                    FrmRptS17SumView S17SumView = new FrmRptS17SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S17SumView.ProcessSummary();
                    break;

                case "HRSSV18":
                    FrmRptS18SumView S18SumView = new FrmRptS18SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S18SumView.ProcessSummary();
                    break;

                case "HRSSV19":
                    FrmRptS19SumView S19SumView = new FrmRptS19SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S19SumView.ProcessSummary();
                    break;

                case "HRSSV20":
                    FrmRptS20SumView S20SumView = new FrmRptS20SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S20SumView.ProcessSummary();
                    break;

                case "HRSSV21":
                    FrmRptS21SumView S21SumView = new FrmRptS21SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S21SumView.ProcessSummary();
                    break;

                case "HRSSV22":
                    FrmRptS22SumView S22SumView = new FrmRptS22SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    S22SumView.ProcessSummary();
                    break;

                case "HRTSV1":
                    FrmRptT1SumView T1SumView = new FrmRptT1SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    T1SumView.ProcessSummary();
                    break;

                case "HRTSV2":
                    FrmT2_SUM_VIEW T2SumView = new FrmT2_SUM_VIEW
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    T2SumView.ProcessSummary();
                    break;

                case "HRUDS":
                    FrmRptUniversityDepartmentStat HRUDS = new FrmRptUniversityDepartmentStat
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRUDS.ProcessSummary();
                    break;

                case "HRTSV3":
                    FrmRptT3SumView T3SumView = new FrmRptT3SumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    T3SumView.ProcessSummary();
                    break;

                case "HRTWSSV1":
                    FrmRptT1WorkStstusSumView T1WorkStatusSumView = new FrmRptT1WorkStstusSumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    T1WorkStatusSumView.ProcessSummary();
                    break;

                case "HRTTHSV1":
                    FrmT1TeachHourSumView T1TeachHourSumView = new FrmT1TeachHourSumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    T1TeachHourSumView.ProcessSummary();
                    break;

                case "HRTSSV1":
                    FrmRptSecondmentSumView SecondmentSumView = new FrmRptSecondmentSumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SecondmentSumView.ProcessSummary();
                    break;

                case "HRTAV":
                    FrmRptTeacherAgeSumView TeacherAge = new FrmRptTeacherAgeSumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    TeacherAge.ProcessSummary();
                    break;

                case "HRTTV":
                    FrmRptTeacherTypeSumView TeacherType = new FrmRptTeacherTypeSumView
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    TeacherType.ProcessSummary();
                    break;

                case "HRS1":
                    FrmRptStudent1 Student1 = new FrmRptStudent1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student1.ProcessSummary();
                    break;

                case "HRS2":
                    FrmRptStudent2 Student2 = new FrmRptStudent2
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student2.ProcessSummary();
                    break;

                case "HRS3":
                    FrmRptStudent3 Student3 = new FrmRptStudent3
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student3.ProcessSummary();
                    break;

                case "HRS4":
                    FrmRptStudent4 Student4 = new FrmRptStudent4
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student4.ProcessSummary();
                    break;

                case "HRS5":
                    FrmRptStudent5 Student5 = new FrmRptStudent5
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student5.ProcessSummary();
                    break;

                case "HRS6-1":
                    FrmRptStudent6 Student6 = new FrmRptStudent6
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student6.ProcessSummary();
                    break;

                case "HRS7":
                    FrmRptStudent7 Student7 = new FrmRptStudent7
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student7.ProcessSummary();
                    break;

                case "HRS8":
                    FrmRptStudent8 Student8 = new FrmRptStudent8
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student8.ProcessSummary();
                    break;

                case "HRS8D":
                    FrmRptStudent8Det Student8Det = new FrmRptStudent8Det
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student8Det.ProcessSummary();
                    break;

                case "HRS9":
                    FrmRptStudent9 Student9 = new FrmRptStudent9
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student9.ProcessSummary();
                    break;

                case "HRS10":
                    FrmRptStudent10 Student10 = new FrmRptStudent10
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student10.ProcessSummary();
                    break;

                case "HRS11":
                    FrmRptStudent11 Student11 = new FrmRptStudent11
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student11.ProcessSummary();
                    break;

                case "HRS12":
                    FrmRptStudent12 Student12 = new FrmRptStudent12
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student12.ProcessSummary();
                    break;

                case "HRS13-1":
                    FrmRptStudent13 Student13 = new FrmRptStudent13
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student13.ProcessSummary();
                    break;

                case "HRS14":
                    FrmRptStudetnt14 Student14 = new FrmRptStudetnt14
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student14.ProcessSummary();
                    break;

                case "HRS14_1":
                    FrmRptStudent14_1 Student14_1 = new FrmRptStudent14_1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student14_1.ProcessSummary();
                    break;

                case "HRS14_2":
                    FrmRptStudent14_2 Student14_2 = new FrmRptStudent14_2
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student14_2.ProcessSummary();
                    break;

                case "HRS14_3":
                    FrmRptStudent14_3 Student14_3 = new FrmRptStudent14_3
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student14_3.ProcessSummary();
                    break;

                case "HRS15":
                    FrmRptStudent15 Student15 = new FrmRptStudent15
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student15.ProcessSummary();
                    break;

                case "HRS16":
                    FrmRptStudent16 Student16 = new FrmRptStudent16
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student16.ProcessSummary();
                    break;

                case "HRS18":
                    FrmRptStudent18 Student18 = new FrmRptStudent18
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student18.ProcessSummary();
                    break;

                case "HRS19":
                    FrmRptStudent19 Student19 = new FrmRptStudent19
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student19.ProcessSummary();
                    break;

                case "HRS20":
                    FrmRptStudent20 Student20 = new FrmRptStudent20
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student20.ProcessSummary();
                    break;

                case "HRS21":
                    FrmRptStudent21 Student21 = new FrmRptStudent21
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student21.ProcessSummary();
                    break;

                case "HRS21D":
                    FrmRptStudent21Det Student21D = new FrmRptStudent21Det
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Student21D.ProcessSummary();
                    break;

                case "HRSISI":
                    FrmRptStudentIdentityStatImport HRSISI = new FrmRptStudentIdentityStatImport
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRSISI.ProcessSummary();
                    break;

                case "HRS_SRFG":
                    FrmRequirementForGraduations HRS_SRFG = new FrmRequirementForGraduations
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRS_SRFG.ProcessSummary();
                    break;

                case "HRS_SDRFG":
                    FrmDepartmentRequirementForGraduations HRS_SDRFG = new FrmDepartmentRequirementForGraduations
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRS_SDRFG.ProcessSummary();
                    break;

                case "HRS_SSP":
                    FrmStudentParticipateResult HRS_SSP = new FrmStudentParticipateResult
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRS_SSP.ProcessSummary();
                    break;

                case "HRSC1":
                    FrmRptSchool1 School1 = new FrmRptSchool1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School1.ProcessSummary();
                    break;

                case "HRSC8":
                    FrmRptSchool8 School8 = new FrmRptSchool8
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School8.ProcessSummary();
                    break;

                case "HRJ1":
                    FrmRptJob1 Job1 = new FrmRptJob1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Job1.ProcessSummary();
                    break;

                case "HRJ2":
                    FrmRptJob2 Job2 = new FrmRptJob2
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Job2.ProcessSummary();
                    break;

                case "HRT1":
                    FrmRptTeacher1 tea1 = new FrmRptTeacher1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    tea1.ProcessSummary();
                    break;

                case "HRT4":
                    FrmRptTeacher4 tea4 = new FrmRptTeacher4
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    tea4.ProcessSummary();
                    break;

                case "HREC":
                    FrmRptEmploymentCounselor EmploymentCounselor = new FrmRptEmploymentCounselor
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    EmploymentCounselor.ProcessSummary();
                    break;

                case "HRECT":
                    FrmRptJob4Transfer Job4Transfer = new FrmRptJob4Transfer
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Job4Transfer.ProcessSummary();
                    break;

                case "SBR_COURSES_TAUGHT_IN_ENGLISH":
                    FrmCoursesTaughtInEnglish SBR_COURSES_TAUGHT_IN_ENGLISH = new FrmCoursesTaughtInEnglish
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_COURSES_TAUGHT_IN_ENGLISH.ProcessSummary();
                    break;

                case "SBR_ADJUNT_TEACHER_HIRING_STATISTICS":
                    FrmAdjuntTeacherHiringStatistics SBR_ADJUNT_TEACHER_HIRING_STATISTICS = new FrmAdjuntTeacherHiringStatistics
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_ADJUNT_TEACHER_HIRING_STATISTICS.ProcessSummary();
                    break;

                case "SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER":
                    FrmReasonsToNotRehireAdjunctTeacher SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER = new FrmReasonsToNotRehireAdjunctTeacher
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.ProcessSummary();
                    break;

                case "HRR2":
                    FrmRptResearch2 Reseach2 = new FrmRptResearch2
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach2.ProcessSummary();
                    break;

                case "HRR3":
                    FrmRptResearch3 Reseach3 = new FrmRptResearch3
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach3.ProcessSummary();
                    break;

                case "HRR4":
                    FrmRptResearch4 Reseach4 = new FrmRptResearch4
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach4.ProcessSummary();
                    break;

                case "HRRTRS":
                    FrmRptTeacherResearchSponsor TeacherResearchSponsor = new FrmRptTeacherResearchSponsor
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    TeacherResearchSponsor.ProcessSummary();
                    break;

                case "HRR5":
                    FrmRptResearch5 Reseach5 = new FrmRptResearch5
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach5.ProcessSummary();
                    break;

                case "HRR6":
                    FrmRptResearch6 Reseach6 = new FrmRptResearch6
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach6.ProcessSummary();
                    break;

                case "HRR7":
                    FrmRptResearch7 Reseach7 = new FrmRptResearch7
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach7.ProcessSummary();
                    break;

                case "HRR8":
                    FrmRptResearch8 Reseach8 = new FrmRptResearch8
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach8.ProcessSummary();
                    break;

                case "HRR9":
                    FrmRptResearch9 Reseach9 = new FrmRptResearch9
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach9.ProcessSummary();
                    break;

                case "HRRA":
                    FrmRptResearchAuthorization ResearchImport = new FrmRptResearchAuthorization
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    ResearchImport.ProcessSummary();
                    break;

                case "HRR10":
                    FrmRptResearch10 Reseach10 = new FrmRptResearch10
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach10.ProcessSummary();
                    break;

                case "HRR11":
                    FrmRptResearch11 Reseach11 = new FrmRptResearch11
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach11.ProcessSummary();
                    break;

                case "HRR12":
                    FrmRptResearch12 Reseach12 = new FrmRptResearch12
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach12.ProcessSummary();
                    break;

                case "HRR13":
                    FrmRptResearch13 Reseach13 = new FrmRptResearch13
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach13.ProcessSummary();
                    break;

                case "HRR14":
                    FrmRptResearch14 Reseach14 = new FrmRptResearch14
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach14.ProcessSummary();
                    break;

                case "HRR15":
                    FrmRptResearch15 Reseach15 = new FrmRptResearch15
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach15.ProcessSummary();
                    break;

                case "HRR16":
                    FrmRptResearch16 Reseach16 = new FrmRptResearch16
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach16.ProcessSummary();
                    break;

                case "HRR17":
                    FrmRptResearch17 Reseach17 = new FrmRptResearch17
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach17.ProcessSummary();
                    break;

                case "HRR18":
                    FrmRptResearch18 Reseach18 = new FrmRptResearch18
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach18.ProcessSummary();
                    break;

                case "HRR19":
                    FrmRptResearch19 Reseach19 = new FrmRptResearch19
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach19.ProcessSummary();
                    break;

                case "HRR19Det":
                    FrmRptResearch19Det Reseach19Det = new FrmRptResearch19Det
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach19Det.ProcessSummary();
                    break;

                case "HRR19T":
                    FrmRptResearch19Transfer Reseach19Transfer = new FrmRptResearch19Transfer
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach19Transfer.ProcessSummary();
                    break;

                case "HRR20":
                    FrmRptResearch20 Reseach20 = new FrmRptResearch20
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Reseach20.ProcessSummary();
                    break;

                case "HRRSS":
                    FrmResearchSeminarStat HRRSS = new FrmResearchSeminarStat
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    HRRSS.ProcessSummary();
                    break;

                case "HRF1":
                    FrmRptFinancial1 Financial1 = new FrmRptFinancial1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Financial1.ProcessSummary();
                    break;

                case "HRF8":
                    FrmRptFinancial8 Financial8 = new FrmRptFinancial8
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Financial8.ProcessSummary();
                    break;

                case "HCR6":
                    FrmChartResearch6 ChartResearch6 = new FrmChartResearch6
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    ChartResearch6.ProcessSummary();
                    break;

                case "HRSC2":
                    FrmRptSchool2 School2 = new FrmRptSchool2
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School2.ProcessSummary();
                    break;

                case "HRSC3":
                    FrmRptSchool3 School3 = new FrmRptSchool3
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School3.ProcessSummary();
                    break;

                case "HRSC4":
                    FrmRptSchool4 School4 = new FrmRptSchool4
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School4.ProcessSummary();
                    break;

                case "HRSC5":
                    FrmRptSchool5 School5 = new FrmRptSchool5
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School5.ProcessSummary();
                    break;

                case "HRSC6":
                    FrmRptSchool6 School6 = new FrmRptSchool6
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School6.ProcessSummary();
                    break;

                case "HRSC7":
                    FrmRptSchool7 School7 = new FrmRptSchool7
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School7.ProcessSummary();
                    break;

                case "HRSC9":
                    FrmRptSchool9 School9 = new FrmRptSchool9
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School9.ProcessSummary();
                    break;

                case "HRSC10":
                    FrmRptSchool10 School10 = new FrmRptSchool10
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    School10.ProcessSummary();
                    break;

                case "SBR_FTS":
                    FrmForeignLanguageTeacherAndStudent SBR_FTS = new FrmForeignLanguageTeacherAndStudent
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_FTS.ProcessSummary();
                    break;

                case "SBR_CCCS":
                    FrmCompulsoryCourseCredits SBR_CCCS = new FrmCompulsoryCourseCredits
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_CCCS.ProcessSummary();
                    break;

                case "SBR_GCS":
                    FrmGraduateCreditStructure SBR_GCS = new FrmGraduateCreditStructure
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_GCS.ProcessSummary();
                    break;

                case "SBR_GEEC":
                    FrmSirdGenderEquityEducationCommittee SBR_GEEC = new FrmSirdGenderEquityEducationCommittee
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_GEEC.ProcessSummary();
                    break;

                case "SBR_UFMC":
                    FrmUniversityFundsManagmentCommittee SBR_UFMC = new FrmUniversityFundsManagmentCommittee
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_UFMC.ProcessSummary();
                    break;

                case "SBR_PTAES":
                    FrmPartTimeAssistantExpenditureSourece SBR_PTAES = new FrmPartTimeAssistantExpenditureSourece
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_PTAES.ProcessSummary();
                    break;

                case "SBR_SIE":
                    FrmStipendImpleMentationEffect SBR_SIE = new FrmStipendImpleMentationEffect
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_SIE.ProcessSummary();
                    break;

                case "SBR_AVMEOA":
                    FrmAvgMonthlyExpensesOfAssistant SBR_AVMEOA = new FrmAvgMonthlyExpensesOfAssistant
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_AVMEOA.ProcessSummary();
                    break;

                case "SBR_MOQFSP":
                    FrmMonthlyOfQuotasForSpecialPersonnel SBR_MOQFSP = new FrmMonthlyOfQuotasForSpecialPersonnel
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_MOQFSP.ProcessSummary();
                    break;

                case "SBR_PTAAE":
                    FrmPartTimeAssistantAndExpenditure SBR_PTAAE = new FrmPartTimeAssistantAndExpenditure
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_PTAAE.ProcessSummary();
                    break;

                case "QS1":
                    FrmQuery1 Query1 = new FrmQuery1
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    Query1.ProcessSummary();
                    break;

                case "QB":
                    FrmQueryBook QueryBook = new FrmQueryBook
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    QueryBook.ProcessSummary();
                    //QueryBook.CreateSampleDocument();
                    break;

                case "GemBoxBook":
                    FrmQueryBookByGemBox GemBoxBook = new FrmQueryBookByGemBox
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    GemBoxBook.ProcessSummary();
                    //QueryBook.CreateSampleDocument();
                    break;

                case "QI":
                    FrmRptQueryImport QueryImport = new FrmRptQueryImport
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    QueryImport.ProcessSummary();
                    break;

                case "QSC":
                    FrmStringLevenshteinDistance LevenshteinDistance = new FrmStringLevenshteinDistance
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    LevenshteinDistance.ProcessSummary();
                    break;

                case "QTI":
                    FrmTeacherQuery TeacherQuery = new FrmTeacherQuery
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    TeacherQuery.ProcessSummary();
                    break;

                case "QTIED":
                    FrmRptUlistTeacherExpertiseDifferent teacherExpertiseDifferent = new FrmRptUlistTeacherExpertiseDifferent
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    teacherExpertiseDifferent.ProcessSummary();
                    break;

                case "SYS_B_POSTAL_CODE":
                    FrmPostalCode PostalCode = new FrmPostalCode
                    {
                        strYear = cmbYear.Text.ToString(),
                        strSemester = cmbSemester.SelectedValue.ToString(),
                        DynamicArgList = this.DynamicArgList
                    };
                    PostalCode.ProcessSummary();
                    break;
            }
            Cursor.Current = Cursors.Arrow;
        }

        #region Check Redo Input Data

        private bool CheckData()
        {
            if (cmbYear.Text == "")
            {
                AC.SetErrMsg(strFormName + " Err:請選擇學年度");
                AC.WriteLog();
                cmbYear.Focus();
                return false;
            }
            //if (chkOneDay.Checked == false)
            //{
            //    if (cmbTime.SelectedIndex == -1 || cmbTime.Text.Trim() == "")
            //    {
            //        AC.SetErrMsg(strFormName + " Err:請選擇重/補登資料之時間");
            //        AC.WriteLog();
            //        return false;
            //    }
            //}

            if (cmbSemester.SelectedIndex == -1)
            {
                AC.SetErrMsg(strFormName + " Err:請選擇學期");
                AC.WriteLog();
                cmbSemester.Focus();
                return false;
            }

            return true;
        }

        #endregion Check Redo Input Data

        private void ShowFormName()
        {
            switch (strSumType)
            {
                case "HRSSV1":
                    strFormName = "正式學籍在學學生、轉學生、延畢生人數、全學年均在國外";
                    break;

                case "HRS14":
                    strFormName = "畢業生人數統計表匯入作業";
                    ComboBox Status = new ComboBox();
                    string sql = @"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='STUDENT_STATUS' AND ACTIVE='Y'";
                    DataTable dt = AC.GetDataReader(sql, "");
                    Status.DataSource = dt;
                    Status.DisplayMember = "DATA_NAME";
                    Status.ValueMember = "DATA_ID";
                    Status.SelectedIndex = -1;
                    Status.Location = new System.Drawing.Point(10, 30);
                    Status.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(Status);
                    ComboBox H14Gender = new ComboBox();
                    GenderCombo H14Genderdata = new GenderCombo();
                    H14Genderdata.Binding("", H14Gender, "IDNAME", "VALUE", -1, "請選擇");
                    H14Gender.Location = new System.Drawing.Point(10, 60);
                    H14Gender.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(H14Gender);
                    break;

                case "HRS1":
                    strFormName = "正式學籍在學學生、轉學生、延畢生人數、全學年均在國外";
                    break;

                case "HRS2":
                    strFormName = "原住民人數統計表匯入作業";
                    ComboBox Grade = new ComboBox();
                    GradeCombo Gradedata = new GradeCombo();
                    Gradedata.Binding("", Grade, "IDNAME", "VALUE", -1, "請選擇");
                    Grade.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    Grade.Location = new System.Drawing.Point(10, 30);
                    RptConditionGroup.Controls.Add(Grade);
                    ComboBox Gender = new ComboBox();
                    GenderCombo Genderdata = new GenderCombo();
                    Genderdata.Binding("", Gender, "IDNAME", "VALUE", -1, "請選擇");
                    Gender.Location = new System.Drawing.Point(10, 60);
                    Gender.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(Gender);
                    break;

                case "HRS3":
                    strFormName = "港澳生、陸生學生人數統計表";
                    break;

                case "HRS4":
                    break;

                case "HRS8D":
                    break;

                case "HRS14_1":
                    strFormName = "畢業生人數統計表匯入作業";
                    ComboBox H14_1Status = new ComboBox();
                    string H14_1sql = @"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='STUDENT_STATUS' AND ACTIVE='Y'";
                    DataTable H14_1dt = AC.GetDataReader(H14_1sql, "");
                    H14_1Status.DataSource = H14_1dt;
                    H14_1Status.DisplayMember = "DATA_NAME";
                    H14_1Status.ValueMember = "DATA_ID";
                    H14_1Status.SelectedIndex = -1;
                    H14_1Status.Location = new System.Drawing.Point(10, 30);
                    H14_1Status.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(H14_1Status);
                    ComboBox H14_1Gender = new ComboBox();
                    GenderCombo H14_1Genderdata = new GenderCombo();
                    H14_1Genderdata.Binding("", H14_1Gender, "IDNAME", "VALUE", -1, "請選擇");
                    H14_1Gender.Location = new System.Drawing.Point(10, 60);
                    H14_1Gender.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(H14_1Gender);
                    break;

                case "HRS14_2":
                    break;

                case "HRSC1":
                    strFormName = "校舍建築物（含自有宿舍）面積統計表";
                    break;

                case "HRSC2":
                    strFormName = "校地校舍面積統計表 ";
                    break;

                case "HRR2":
                    strFormName = "專任教師獲頒榮譽獎項統計表";
                    break;

                case "HRR3":
                    strFormName = "專任教師獲Fellow會士、院士榮譽獎項統計表";
                    break;

                case "HRR7":
                    strFormName = "學校承接產學計畫經費統計表";
                    break;

                case "HRR8":
                    strFormName = "學校產學合作單位統計表(3月)";
                    ComboBox ProjectKind = new ComboBox();
                    Research8Combo_PROJECT_KIND ProjectKindCombo = new Research8Combo_PROJECT_KIND();
                    ProjectKindCombo.Binding("", ProjectKind, "IDNAME", "VALUE", -1, "請選擇");
                    ProjectKind.Location = new System.Drawing.Point(10, 60);
                    ProjectKind.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(ProjectKind);
                    ComboBox Object = new ComboBox();
                    Research8Combo_OBJECT ObjectCombo = new Research8Combo_OBJECT();
                    ObjectCombo.Binding("", Object, "IDNAME", "VALUE", -1, "請選擇");
                    Object.Location = new System.Drawing.Point(10, 90);
                    Object.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(Object);
                    break;

                case "HRR9":
                    strFormName = "專利、新品種、授權件數表(3月)";
                    break;

                case "HRR10":
                    strFormName = "各種智慧財產權衍生運用總金額表(3月)";
                    ComboBox Organize = new ComboBox();
                    OrganizeCombo OrganizeCombo = new OrganizeCombo();
                    OrganizeCombo.Binding("", Organize, "IDNAME", "VALUE", -1, "請選擇");
                    Organize.Location = new System.Drawing.Point(10, 60);
                    Organize.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
                    RptConditionGroup.Controls.Add(Organize);
                    break;

                case "HRR11":
                    strFormName = "新創公司數統計表(3月)";
                    break;

                case "HRR12":
                    strFormName = "擔任產學合作計畫／委訓計畫主持人數統計表(3月)";
                    break;

                case "HRR13":
                    strFormName = "專任教師發表專業學術期刊或學報論文統計表(3月)";
                    break;

                case "HRR14":
                    strFormName = "專任教師發表研討會論文明細表(3月)";
                    break;

                case "HRR15":
                    strFormName = "專任教師發表專書(含創作作品集)資料明細表(3月)";
                    break;

                case "HRR16":
                    strFormName = "專任教師展演活動明細表(3月)";
                    break;

                case "HRF1":
                    strFormName = "收支餘絀預、決算表";
                    break;

                case "HRF8":
                    strFormName = "教育經費收支預、決算統計表";
                    break;

                case "QS1":
                    strFormName = "一覽表停招";
                    break;

                default:
                    strFormName = "整合平台匯入作業";
                    break;
            }
            this.Text = strFormName;
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox DropdownList = (ComboBox)sender;
            string Text = DropdownList.Text.ToString();
            string Value = DropdownList.SelectedValue.ToString();
            if (!DynamicArgList.ContainsKey(Text))
                DynamicArgList.Add(Text, Value);
        }

        private void SetYear()
        {
            string sql = @"SELECT DISTINCT YEAR FROM SYS_RPT_MST WHERE ACTIVE='Y'";
            DataTable dt = AC.GetDataReader(sql, "");
            cmbYear.DataSource = null;
            cmbYear.SelectedIndex = -1;
            if (dt.Rows.Count == 0) return;
            cmbYear.DataSource = dt;
            cmbYear.DisplayMember = "YEAR";
            cmbYear.ValueMember = "YEAR";
            cmbYear.SelectedIndex = -1;
        }

        private void SetSemester()
        {
            string sql = @"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='SEMESTER' AND ACTIVE='Y'";
            DataTable dt = AC.GetDataReader(sql, "");
            cmbSemester.DataSource = null;
            cmbSemester.SelectedIndex = -1;
            if (dt.Rows.Count == 0) return;
            cmbSemester.DataSource = dt;
            cmbSemester.DisplayMember = "DATA_NAME";
            cmbSemester.ValueMember = "DATA_ID";
            cmbSemester.SelectedIndex = -1;
        }

        private void RptImportTime_Load(object sender, EventArgs e)
        {
            try
            {
                ShowFormName(); //顯示表單名稱
                DynamicArgList = new Dictionary<string, string>();

                #region WriteLog

                AC.SetErrMsg(strFormName + "開啟");
                AC.WriteLog();

                #endregion WriteLog

                #region ConnDB

                if (!AC.ConnDb())
                {
                    CloseForm("Err");
                    return;
                }

                #endregion ConnDB

                #region show date

                SetYear();
                SetSemester();
                //dtDate.Value = DateTime.Now;
                //if (pnlShift.Visible) SetShiftID();

                #endregion show date

                return;
            }
            catch (Exception ex)
            {
                #region proecess err

                AC.SetErrMsg(strFormName + " Err:" + ex.Message);
                AC.WriteLog();
                CloseForm("Err");

                #endregion proecess err
            }
        }
    }
}