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
        private Dictionary<string, Action> _processDateHandlers;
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
            if (_processDateHandlers == null)
            {
                _processDateHandlers = BuildProcessDateHandlers();
            }

            if (!string.IsNullOrEmpty(strSumType) && _processDateHandlers.TryGetValue(strSumType, out Action handler))
            {
                handler();
            }
            Cursor.Current = Cursors.Arrow;
        }

        private Dictionary<string, Action> BuildProcessDateHandlers()
        {
            return new Dictionary<string, Action>
            {
                {
                    "MOE_TUITION_FEE_STANDARD",
                    () =>
                    {
                        FrmMoeTuitionFeeStandard moeTuitionFeeStandard = new FrmMoeTuitionFeeStandard
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        moeTuitionFeeStandard.ProcessSummary();
                    }
                },
                {
                    "TuitionAndMiscellaneousFeesExemption",
                    () =>
                    {
                        FrmTuitionAndMiscellaneousFeesExemption tuitionAndMiscellaneousFeesExemption = new FrmTuitionAndMiscellaneousFeesExemption
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        tuitionAndMiscellaneousFeesExemption.ProcessSummary();
                    }
                },
                {
                    "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS",
                    () =>
                    {
                        FrmSirdJointDualDegreeStudentsStatistics sirdJointDualDegreeStudentsStatistics = new FrmSirdJointDualDegreeStudentsStatistics(_university, _eduSystem, _period, AC);
                        sirdJointDualDegreeStudentsStatistics.ProcessSummary();
                    }
                },
                {
                    "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION",
                    () =>
                    {
                        FrmSirdInterNationalUniversityCooperation sirdInterNationalUniversityCooperation = new FrmSirdInterNationalUniversityCooperation
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdInterNationalUniversityCooperation.ProcessSummary();
                    }
                },
                {
                    "SIRD_STUDY_SITUATION_STATISTICS",
                    () =>
                    {
                        FrmSirdStudySituationStatistics sirdStudySituationStatistics = new FrmSirdStudySituationStatistics(_university, _eduSystem, _period, AC);
                        sirdStudySituationStatistics.ProcessSummary();
                    }
                },
                {
                    "SIRD_DELAY_GRADUATION_STATISTICS",
                    () =>
                    {
                        FrmSirdDelayGraduation sirdDelayGraduation = new FrmSirdDelayGraduation(_university, _eduSystem, _period, AC);
                        sirdDelayGraduation.ProcessSummary();
                    }
                },
                {
                    "SIRD_ACCOMMODATION_STATUS",
                    () =>
                    {
                        FrmSirdAccommodationStatus sirdAccommodationStatus = new FrmSirdAccommodationStatus
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdAccommodationStatus.ProcessSummary();
                    }
                },
                {
                    "SIRD_ASSISTANCES_FOR_STUDENT",
                    () =>
                    {
                        FrmSirdAssistancesForStudent sirdAssistancesForStudent = new FrmSirdAssistancesForStudent
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdAssistancesForStudent.ProcessSummary();
                    }
                },
                {
                    "SIRD_EMPLOYMENT_COUNSELOR",
                    () =>
                    {
                        FrmSirdEmployMentCounselor sirdEmploymentCounselor = new FrmSirdEmployMentCounselor(_university, _period, AC);
                        sirdEmploymentCounselor.ProcessSummary();
                    }
                },
                {
                    "SIRD_TEACHER_STATISTICS",
                    () =>
                    {
                        FrmSirdTeacherStatistics sirdTeacherStatistics = new FrmSirdTeacherStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdTeacherStatistics.ProcessSummary();
                    }
                },
                {
                    "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS",
                    () =>
                    {
                        FrmSirdContinuingEducationAndExchangeStudentStatistics sirdContinuingEducationAndExchangeStudentsStatistics = new FrmSirdContinuingEducationAndExchangeStudentStatistics("")
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdContinuingEducationAndExchangeStudentsStatistics.ProcessSummary();
                    }
                },
                {
                    "MemberOfTheBoardRelativeByBlood",
                    () =>
                    {
                        FrmMemberOfTheBoardRelativeByBlood sirdMemberOfTheBoardRelativeByBlood = new FrmMemberOfTheBoardRelativeByBlood();
                        sirdMemberOfTheBoardRelativeByBlood.ProcessSummary();
                    }
                },
                {
                    "SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT",
                    () =>
                    {
                        FrmSirdIndustryCooperativeResearchProject sirdIndustryCooperativeResearchProject = new FrmSirdIndustryCooperativeResearchProject
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdIndustryCooperativeResearchProject.ProcessSummary();
                    }
                },
                {
                    "SIRD_RESEARCH_AUTHORIZATION_STATISTICS",
                    () =>
                    {
                        FrmSirdResearchAuthorization sirdResearchAuthorization = new FrmSirdResearchAuthorization
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdResearchAuthorization.ProcessSummary();
                    }
                },
                {
                    "SIRD_INTELLECTUAL_PROPERTY_STATISTICS",
                    () =>
                    {
                        FrmSirdIntellectualProperty sirdIntellectualProperty = new FrmSirdIntellectualProperty
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdIntellectualProperty.ProcessSummary();
                    }
                },
                {
                    "SIRD_TEACHER_RESEARCH_SPONSOR",
                    () =>
                    {
                        FrmSirdTeacherResearchSponsor sirdTeacherResearchSponsor = new FrmSirdTeacherResearchSponsor
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdTeacherResearchSponsor.ProcessSummary();
                    }
                },
                {
                    "SIRD_COMPULSORY_COURSE_CREDITS",
                    () =>
                    {
                        FrmSirdCompulsoryCourseCredits sirdCompulsoryCourseCredits = new FrmSirdCompulsoryCourseCredits
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdCompulsoryCourseCredits.ProcessSummary();
                    }
                },
                {
                    "SIRD_GRADUATE_CREDIT_STRUCTURE",
                    () =>
                    {
                        FrmSirdGraduateCreditStructure sirdGraduateCreditStructure = new FrmSirdGraduateCreditStructure
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sirdGraduateCreditStructure.ProcessSummary();
                    }
                },
                {
                    "SirdFreshmanSourceStatistics",
                    () =>
                    {
                        FrmSirdFreshmanSource freshmanSource = new FrmSirdFreshmanSource();
                        freshmanSource.ProcessSummary();
                    }
                },
                {
                    "UniversityUserUpdate",
                    () =>
                    {
                        FrmUniversityUserUpdate universityUserUpdate = new FrmUniversityUserUpdate();
                        universityUserUpdate.ProcessSummary();
                    }
                },
                {
                    "UniversityContactNotification",
                    () =>
                    {
                        FrmOpendataUserNotification userNotification = new FrmOpendataUserNotification();
                        userNotification.ProcessSummary();
                    }
                },
                {
                    "StudbFllowUpOfStudentStatus",
                    () =>
                    {
                        FrmStudbFllowUpOfStudentStatus studbFllowUpOfStudentStatus = new FrmStudbFllowUpOfStudentStatus();
                        studbFllowUpOfStudentStatus.ProcessSummary();
                    }
                },
                {
                    "StudbFllowUpOfDropOutStudent",
                    () =>
                    {
                        FrmStudbFllowUpOfDropOutStudent studbFllowUpOfDropOutStudent = new FrmStudbFllowUpOfDropOutStudent();
                        studbFllowUpOfDropOutStudent.ProcessSummary();
                    }
                },
                {
                    "StudbStudentStatistics",
                    () =>
                    {
                        FrmStudbStudentStatistics studbStudentStatistics = new FrmStudbStudentStatistics(_period, _university, _sysSequence);
                        studbStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "RegularTeacherReducingTeachingHours",
                    () =>
                    {
                        FrmRegularTeacherReducingTeachingHours regularTeacherReducingTeachingHours = new FrmRegularTeacherReducingTeachingHours();
                        regularTeacherReducingTeachingHours.ProcessSummary();
                    }
                },
                {
                    "SirdParticipationStatisticscs",
                    () =>
                    {
                        FrmSirdParticipation participation = new FrmSirdParticipation();
                        participation.ProcessSummary();
                    }
                },
                {
                    "SirdUniversityOutsideTeachingStaffPayAndRate",
                    () =>
                    {
                        FrmSirdUniversityOutsideTeachingStaffPayAndRate outsideTeachingStaffPayAndRate = new FrmSirdUniversityOutsideTeachingStaffPayAndRate();
                        outsideTeachingStaffPayAndRate.ProcessSummary();
                    }
                },
                {
                    "SirdUniversityOutsideTechnicianPayAndRate",
                    () =>
                    {
                        FrmSirdUniversityOutsideTechnicianPayAndRate outsideTechnicianPayAndRate = new FrmSirdUniversityOutsideTechnicianPayAndRate();
                        outsideTechnicianPayAndRate.ProcessSummary();
                    }
                },
                {
                    "StatUniversityTeacherType",
                    () =>
                    {
                        FrmStatUniversityTeacherType statUniversityTeacherType = new FrmStatUniversityTeacherType();
                        statUniversityTeacherType.ProcessSummary();
                    }
                },
                {
                    "SirdUniversityOutsideTeacherAndRate",
                    () =>
                    {
                        FrmSirdUniversityOutsideTeacherAndRate outsideTeacherAndRate = new FrmSirdUniversityOutsideTeacherAndRate();
                        outsideTeacherAndRate.ProcessSummary();
                    }
                },
                {
                    "SirdUniversityUnqualifiedAcadDirector",
                    () =>
                    {
                        FrmSirdUniversityUnqualifiedAcadDirector sirdUniversityUnqualifiedAcadDirector = new FrmSirdUniversityUnqualifiedAcadDirector();
                        sirdUniversityUnqualifiedAcadDirector.ProcessSummary();
                    }
                },
                {
                    "MoePartTimeTeacherEmploymentSituation",
                    () =>
                    {
                        FrmMoePartTimeTeacherEmploymentSituation moePartTimeTeacherEmploymentSituation = new FrmMoePartTimeTeacherEmploymentSituation();
                        moePartTimeTeacherEmploymentSituation.ProcessSummary();
                    }
                },
                {
                    "SirdUniversityRegularResearchers",
                    () =>
                    {
                        FrmSirdUniversityRegularResearchers sirdUniversityRegularResearchers = new FrmSirdUniversityRegularResearchers();
                        sirdUniversityRegularResearchers.ProcessSummary();
                    }
                },
                {
                    "SirdFullTeacherAndForeignExpertAcadExchange",
                    () =>
                    {
                        FrmSirdFullTeacherAndForeignExpertAcadExchange sirdFullTeacherAndForeignExpertAcadExchange = new FrmSirdFullTeacherAndForeignExpertAcadExchange();
                        sirdFullTeacherAndForeignExpertAcadExchange.ProcessSummary();
                    }
                },
                {
                    "SirdInternationalAndCorssStraitSeminar",
                    () =>
                    {
                        FrmSirdInternationalAndCorssStraitSeminar sirdInternationalAndCorssStraitSeminar = new FrmSirdInternationalAndCorssStraitSeminar();
                        sirdInternationalAndCorssStraitSeminar.ProcessSummary();
                    }
                },
                {
                    "RegularTeacherTeachingHoursGreaterThanRules",
                    () =>
                    {
                        FrmRegularTeacherTeachingHoursGreaterThanRules regularTeacherTeachingHoursGreaterThanRules = new FrmRegularTeacherTeachingHoursGreaterThanRules();
                        regularTeacherTeachingHoursGreaterThanRules.ProcessSummary();
                    }
                },
                {
                    "SirdRegularTeacherActivities",
                    () =>
                    {
                        FrmSirdRegularTeacherActivities sirdRegularTeacherActivities = new FrmSirdRegularTeacherActivities();
                        sirdRegularTeacherActivities.ProcessSummary();
                    }
                },
                {
                    "SirdRegularTeacherPromotionStatistics",
                    () =>
                    {
                        FrmSirdRegularTeacherPromotionStatistics sirdRegularTeacherPromotionStatistics = new FrmSirdRegularTeacherPromotionStatistics();
                        sirdRegularTeacherPromotionStatistics.ProcessSummary();
                    }
                },
                {
                    "SirdPartTimeTeacherHourlyFare",
                    () =>
                    {
                        FrmSirdPartTimeTeacherHourlyFare sirdPartTimeTeacherHourlyFare = new FrmSirdPartTimeTeacherHourlyFare();
                        sirdPartTimeTeacherHourlyFare.ProcessSummary();
                    }
                },
                {
                    "SirdFullTimeTeacherArrears",
                    () =>
                    {
                        FrmFullTimeTeacherArrears sirdFullTimeTeacherArrears = new FrmFullTimeTeacherArrears();
                        sirdFullTimeTeacherArrears.ProcessSummary();
                    }
                },
                {
                    "SirdDirectorAndSupervisorList",
                    () =>
                    {
                        FrmSirdDirectorAndSupervisorList sirdDirectorAndSupervisorList = new FrmSirdDirectorAndSupervisorList();
                        sirdDirectorAndSupervisorList.ProcessSummary();
                    }
                },
                {
                    "SirdOpenDataWebSiteList",
                    () =>
                    {
                        FrmSirdOpenDataWebSiteList sirdOpenDataWebSiteList = new FrmSirdOpenDataWebSiteList();
                        sirdOpenDataWebSiteList.ProcessSummary();
                    }
                },
                {
                    "SirdSchoolFeesChargesStandards",
                    () =>
                    {
                        FrmSirdSchoolFeesChargesStandards sirdSchoolFeesChargesStandards = new FrmSirdSchoolFeesChargesStandards();
                        sirdSchoolFeesChargesStandards.ProcessSummary();
                    }
                },
                {
                    "ForeignLanguageTeacherAndStudent",
                    () =>
                    {
                        ImportExcel.OpenData.School.FrmForeignLanguageTeacherAndStudent foreignLanguageTeacherAndStudent = new ImportExcel.OpenData.School.FrmForeignLanguageTeacherAndStudent();
                        foreignLanguageTeacherAndStudent.ProcessSummary();
                    }
                },
                {
                    "SirdInternationalUniversityCollaboration",
                    () =>
                    {
                        FrmSirdInternationalUniversityCollaboration sirdInternationalUniversityCollaboration = new FrmSirdInternationalUniversityCollaboration();
                        sirdInternationalUniversityCollaboration.ProcessSummary();
                    }
                },
                {
                    "SirdStudentOutSideSchoolTraining",
                    () =>
                    {
                        FrmSirdStudentOutSideSchoolTraining sirdStudentOutSideSchoolTraining = new FrmSirdStudentOutSideSchoolTraining();
                        sirdStudentOutSideSchoolTraining.ProcessSummary();
                    }
                },
                {
                    "StudentInternshipInstitution",
                    () =>
                    {
                        FrmStudentInternshipInstitution studentInternshipInstitution = new FrmStudentInternshipInstitution();
                        studentInternshipInstitution.ProcessSummary();
                    }
                },
                {
                    "SirdStudentCounselingAndGuidance",
                    () =>
                    {
                        FrmSirdStudentCounselingAndGuidance sirdStudentCounselingAndGuidance = new FrmSirdStudentCounselingAndGuidance();
                        sirdStudentCounselingAndGuidance.ProcessSummary();
                    }
                },
                {
                    "SirdCollegeGrandPeopleStatisticsAndDegreeInfo",
                    () =>
                    {
                        FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo sirdCollegeGrandPeopleStatisticsAndDegreeInfo = new FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo();
                        sirdCollegeGrandPeopleStatisticsAndDegreeInfo.ProcessSummary();
                    }
                },
                {
                    "SirdGraudatedMasterAndDoctorateThesis",
                    () =>
                    {
                        FrmSirdGraudatedMasterAndDoctorateThesis sirdGraudatedMasterAndDoctorateThesis = new FrmSirdGraudatedMasterAndDoctorateThesis();
                        sirdGraudatedMasterAndDoctorateThesis.ProcessSummary();
                    }
                },
                {
                    "SirdStudyProgramingSituation",
                    () =>
                    {
                        FrmSirdStudyProgramingSituation sirdStudyProgramingSituation = new FrmSirdStudyProgramingSituation();
                        sirdStudyProgramingSituation.ProcessSummary();
                    }
                },
                {
                    "PartTimeTeacherRecruitment",
                    () =>
                    {
                        FrmPartTimeTeacherRecruitment partTimeTeacherRecruitment = new FrmPartTimeTeacherRecruitment();
                        partTimeTeacherRecruitment.ProcessSummary();
                    }
                },
                {
                    "MoePartTimeStudentAssistant",
                    () =>
                    {
                        FrmMoePartTimeStudentAssistant moePartTimeStudentAssistant = new FrmMoePartTimeStudentAssistant();
                        moePartTimeStudentAssistant.ProcessSummary();
                    }
                },
                {
                    "PaymentOfAcademic",
                    () =>
                    {
                        FrmPaymentOfAcademic paymentOfAcademic = new FrmPaymentOfAcademic();
                        paymentOfAcademic.ProcessSummary();
                    }
                },
                {
                    "PrivateUniversityBackPay",
                    () =>
                    {
                        FrmPrivateUniversityBackPay privateUniversityBackPay = new FrmPrivateUniversityBackPay();
                        privateUniversityBackPay.ProcessSummary();
                    }
                },
                {
                    "WorkingAfterRetirement",
                    () =>
                    {
                        FrmWorkingAfterRetirement workingAfterRetirement = new FrmWorkingAfterRetirement();
                        workingAfterRetirement.ProcessSummary();
                    }
                },
                {
                    "StatTeacherTeachingRatio",
                    () =>
                    {
                        FrmStatTeacherTeachingRatio frmStatTeacherTeachingRatio = new FrmStatTeacherTeachingRatio();
                        frmStatTeacherTeachingRatio.ProcessSummary();
                    }
                },
                {
                    "MoePartTimeStudentAssistantImplementation",
                    () =>
                    {
                        FrmMoePartTimeStudentAssistantImplementation moePartTimeStudentAssistantImplementation = new FrmMoePartTimeStudentAssistantImplementation();
                        moePartTimeStudentAssistantImplementation.ProcessSummary();
                    }
                },
                {
                    "StudentInternshipSituation",
                    () =>
                    {
                        FrmStudentInternshipSituation studentInternshipSituation = new FrmStudentInternshipSituation();
                        studentInternshipSituation.ProcessSummary();
                    }
                },
                {
                    "MoePartTimeStudentAssistantAvgSalary",
                    () =>
                    {
                        FrmMoePartTimeStudentAssistantAvgSalary moePartTimeStudentAssistantAvgSalary = new FrmMoePartTimeStudentAssistantAvgSalary();
                        moePartTimeStudentAssistantAvgSalary.ProcessSummary();
                    }
                },
                {
                    "StatStudentRetentionRateStatistics",
                    () =>
                    {
                        FrmStatStudentRetentionRateStatistics statStudentRetentionRateStatistics = new FrmStatStudentRetentionRateStatistics();
                        statStudentRetentionRateStatistics.ProcessSummary();
                    }
                },
                {
                    "PartTimeTeacherNotRehireReason",
                    () =>
                    {
                        FrmPartTimeTeacherNotRehireReasons paymentOfAcademicResearchAndBackPay = new FrmPartTimeTeacherNotRehireReasons();
                        paymentOfAcademicResearchAndBackPay.ProcessSummary();
                    }
                },
                {
                    "MoeNonRegularTeacherAvgSalary",
                    () =>
                    {
                        FrmMoeNonRegularTeacherAvgSalary moeNonRegularTeacherAvgSalary = new FrmMoeNonRegularTeacherAvgSalary(_university, AC);
                        moeNonRegularTeacherAvgSalary.ProcessSummary();
                    }
                },
                {
                    "MoeNonRegularTeacherStatistics",
                    () =>
                    {
                        FrmMoeNonRegularTeacherStatistics moeNonRegularTeacherStatistics = new FrmMoeNonRegularTeacherStatistics();
                        moeNonRegularTeacherStatistics.ProcessSummary();
                    }
                },
                {
                    "StatStudentRetentionRate",
                    () =>
                    {
                        FrmStatStudentRetentionRateStatistics statStudentRetentionRate = new FrmStatStudentRetentionRateStatistics();
                        statStudentRetentionRate.ProcessSummary();
                    }
                },
                {
                    "StatUniversityTeacherStudentRatio",
                    () =>
                    {
                        FrmStatUniversityTeacherStudentRatio statUniversityTeacherStudentRatio = new FrmStatUniversityTeacherStudentRatio();
                        statUniversityTeacherStudentRatio.ProcessSummary();
                    }
                },
                {
                    "RegularTeacherTeachingHours",
                    () =>
                    {
                        FrmRegularTeacherTeachingHours regularTeacherTeachingHours = new FrmRegularTeacherTeachingHours();
                        regularTeacherTeachingHours.ProcessSummary();
                    }
                },
                {
                    "MoeLectureInfo",
                    () =>
                    {
                        FrmMoeLectureInfo moeLectureInfo = new FrmMoeLectureInfo(_university);
                        moeLectureInfo.ProcessSummary();
                    }
                },
                {
                    "UlistErrorExport",
                    () =>
                    {
                        FrmUlistErrorExport ulistErrorExport = new FrmUlistErrorExport();
                        ulistErrorExport.ProcessSummary();
                    }
                },
                {
                    "UlistWebAddressExport",
                    () =>
                    {
                        FrmWebAddressError webAddressError = new FrmWebAddressError();
                        webAddressError.ProcessSummary();
                    }
                },
                {
                    "MOE_TUITION_REMISSION",
                    () =>
                    {
                        FrmMoeTuitionRemission moeTuitionRemission = new FrmMoeTuitionRemission();
                        moeTuitionRemission.ProcessSummary();
                    }
                },
                {
                    "STAT_STUDENT_STATISTICS",
                    () => { _statStudentStatistics.ProcessSummary(); }
                },
                {
                    "STAT_FOREIGN_STUDENT_STATISTICS",
                    () =>
                    {
                        FrmStatForeignStudentStatistics statForeignStudentStatistics = new FrmStatForeignStudentStatistics(_university);
                        statForeignStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS",
                    () =>
                    {
                        FrmStatDepartmentRegistrationRateStatistics statDepartmentRegistrationRateStatistics = new FrmStatDepartmentRegistrationRateStatistics(_university, _period, AC);
                        statDepartmentRegistrationRateStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS",
                    () =>
                    {
                        FrmStatSystemRegistrationRateStatistics statSystemRegistrationRateStatistics = new FrmStatSystemRegistrationRateStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statSystemRegistrationRateStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS",
                    () =>
                    {
                        FrmStatUniversityRegistrationRateStatistics statUniversityRegistrationRateStatistics = new FrmStatUniversityRegistrationRateStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversityRegistrationRateStatistics.ProcessSummary();
                    }
                },
                {
                    "SirdSpinOutAndCooperative",
                    () =>
                    {
                        FrmSirdSpinOutAndCooperativeInfo sirdSpinOutAndCooperativeInfo = new FrmSirdSpinOutAndCooperativeInfo(_period, _university, _sysSequence);
                        sirdSpinOutAndCooperativeInfo.ProcessSummary();
                    }
                },
                {
                    "STAT_SUSPEND_STUDENT_STATISTICS",
                    () =>
                    {
                        FrmStatSuspendStudentStatistics statSuspendStudentStatistics = new FrmStatSuspendStudentStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statSuspendStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS",
                    () =>
                    {
                        FrmStatUniversitySuspendStudentStatistics statUniversitySuspendStudentStatistics = new FrmStatUniversitySuspendStudentStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversitySuspendStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_DROP_OUT_STUDENT_STATISTICS",
                    () =>
                    {
                        OpenData.FrmStatDropOutStudentStatistics statDropOutStudentStatistics = new OpenData.FrmStatDropOutStudentStatistics(_university);
                        statDropOutStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS",
                    () =>
                    {
                        FrmStatUniversityDropOutStudentStatistics statUniversityDropOutStudentStatistics = new FrmStatUniversityDropOutStudentStatistics(_university);
                        statUniversityDropOutStudentStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_TEACHER_STATISTICS",
                    () =>
                    {
                        FrmStatUniversityTeacherStatistics statUniversityTeacherStatistics = new FrmStatUniversityTeacherStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversityTeacherStatistics.ProcessSummary();
                    }
                },
                {
                    "StatTeacherIntegation",
                    () =>
                    {
                        FrmStatTeacherIntegation frmStatTeacherIntegation = new FrmStatTeacherIntegation();
                        frmStatTeacherIntegation.ProcessSummary();
                    }
                },
                {
                    "StatTeacherSerialNumber",
                    () =>
                    {
                        FrmStatTeacherSerialNumber frmStatTeacherSerialNumber = new FrmStatTeacherSerialNumber();
                        frmStatTeacherSerialNumber.ProcessSummary();
                    }
                },
                {
                    "STAT_TEACHER_STATISTICS",
                    () =>
                    {
                        FrmStatTeacherStatistics statTeacherStatistics = new FrmStatTeacherStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statTeacherStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_FOREIGN_TEACHER_STATISTICS",
                    () =>
                    {
                        FrmStatForeignTeacherStatistics statForeignTeacherStatistics = new FrmStatForeignTeacherStatistics
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statForeignTeacherStatistics.ProcessSummary();
                    }
                },
                {
                    "STAT_REGULAR_TEACHER_GROWTH_RATE",
                    () =>
                    {
                        FrmStatRegularTeacherGrowthRate regularTeacherGrowthRate = new FrmStatRegularTeacherGrowthRate
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        regularTeacherGrowthRate.ProcessSummary();
                    }
                },
                {
                    "STAT_ACCOMMODATION_STATUS",
                    () =>
                    {
                        FrmStatAccommodationStatus sataAccommodationStatus = new FrmStatAccommodationStatus
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sataAccommodationStatus.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_LIBEARY",
                    () =>
                    {
                        FrmStatUniversityLibeary statUniversityLibeary = new FrmStatUniversityLibeary
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversityLibeary.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_LIBEARY_AVG_FEE",
                    () =>
                    {
                        FrmStatUniversityLibearyAvgFee statUniversityLibearyAvgFee = new FrmStatUniversityLibearyAvgFee
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversityLibearyAvgFee.ProcessSummary();
                    }
                },
                {
                    "STAT_UNIVERSITY_AREA_OF_LAND",
                    () =>
                    {
                        FrmStatUniversityAreaOfLand statUniversityAreaOfLand = new FrmStatUniversityAreaOfLand
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statUniversityAreaOfLand.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_CASH_FLOWS_STATEMENT",
                    () =>
                    {
                        FrmAccountingCashFlowsStatement accountingCashFlowsStatement = new FrmAccountingCashFlowsStatement
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingCashFlowsStatement.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_TUITIONS_FEES_INCOME",
                    () =>
                    {
                        FrmAccountingTuitionsFeesIncome accountingTuitionsFeesIncome = new FrmAccountingTuitionsFeesIncome
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingTuitionsFeesIncome.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_BALANCE_SHEET",
                    () =>
                    {
                        FrmAccountingBalanceSheet accountingBalanceSheet = new FrmAccountingBalanceSheet
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingBalanceSheet.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_PRIVATE_ALL_INCOMES",
                    () =>
                    {
                        FrmAccountingPrivateAllIncomes accountingPrivateAllIncomes = new FrmAccountingPrivateAllIncomes
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingPrivateAllIncomes.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE",
                    () =>
                    {
                        FrmAccountingPrivateCurrentExpenditure privateCurrentExpenditure = new FrmAccountingPrivateCurrentExpenditure
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        privateCurrentExpenditure.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",
                    () =>
                    {
                        FrmAccountingPrivateCapitalExpenditure accountingPrivateCapitalExpenditure = new FrmAccountingPrivateCapitalExpenditure
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingPrivateCapitalExpenditure.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_WEB_ADDRESS",
                    () =>
                    {
                        FrmAccountingWebAddress accountingWebAddress = new FrmAccountingWebAddress
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingWebAddress.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_RELATED_RATIO",
                    () =>
                    {
                        FrmAccountingRelatedRatio accountingRelatedRatio = new FrmAccountingRelatedRatio
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingRelatedRatio.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_FINANCIAL_SITUATION",
                    () =>
                    {
                        FrmAccountingFinancialSituation accountingFinancialSituation = new FrmAccountingFinancialSituation
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingFinancialSituation.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_FINANCIAL_RATIO",
                    () =>
                    {
                        FrmAccountingFinancialRatio accountingFinancialRatio = new FrmAccountingFinancialRatio
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        accountingFinancialRatio.ProcessSummary();
                    }
                },
                {
                    "ACCOUNTING_BALANCE_OF_PAYMENTS",
                    () =>
                    {
                        FrmAccountingBalanceOfPayments accountingBalanceOfPayments = new FrmAccountingBalanceOfPayments(_period, _university, _sysSequence);
                        accountingBalanceOfPayments.ProcessSummary();
                    }
                },
                {
                    "InstituionalEvaluation",
                    () =>
                    {
                        FrmInstituionalEvaluation instituionalEvaluation = new FrmInstituionalEvaluation(_period, _university, _sysSequence);
                        instituionalEvaluation.ProcessSummary();
                    }
                },
                {
                    "StatISCED_F",
                    () =>
                    {
                        FrmStatISCED_FService statISCED_F = new FrmStatISCED_FService
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statISCED_F.ProcessSummary();
                    }
                },
                {
                    "STAT_ISCED_MTL",
                    () =>
                    {
                        FrmStatISCED_F_DetialService statISCED_MTL = new FrmStatISCED_F_DetialService
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        statISCED_MTL.ProcessSummary();
                    }
                },
                {
                    "SBR_FTS",
                    () =>
                    {
                        FrmForeignLanguageTeacherAndStudent sbrFts = new FrmForeignLanguageTeacherAndStudent
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        sbrFts.ProcessSummary();
                    }
                },
                {
                    "QS1",
                    () =>
                    {
                        FrmQuery1 query1 = new FrmQuery1
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        query1.ProcessSummary();
                    }
                },
                {
                    "QB",
                    () =>
                    {
                        FrmQueryBook queryBook = new FrmQueryBook
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        queryBook.ProcessSummary();
                    }
                },
                {
                    "GemBoxBook",
                    () =>
                    {
                        FrmQueryBookByGemBox gemBoxBook = new FrmQueryBookByGemBox
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        gemBoxBook.ProcessSummary();
                    }
                },
                {
                    "QI",
                    () =>
                    {
                        FrmRptQueryImport queryImport = new FrmRptQueryImport
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        queryImport.ProcessSummary();
                    }
                },
                {
                    "QSC",
                    () =>
                    {
                        FrmStringLevenshteinDistance levenshteinDistance = new FrmStringLevenshteinDistance
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        levenshteinDistance.ProcessSummary();
                    }
                },
                {
                    "QTI",
                    () =>
                    {
                        FrmTeacherQuery teacherQuery = new FrmTeacherQuery
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        teacherQuery.ProcessSummary();
                    }
                },
                {
                    "QTIED",
                    () =>
                    {
                        FrmRptUlistTeacherExpertiseDifferent teacherExpertiseDifferent = new FrmRptUlistTeacherExpertiseDifferent
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        teacherExpertiseDifferent.ProcessSummary();
                    }
                },
                {
                    "SYS_B_POSTAL_CODE",
                    () =>
                    {
                        FrmPostalCode postalCode = new FrmPostalCode
                        {
                            DynamicArgList = this.DynamicArgList
                        };
                        postalCode.ProcessSummary();
                    }
                }
            };
        }

        #region Check Redo Input Data

        private bool CheckData()
        {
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
