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
                    FrmStudbStudentStatistics StudbStudentStatistics = new FrmStudbStudentStatistics(_period,_university,_sysSequence);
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
                case "SBR_FTS":
                    FrmForeignLanguageTeacherAndStudent SBR_FTS = new FrmForeignLanguageTeacherAndStudent
                    {
                        DynamicArgList = this.DynamicArgList
                    };
                    SBR_FTS.ProcessSummary();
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