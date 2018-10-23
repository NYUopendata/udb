using ImportExcel.HEIP.Research;
using ImportExcel.HEIP.Teacher;
using ImportExcel.OpenData;
using ImportExcel.StatService;
using ImportExcel.Ulist;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class RptImportTime : Form
    {
        public string strSumType = "";         //補登類型
        private string strFormName = "";                //畫面名稱
        private Dictionary<string, string> DynamicArgList;
        private Agent_Conn AC = new Agent_Conn();

        public RptImportTime()
        {
            InitializeComponent();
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
                    FrmS1_SUM_VIEW S1_SUM_VIEW = new FrmS1_SUM_VIEW();
                    S1_SUM_VIEW.strYear = cmbYear.Text.ToString();
                    S1_SUM_VIEW.strSemester = cmbSemester.SelectedValue.ToString();
                    S1_SUM_VIEW.DynamicArgList = this.DynamicArgList;
                    S1_SUM_VIEW.ProcessSummary();
                    break;

                case "HRSSV2":
                    FrmRptS2SumView S2SumView = new FrmRptS2SumView();
                    S2SumView.strYear = cmbYear.Text.ToString();
                    S2SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S2SumView.DynamicArgList = this.DynamicArgList;
                    S2SumView.ProcessSummary();
                    break;

                case "HRSSV3":
                    FrmRptAboriginalStudentStatView S3SumView = new FrmRptAboriginalStudentStatView();
                    S3SumView.strYear = cmbYear.Text.ToString();
                    S3SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S3SumView.DynamicArgList = this.DynamicArgList;
                    S3SumView.ProcessSummary();
                    break;

                case "HRSSV4":
                    FrmRptS4SumView S4SumView = new FrmRptS4SumView();
                    S4SumView.strYear = cmbYear.Text.ToString();
                    S4SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S4SumView.DynamicArgList = this.DynamicArgList;
                    S4SumView.ProcessSummary();
                    break;
                case "MOE_TUITION_FEE_STANDARD":
                    FrmMoeTuitionFeeStandard MoeTuitionFeeStandard = new FrmMoeTuitionFeeStandard();
                    MoeTuitionFeeStandard.strYear = cmbYear.Text.ToString();
                    MoeTuitionFeeStandard.strSemester = cmbSemester.SelectedValue.ToString();
                    MoeTuitionFeeStandard.DynamicArgList = this.DynamicArgList;
                    MoeTuitionFeeStandard.ProcessSummary();
                    break;
                case "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS":
                    FrmSirdJointDualDegreeStudentsStatistics SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS = new FrmSirdJointDualDegreeStudentsStatistics();
                    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.strYear = cmbYear.Text.ToString();
                    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.DynamicArgList = this.DynamicArgList;
                    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.ProcessSummary();
                    break;
                case "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION":
                    FrmSirdInterNationalUniversityCooperation SirdInterNationalUniversityCooperation = new FrmSirdInterNationalUniversityCooperation();
                    SirdInterNationalUniversityCooperation.strYear = cmbYear.Text.ToString();
                    SirdInterNationalUniversityCooperation.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdInterNationalUniversityCooperation.DynamicArgList = this.DynamicArgList;
                    SirdInterNationalUniversityCooperation.ProcessSummary();
                    break;

                case "SIRD_STUDY_SITUATION_STATISTICS":
                    FrmSirdStudySituationStatistics SIRD_STUDY_SITUATION_STATISTICS = new FrmSirdStudySituationStatistics();
                    SIRD_STUDY_SITUATION_STATISTICS.strYear = cmbYear.Text.ToString();
                    SIRD_STUDY_SITUATION_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_STUDY_SITUATION_STATISTICS.DynamicArgList = this.DynamicArgList;
                    SIRD_STUDY_SITUATION_STATISTICS.ProcessSummary();
                    break;
                case "SIRD_DELAY_GRADUATION_STATISTICS":
                    FrmSirdDelayGraduation SirdDelayGraduation = new FrmSirdDelayGraduation();
                    SirdDelayGraduation.strYear = cmbYear.Text.ToString();
                    SirdDelayGraduation.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdDelayGraduation.DynamicArgList = this.DynamicArgList;
                    SirdDelayGraduation.ProcessSummary();
                    break;
                case "SIRD_ACCOMMODATION_STATUS":
                    FrmSirdAccommodationStatus SIRD_ACCOMMODATION_STATUS = new FrmSirdAccommodationStatus();
                    SIRD_ACCOMMODATION_STATUS.strYear = cmbYear.Text.ToString();
                    SIRD_ACCOMMODATION_STATUS.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_ACCOMMODATION_STATUS.DynamicArgList = this.DynamicArgList;
                    SIRD_ACCOMMODATION_STATUS.ProcessSummary();
                    break;
                case "SIRD_ASSISTANCES_FOR_STUDENT":
                    FrmSirdAssistancesForStudent SIRD_ASSISTANCES_FOR_STUDENT = new FrmSirdAssistancesForStudent();
                    SIRD_ASSISTANCES_FOR_STUDENT.strYear = cmbYear.Text.ToString();
                    SIRD_ASSISTANCES_FOR_STUDENT.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_ASSISTANCES_FOR_STUDENT.DynamicArgList = this.DynamicArgList;
                    SIRD_ASSISTANCES_FOR_STUDENT.ProcessSummary();
                    break;
                case "SIRD_EMPLOYMENT_COUNSELOR":
                    FrmSirdEmployMentCounselor SIRD_EMPLOYMENT_COUNSELOR = new FrmSirdEmployMentCounselor();
                    SIRD_EMPLOYMENT_COUNSELOR.strYear = cmbYear.Text.ToString();
                    SIRD_EMPLOYMENT_COUNSELOR.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_EMPLOYMENT_COUNSELOR.DynamicArgList = this.DynamicArgList;
                    SIRD_EMPLOYMENT_COUNSELOR.ProcessSummary();
                    break;
                case "SIRD_TEACHER_STATISTICS":
                    FrmSirdTeacherStatistics SIRD_TEACHER_STATISTICS = new FrmSirdTeacherStatistics();
                    SIRD_TEACHER_STATISTICS.strYear = cmbYear.Text.ToString();
                    SIRD_TEACHER_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_TEACHER_STATISTICS.DynamicArgList = this.DynamicArgList;
                    SIRD_TEACHER_STATISTICS.ProcessSummary();
                    break;
                case "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS":
                    FrmSirdContinuingEducationAndExchangeStudentStatistics SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS = new FrmSirdContinuingEducationAndExchangeStudentStatistics();
                    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.strYear = cmbYear.Text.ToString();
                    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.DynamicArgList = this.DynamicArgList;
                    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.ProcessSummary();
                    break;
                case "SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT":
                    FrmSirdIndustryCooperativeResearchProject SirdIndustryCooperativeResearchProject = new FrmSirdIndustryCooperativeResearchProject();
                    SirdIndustryCooperativeResearchProject.strYear = cmbYear.Text.ToString();
                    SirdIndustryCooperativeResearchProject.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdIndustryCooperativeResearchProject.DynamicArgList = this.DynamicArgList;
                    SirdIndustryCooperativeResearchProject.ProcessSummary();
                    break;
                case "SIRD_RESEARCH_AUTHORIZATION_STATISTICS":
                    FrmSirdResearchAuthorization SirdResearchAuthorization = new FrmSirdResearchAuthorization();
                    SirdResearchAuthorization.strYear = cmbYear.Text.ToString();
                    SirdResearchAuthorization.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdResearchAuthorization.DynamicArgList = this.DynamicArgList;
                    SirdResearchAuthorization.ProcessSummary();
                    break;

                case "SIRD_INTELLECTUAL_PROPERTY_STATISTICS":
                    FrmSirdIntellectualProperty SirdIntellectualProperty = new FrmSirdIntellectualProperty();
                    SirdIntellectualProperty.strYear = cmbYear.Text.ToString();
                    SirdIntellectualProperty.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdIntellectualProperty.DynamicArgList = this.DynamicArgList;
                    SirdIntellectualProperty.ProcessSummary();
                    break;

                case "SIRD_TEACHER_RESEARCH_SPONSOR":
                    FrmSirdTeacherResearchSponsor SirdTeacherResearchSponsor = new FrmSirdTeacherResearchSponsor();
                    SirdTeacherResearchSponsor.strYear = cmbYear.Text.ToString();
                    SirdTeacherResearchSponsor.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdTeacherResearchSponsor.DynamicArgList = this.DynamicArgList;
                    SirdTeacherResearchSponsor.ProcessSummary();
                    break;
                case "SIRD_COMPULSORY_COURSE_CREDITS":
                    FrmSirdCompulsoryCourseCredits SirdCompulsoryCourseCredits = new FrmSirdCompulsoryCourseCredits();
                    SirdCompulsoryCourseCredits.strYear = cmbYear.Text.ToString();
                    SirdCompulsoryCourseCredits.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdCompulsoryCourseCredits.DynamicArgList = this.DynamicArgList;
                    SirdCompulsoryCourseCredits.ProcessSummary();
                    break;
                case "SIRD_GRADUATE_CREDIT_STRUCTURE":
                    FrmSirdGraduateCreditStructure SirdGraduateCreditStructure = new FrmSirdGraduateCreditStructure();
                    SirdGraduateCreditStructure.strYear = cmbYear.Text.ToString();
                    SirdGraduateCreditStructure.strSemester = cmbSemester.SelectedValue.ToString();
                    SirdGraduateCreditStructure.DynamicArgList = this.DynamicArgList;
                    SirdGraduateCreditStructure.ProcessSummary();
                    break;
                case "STAT_STUDENT_STATISTICS":
                    FrmStatStudentStatistics STAT_STUDENT_STATISTICS = new FrmStatStudentStatistics();
                    STAT_STUDENT_STATISTICS.strYear = cmbYear.Text.ToString();
                    STAT_STUDENT_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    STAT_STUDENT_STATISTICS.DynamicArgList = this.DynamicArgList;
                    STAT_STUDENT_STATISTICS.ProcessSummary();
                    break;
                case "STAT_FOREIGN_STUDENT_STATISTICS":
                    FrmStatForeignStudentStatistics STAT_FOREIGN_STUDENT_STATISTICS = new FrmStatForeignStudentStatistics();
                    STAT_FOREIGN_STUDENT_STATISTICS.strYear = cmbYear.Text.ToString();
                    STAT_FOREIGN_STUDENT_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    STAT_FOREIGN_STUDENT_STATISTICS.DynamicArgList = this.DynamicArgList;
                    STAT_FOREIGN_STUDENT_STATISTICS.ProcessSummary();
                    break;
                case "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS":
                    FrmStatDepartmentRegistrationRateStatistics StatDepartmentRegistrationRateStatistics = new FrmStatDepartmentRegistrationRateStatistics();
                    StatDepartmentRegistrationRateStatistics.strYear = cmbYear.Text.ToString();
                    StatDepartmentRegistrationRateStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatDepartmentRegistrationRateStatistics.DynamicArgList = this.DynamicArgList;
                    StatDepartmentRegistrationRateStatistics.ProcessSummary();
                    break;
                case "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS":
                    FrmStatSystemRegistrationRateStatistics StatSystemRegistrationRateStatistics = new FrmStatSystemRegistrationRateStatistics();
                    StatSystemRegistrationRateStatistics.strYear = cmbYear.Text.ToString();
                    StatSystemRegistrationRateStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatSystemRegistrationRateStatistics.DynamicArgList = this.DynamicArgList;
                    StatSystemRegistrationRateStatistics.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS":
                    FrmStatUniversityRegistrationRateStatistics StatUniversityRegistrationRateStatistics = new FrmStatUniversityRegistrationRateStatistics();
                    StatUniversityRegistrationRateStatistics.strYear = cmbYear.Text.ToString();
                    StatUniversityRegistrationRateStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityRegistrationRateStatistics.DynamicArgList = this.DynamicArgList;
                    StatUniversityRegistrationRateStatistics.ProcessSummary();
                    break;
                case "STAT_SUSPEND_STUDENT_STATISTICS":
                    FrmStatSuspendStudentStatistics StatSuspendStudentStatistics = new FrmStatSuspendStudentStatistics();
                    StatSuspendStudentStatistics.strYear = cmbYear.Text.ToString();
                    StatSuspendStudentStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatSuspendStudentStatistics.DynamicArgList = this.DynamicArgList;
                    StatSuspendStudentStatistics.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS":
                    FrmStatUniversitySuspendStudentStatistics StatUniversitySuspendStudentStatistics = new FrmStatUniversitySuspendStudentStatistics();
                    StatUniversitySuspendStudentStatistics.strYear = cmbYear.Text.ToString();
                    StatUniversitySuspendStudentStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversitySuspendStudentStatistics.DynamicArgList = this.DynamicArgList;
                    StatUniversitySuspendStudentStatistics.ProcessSummary();
                    break;
                case "STAT_DROP_OUT_STUDENT_STATISTICS":
                    FrmStatDropOutStudentStatistics StatDropOutStudentStatistics = new FrmStatDropOutStudentStatistics();
                    StatDropOutStudentStatistics.strYear = cmbYear.Text.ToString();
                    StatDropOutStudentStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatDropOutStudentStatistics.DynamicArgList = this.DynamicArgList;
                    StatDropOutStudentStatistics.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS":
                    FrmStatUniversityDropOutStudentStatistics StatUniversityDropOutStudentStatistics = new FrmStatUniversityDropOutStudentStatistics();
                    StatUniversityDropOutStudentStatistics.strYear = cmbYear.Text.ToString();
                    StatUniversityDropOutStudentStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityDropOutStudentStatistics.DynamicArgList = this.DynamicArgList;
                    StatUniversityDropOutStudentStatistics.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_TEACHER_STATISTICS":
                    FrmStatUniversityTeacherStatistics StatUniversityTeacherStatistics = new FrmStatUniversityTeacherStatistics();
                    StatUniversityTeacherStatistics.strYear = cmbYear.Text.ToString();
                    StatUniversityTeacherStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityTeacherStatistics.DynamicArgList = this.DynamicArgList;
                    StatUniversityTeacherStatistics.ProcessSummary();
                    break;

                case "STAT_TEACHER_STATISTICS":
                    FrmStatTeacherStatistics StatTeacherStatistics = new FrmStatTeacherStatistics();
                    StatTeacherStatistics.strYear = cmbYear.Text.ToString();
                    StatTeacherStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatTeacherStatistics.DynamicArgList = this.DynamicArgList;
                    StatTeacherStatistics.ProcessSummary();
                    break;
                case "STAT_FOREIGN_TEACHER_STATISTICS":
                    FrmStatForeignTeacherStatistics StatForeignTeacherStatistics = new FrmStatForeignTeacherStatistics();
                    StatForeignTeacherStatistics.strYear = cmbYear.Text.ToString();
                    StatForeignTeacherStatistics.strSemester = cmbSemester.SelectedValue.ToString();
                    StatForeignTeacherStatistics.DynamicArgList = this.DynamicArgList;
                    StatForeignTeacherStatistics.ProcessSummary();
                    break;
                case "STAT_REGULAR_TEACHER_GROWTH_RATE":
                    FrmStatRegularTeacherGrowthRate RegularTeacherGrowthRate = new FrmStatRegularTeacherGrowthRate();
                    RegularTeacherGrowthRate.strYear = cmbYear.Text.ToString();
                    RegularTeacherGrowthRate.strSemester = cmbSemester.SelectedValue.ToString();
                    RegularTeacherGrowthRate.DynamicArgList = this.DynamicArgList;
                    RegularTeacherGrowthRate.ProcessSummary();
                    break;
                case "STAT_ACCOMMODATION_STATUS":
                    FrmStatAccommodationStatus SataAccommodationStatus = new FrmStatAccommodationStatus();
                    SataAccommodationStatus.strYear = cmbYear.Text.ToString();
                    SataAccommodationStatus.strSemester = cmbSemester.SelectedValue.ToString();
                    SataAccommodationStatus.DynamicArgList = this.DynamicArgList;
                    SataAccommodationStatus.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_LIBEARY":
                    FrmStatUniversityLibeary StatUniversityLibeary = new FrmStatUniversityLibeary();
                    StatUniversityLibeary.strYear = cmbYear.Text.ToString();
                    StatUniversityLibeary.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityLibeary.DynamicArgList = this.DynamicArgList;
                    StatUniversityLibeary.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_LIBEARY_AVG_FEE":
                    FrmStatUniversityLibearyAvgFee StatUniversityLibearyAvgFee = new FrmStatUniversityLibearyAvgFee();
                    StatUniversityLibearyAvgFee.strYear = cmbYear.Text.ToString();
                    StatUniversityLibearyAvgFee.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityLibearyAvgFee.DynamicArgList = this.DynamicArgList;
                    StatUniversityLibearyAvgFee.ProcessSummary();
                    break;
                case "STAT_UNIVERSITY_AREA_OF_LAND":
                    FrmStatUniversityAreaOfLand StatUniversityAreaOfLand = new FrmStatUniversityAreaOfLand();
                    StatUniversityAreaOfLand.strYear = cmbYear.Text.ToString();
                    StatUniversityAreaOfLand.strSemester = cmbSemester.SelectedValue.ToString();
                    StatUniversityAreaOfLand.DynamicArgList = this.DynamicArgList;
                    StatUniversityAreaOfLand.ProcessSummary();
                    break;
                case "ACCOUNTING_CASH_FLOWS_STATEMENT":
                    FrmAccountingCashFlowsStatement AccountingCashFlowsStatement = new FrmAccountingCashFlowsStatement();
                    AccountingCashFlowsStatement.strYear = cmbYear.Text.ToString();
                    AccountingCashFlowsStatement.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingCashFlowsStatement.DynamicArgList = this.DynamicArgList;
                    AccountingCashFlowsStatement.ProcessSummary();
                    break;
                case "ACCOUNTING_TUITIONS_FEES_INCOME":
                    FrmAccountingTuitionsFeesIncome AccountingTuitionsFeesIncome = new FrmAccountingTuitionsFeesIncome();
                    AccountingTuitionsFeesIncome.strYear = cmbYear.Text.ToString();
                    AccountingTuitionsFeesIncome.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingTuitionsFeesIncome.DynamicArgList = this.DynamicArgList;
                    AccountingTuitionsFeesIncome.ProcessSummary();
                    break;
                case "ACCOUNTING_BALANCE_SHEET":
                    FrmAccountingBalanceSheet AccountingBalanceSheet = new FrmAccountingBalanceSheet();
                    AccountingBalanceSheet.strYear = cmbYear.Text.ToString();
                    AccountingBalanceSheet.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingBalanceSheet.DynamicArgList = this.DynamicArgList;
                    AccountingBalanceSheet.ProcessSummary();
                    break;
                case "ACCOUNTING_PRIVATE_ALL_INCOMES":
                    FrmAccountingPrivateAllIncomes AccountingPrivateAllIncomes = new FrmAccountingPrivateAllIncomes();
                    AccountingPrivateAllIncomes.strYear = cmbYear.Text.ToString();
                    AccountingPrivateAllIncomes.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingPrivateAllIncomes.DynamicArgList = this.DynamicArgList;
                    AccountingPrivateAllIncomes.ProcessSummary();
                    break;
                case "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE":
                    FrmAccountingPrivateCurrentExpenditure PrivateCurrentExpenditure = new FrmAccountingPrivateCurrentExpenditure();
                    PrivateCurrentExpenditure.strYear = cmbYear.Text.ToString();
                    PrivateCurrentExpenditure.strSemester = cmbSemester.SelectedValue.ToString();
                    PrivateCurrentExpenditure.DynamicArgList = this.DynamicArgList;
                    PrivateCurrentExpenditure.ProcessSummary();
                    break;
                case "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE":
                    FrmAccountingPrivateCapitalExpenditure AccountingPrivateCapitalExpenditure = new FrmAccountingPrivateCapitalExpenditure();
                    AccountingPrivateCapitalExpenditure.strYear = cmbYear.Text.ToString();
                    AccountingPrivateCapitalExpenditure.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingPrivateCapitalExpenditure.DynamicArgList = this.DynamicArgList;
                    AccountingPrivateCapitalExpenditure.ProcessSummary();
                    break;
                case "ACCOUNTING_WEB_ADDRESS":
                    FrmAccountingWebAddress AccountingWebAddress = new FrmAccountingWebAddress();
                    AccountingWebAddress.strYear = cmbYear.Text.ToString();
                    AccountingWebAddress.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingWebAddress.DynamicArgList = this.DynamicArgList;
                    AccountingWebAddress.ProcessSummary();
                    break;
                case "ACCOUNTING_RELATED_RATIO":
                    FrmAccountingRelatedRatio AccountingRelatedRatio = new FrmAccountingRelatedRatio();
                    AccountingRelatedRatio.strYear = cmbYear.Text.ToString();
                    AccountingRelatedRatio.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingRelatedRatio.DynamicArgList = this.DynamicArgList;
                    AccountingRelatedRatio.ProcessSummary();
                    break;
                case "ACCOUNTING_FINANCIAL_SITUATION":
                    FrmAccountingFinancialSituation AccountingFinancialSituation = new FrmAccountingFinancialSituation();
                    AccountingFinancialSituation.strYear = cmbYear.Text.ToString();
                    AccountingFinancialSituation.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingFinancialSituation.DynamicArgList = this.DynamicArgList;
                    AccountingFinancialSituation.ProcessSummary();
                    break;
                case "ACCOUNTING_FINANCIAL_RATIO":
                    FrmAccountingFinancialRatio AccountingFinancialRatio = new FrmAccountingFinancialRatio();
                    AccountingFinancialRatio.strYear = cmbYear.Text.ToString();
                    AccountingFinancialRatio.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingFinancialRatio.DynamicArgList = this.DynamicArgList;
                    AccountingFinancialRatio.ProcessSummary();
                    break;
                case "ACCOUNTING_BALANCE_OF_PAYMENTS":
                    FrmAccountingBalanceOfPayments AccountingBalanceOfPayments = new FrmAccountingBalanceOfPayments();
                    AccountingBalanceOfPayments.strYear = cmbYear.Text.ToString();
                    AccountingBalanceOfPayments.strSemester = cmbSemester.SelectedValue.ToString();
                    AccountingBalanceOfPayments.DynamicArgList = this.DynamicArgList;
                    AccountingBalanceOfPayments.ProcessSummary();
                    break;
                case "HRSSV7":
                    FrmRptForeignStudentStatView S7SumView = new FrmRptForeignStudentStatView();
                    S7SumView.strYear = cmbYear.Text.ToString();
                    S7SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S7SumView.DynamicArgList = this.DynamicArgList;
                    S7SumView.ProcessSummary();
                    break;

                case "HRSSV8":
                    FrmRptS8SumView S8SumView = new FrmRptS8SumView();
                    S8SumView.strYear = cmbYear.Text.ToString();
                    S8SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S8SumView.DynamicArgList = this.DynamicArgList;
                    S8SumView.ProcessSummary();
                    break;

                case "HRSSV9":
                    FrmRptS9SumView S9SumView = new FrmRptS9SumView();
                    S9SumView.strYear = cmbYear.Text.ToString();
                    S9SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S9SumView.DynamicArgList = this.DynamicArgList;
                    S9SumView.ProcessSummary();
                    break;

                case "HRSSV10":
                    FrmRptS10SumView S10SumView = new FrmRptS10SumView();
                    S10SumView.strYear = cmbYear.Text.ToString();
                    S10SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S10SumView.DynamicArgList = this.DynamicArgList;
                    S10SumView.ProcessSummary();
                    break;

                case "HRSSV11":
                    FrmRptS11SumView S11SumView = new FrmRptS11SumView();
                    S11SumView.strYear = cmbYear.Text.ToString();
                    S11SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S11SumView.DynamicArgList = this.DynamicArgList;
                    S11SumView.ProcessSummary();
                    break;
                case "StatISCED_F":
                    FrmStatISCED_FService StatISCED_F = new FrmStatISCED_FService();
                    StatISCED_F.strYear = cmbYear.Text.ToString();
                    StatISCED_F.strSemester = cmbSemester.SelectedValue.ToString();
                    StatISCED_F.DynamicArgList = this.DynamicArgList;
                    StatISCED_F.ProcessSummary();
                    break;
                case "STAT_ISCED_MTL":
                    FrmStatISCED_F_DetialService STAT_ISCED_MTL = new FrmStatISCED_F_DetialService();
                    STAT_ISCED_MTL.strYear = cmbYear.Text.ToString();
                    STAT_ISCED_MTL.strSemester = cmbSemester.SelectedValue.ToString();
                    STAT_ISCED_MTL.DynamicArgList = this.DynamicArgList;
                    STAT_ISCED_MTL.ProcessSummary();
                    break;

                case "HRSSV12":
                    FrmRptS12SumView S12SumView = new FrmRptS12SumView();
                    S12SumView.strYear = cmbYear.Text.ToString();
                    S12SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S12SumView.DynamicArgList = this.DynamicArgList;
                    S12SumView.ProcessSummary();
                    break;

                case "HRSSV13":
                    FrmRptS13SumView S13SumView = new FrmRptS13SumView();
                    S13SumView.strYear = cmbYear.Text.ToString();
                    S13SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S13SumView.DynamicArgList = this.DynamicArgList;
                    S13SumView.ProcessSummary();
                    break;

                case "HRSSV14":
                    FrmRptS14SumView S14SumView = new FrmRptS14SumView();
                    S14SumView.strYear = cmbYear.Text.ToString();
                    S14SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S14SumView.DynamicArgList = this.DynamicArgList;
                    S14SumView.ProcessSummary();
                    break;

                case "HRSSV15":
                    FrmRptS15SumView S15SumView = new FrmRptS15SumView();
                    S15SumView.strYear = cmbYear.Text.ToString();
                    S15SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S15SumView.DynamicArgList = this.DynamicArgList;
                    S15SumView.ProcessSummary();
                    break;

                case "HRSSV16":
                    FrmRptS16SumView S16SumView = new FrmRptS16SumView();
                    S16SumView.strYear = cmbYear.Text.ToString();
                    S16SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S16SumView.DynamicArgList = this.DynamicArgList;
                    S16SumView.ProcessSummary();
                    break;

                case "HRSSV17":
                    FrmRptS17SumView S17SumView = new FrmRptS17SumView();
                    S17SumView.strYear = cmbYear.Text.ToString();
                    S17SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S17SumView.DynamicArgList = this.DynamicArgList;
                    S17SumView.ProcessSummary();
                    break;

                case "HRSSV18":
                    FrmRptS18SumView S18SumView = new FrmRptS18SumView();
                    S18SumView.strYear = cmbYear.Text.ToString();
                    S18SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S18SumView.DynamicArgList = this.DynamicArgList;
                    S18SumView.ProcessSummary();
                    break;

                case "HRSSV19":
                    FrmRptS19SumView S19SumView = new FrmRptS19SumView();
                    S19SumView.strYear = cmbYear.Text.ToString();
                    S19SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S19SumView.DynamicArgList = this.DynamicArgList;
                    S19SumView.ProcessSummary();
                    break;

                case "HRSSV20":
                    FrmRptS20SumView S20SumView = new FrmRptS20SumView();
                    S20SumView.strYear = cmbYear.Text.ToString();
                    S20SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S20SumView.DynamicArgList = this.DynamicArgList;
                    S20SumView.ProcessSummary();
                    break;

                case "HRSSV21":
                    FrmRptS21SumView S21SumView = new FrmRptS21SumView();
                    S21SumView.strYear = cmbYear.Text.ToString();
                    S21SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S21SumView.DynamicArgList = this.DynamicArgList;
                    S21SumView.ProcessSummary();
                    break;

                case "HRSSV22":
                    FrmRptS22SumView S22SumView = new FrmRptS22SumView();
                    S22SumView.strYear = cmbYear.Text.ToString();
                    S22SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    S22SumView.DynamicArgList = this.DynamicArgList;
                    S22SumView.ProcessSummary();
                    break;

                case "HRTSV1":
                    FrmRptT1SumView T1SumView = new FrmRptT1SumView();
                    T1SumView.strYear = cmbYear.Text.ToString();
                    T1SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    T1SumView.DynamicArgList = this.DynamicArgList;
                    T1SumView.ProcessSummary();
                    break;

                case "HRTSV2":
                    FrmT2_SUM_VIEW T2SumView = new FrmT2_SUM_VIEW();
                    T2SumView.strYear = cmbYear.Text.ToString();
                    T2SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    T2SumView.DynamicArgList = this.DynamicArgList;
                    T2SumView.ProcessSummary();
                    break;
                case "HRUDS":
                    FrmRptUniversityDepartmentStat HRUDS = new FrmRptUniversityDepartmentStat();
                    HRUDS.strYear = cmbYear.Text.ToString();
                    HRUDS.strSemester = cmbSemester.SelectedValue.ToString();
                    HRUDS.DynamicArgList = this.DynamicArgList;
                    HRUDS.ProcessSummary();
                    break;

                case "HRTSV3":
                    FrmRptT3SumView T3SumView = new FrmRptT3SumView();
                    T3SumView.strYear = cmbYear.Text.ToString();
                    T3SumView.strSemester = cmbSemester.SelectedValue.ToString();
                    T3SumView.DynamicArgList = this.DynamicArgList;
                    T3SumView.ProcessSummary();
                    break;

                case "HRTWSSV1":
                    FrmRptT1WorkStstusSumView T1WorkStatusSumView = new FrmRptT1WorkStstusSumView();
                    T1WorkStatusSumView.strYear = cmbYear.Text.ToString();
                    T1WorkStatusSumView.strSemester = cmbSemester.SelectedValue.ToString();
                    T1WorkStatusSumView.DynamicArgList = this.DynamicArgList;
                    T1WorkStatusSumView.ProcessSummary();
                    break;

                case "HRTTHSV1":
                    FrmT1TeachHourSumView T1TeachHourSumView = new FrmT1TeachHourSumView();
                    T1TeachHourSumView.strYear = cmbYear.Text.ToString();
                    T1TeachHourSumView.strSemester = cmbSemester.SelectedValue.ToString();
                    T1TeachHourSumView.DynamicArgList = this.DynamicArgList;
                    T1TeachHourSumView.ProcessSummary();
                    break;

                case "HRTSSV1":
                    FrmRptSecondmentSumView SecondmentSumView = new FrmRptSecondmentSumView();
                    SecondmentSumView.strYear = cmbYear.Text.ToString();
                    SecondmentSumView.strSemester = cmbSemester.SelectedValue.ToString();
                    SecondmentSumView.DynamicArgList = this.DynamicArgList;
                    SecondmentSumView.ProcessSummary();
                    break;

                case "HRTAV":
                    FrmRptTeacherAgeSumView TeacherAge = new FrmRptTeacherAgeSumView();
                    TeacherAge.strYear = cmbYear.Text.ToString();
                    TeacherAge.strSemester = cmbSemester.SelectedValue.ToString();
                    TeacherAge.DynamicArgList = this.DynamicArgList;
                    TeacherAge.ProcessSummary();
                    break;

                case "HRTTV":
                    FrmRptTeacherTypeSumView TeacherType = new FrmRptTeacherTypeSumView();
                    TeacherType.strYear = cmbYear.Text.ToString();
                    TeacherType.strSemester = cmbSemester.SelectedValue.ToString();
                    TeacherType.DynamicArgList = this.DynamicArgList;
                    TeacherType.ProcessSummary();
                    break;

                case "HRS1":
                    FrmRptStudent1 Student1 = new FrmRptStudent1();
                    Student1.strYear = cmbYear.Text.ToString();
                    Student1.strSemester = cmbSemester.SelectedValue.ToString();
                    Student1.DynamicArgList = this.DynamicArgList;
                    Student1.ProcessSummary();
                    break;

                case "HRS2":
                    FrmRptStudent2 Student2 = new FrmRptStudent2();
                    Student2.strYear = cmbYear.Text.ToString();
                    Student2.strSemester = cmbSemester.SelectedValue.ToString();
                    Student2.DynamicArgList = this.DynamicArgList;
                    Student2.ProcessSummary();
                    break;

                case "HRS3":
                    FrmRptStudent3 Student3 = new FrmRptStudent3();
                    Student3.strYear = cmbYear.Text.ToString();
                    Student3.strSemester = cmbSemester.SelectedValue.ToString();
                    Student3.DynamicArgList = this.DynamicArgList;
                    Student3.ProcessSummary();
                    break;

                case "HRS4":
                    FrmRptStudent4 Student4 = new FrmRptStudent4();
                    Student4.strYear = cmbYear.Text.ToString();
                    Student4.strSemester = cmbSemester.SelectedValue.ToString();
                    Student4.DynamicArgList = this.DynamicArgList;
                    Student4.ProcessSummary();
                    break;

                case "HRS5":
                    FrmRptStudent5 Student5 = new FrmRptStudent5();
                    Student5.strYear = cmbYear.Text.ToString();
                    Student5.strSemester = cmbSemester.SelectedValue.ToString();
                    Student5.DynamicArgList = this.DynamicArgList;
                    Student5.ProcessSummary();
                    break;

                case "HRS6-1":
                    FrmRptStudent6 Student6 = new FrmRptStudent6();
                    Student6.strYear = cmbYear.Text.ToString();
                    Student6.strSemester = cmbSemester.SelectedValue.ToString();
                    Student6.DynamicArgList = this.DynamicArgList;
                    Student6.ProcessSummary();
                    break;

                case "HRS7":
                    FrmRptStudent7 Student7 = new FrmRptStudent7();
                    Student7.strYear = cmbYear.Text.ToString();
                    Student7.strSemester = cmbSemester.SelectedValue.ToString();
                    Student7.DynamicArgList = this.DynamicArgList;
                    Student7.ProcessSummary();
                    break;

                case "HRS8":
                    FrmRptStudent8 Student8 = new FrmRptStudent8();
                    Student8.strYear = cmbYear.Text.ToString();
                    Student8.strSemester = cmbSemester.SelectedValue.ToString();
                    Student8.DynamicArgList = this.DynamicArgList;
                    Student8.ProcessSummary();
                    break;

                case "HRS8D":
                    FrmRptStudent8Det Student8Det = new FrmRptStudent8Det();
                    Student8Det.strYear = cmbYear.Text.ToString();
                    Student8Det.strSemester = cmbSemester.SelectedValue.ToString();
                    Student8Det.DynamicArgList = this.DynamicArgList;
                    Student8Det.ProcessSummary();
                    break;

                case "HRS9":
                    FrmRptStudent9 Student9 = new FrmRptStudent9();
                    Student9.strYear = cmbYear.Text.ToString();
                    Student9.strSemester = cmbSemester.SelectedValue.ToString();
                    Student9.DynamicArgList = this.DynamicArgList;
                    Student9.ProcessSummary();
                    break;

                case "HRS10":
                    FrmRptStudent10 Student10 = new FrmRptStudent10();
                    Student10.strYear = cmbYear.Text.ToString();
                    Student10.strSemester = cmbSemester.SelectedValue.ToString();
                    Student10.DynamicArgList = this.DynamicArgList;
                    Student10.ProcessSummary();
                    break;

                case "HRS11":
                    FrmRptStudent11 Student11 = new FrmRptStudent11();
                    Student11.strYear = cmbYear.Text.ToString();
                    Student11.strSemester = cmbSemester.SelectedValue.ToString();
                    Student11.DynamicArgList = this.DynamicArgList;
                    Student11.ProcessSummary();
                    break;

                case "HRS12":
                    FrmRptStudent12 Student12 = new FrmRptStudent12();
                    Student12.strYear = cmbYear.Text.ToString();
                    Student12.strSemester = cmbSemester.SelectedValue.ToString();
                    Student12.DynamicArgList = this.DynamicArgList;
                    Student12.ProcessSummary();
                    break;

                case "HRS13-1":
                    FrmRptStudent13 Student13 = new FrmRptStudent13();
                    Student13.strYear = cmbYear.Text.ToString();
                    Student13.strSemester = cmbSemester.SelectedValue.ToString();
                    Student13.DynamicArgList = this.DynamicArgList;
                    Student13.ProcessSummary();
                    break;

                case "HRS14":
                    FrmRptStudetnt14 Student14 = new FrmRptStudetnt14();
                    Student14.strYear = cmbYear.Text.ToString();
                    Student14.strSemester = cmbSemester.SelectedValue.ToString();
                    Student14.DynamicArgList = this.DynamicArgList;
                    Student14.ProcessSummary();
                    break;

                case "HRS14_1":
                    FrmRptStudent14_1 Student14_1 = new FrmRptStudent14_1();
                    Student14_1.strYear = cmbYear.Text.ToString();
                    Student14_1.strSemester = cmbSemester.SelectedValue.ToString();
                    Student14_1.DynamicArgList = this.DynamicArgList;
                    Student14_1.ProcessSummary();
                    break;

                case "HRS14_2":
                    FrmRptStudent14_2 Student14_2 = new FrmRptStudent14_2();
                    Student14_2.strYear = cmbYear.Text.ToString();
                    Student14_2.strSemester = cmbSemester.SelectedValue.ToString();
                    Student14_2.DynamicArgList = this.DynamicArgList;
                    Student14_2.ProcessSummary();
                    break;

                case "HRS14_3":
                    FrmRptStudent14_3 Student14_3 = new FrmRptStudent14_3();
                    Student14_3.strYear = cmbYear.Text.ToString();
                    Student14_3.strSemester = cmbSemester.SelectedValue.ToString();
                    Student14_3.DynamicArgList = this.DynamicArgList;
                    Student14_3.ProcessSummary();
                    break;

                case "HRS15":
                    FrmRptStudent15 Student15 = new FrmRptStudent15();
                    Student15.strYear = cmbYear.Text.ToString();
                    Student15.strSemester = cmbSemester.SelectedValue.ToString();
                    Student15.DynamicArgList = this.DynamicArgList;
                    Student15.ProcessSummary();
                    break;

                case "HRS16":
                    FrmRptStudent16 Student16 = new FrmRptStudent16();
                    Student16.strYear = cmbYear.Text.ToString();
                    Student16.strSemester = cmbSemester.SelectedValue.ToString();
                    Student16.DynamicArgList = this.DynamicArgList;
                    Student16.ProcessSummary();
                    break;

                case "HRS18":
                    FrmRptStudent18 Student18 = new FrmRptStudent18();
                    Student18.strYear = cmbYear.Text.ToString();
                    Student18.strSemester = cmbSemester.SelectedValue.ToString();
                    Student18.DynamicArgList = this.DynamicArgList;
                    Student18.ProcessSummary();
                    break;

                case "HRS19":
                    FrmRptStudent19 Student19 = new FrmRptStudent19();
                    Student19.strYear = cmbYear.Text.ToString();
                    Student19.strSemester = cmbSemester.SelectedValue.ToString();
                    Student19.DynamicArgList = this.DynamicArgList;
                    Student19.ProcessSummary();
                    break;

                case "HRS20":
                    FrmRptStudent20 Student20 = new FrmRptStudent20();
                    Student20.strYear = cmbYear.Text.ToString();
                    Student20.strSemester = cmbSemester.SelectedValue.ToString();
                    Student20.DynamicArgList = this.DynamicArgList;
                    Student20.ProcessSummary();
                    break;

                case "HRS21":
                    FrmRptStudent21 Student21 = new FrmRptStudent21();
                    Student21.strYear = cmbYear.Text.ToString();
                    Student21.strSemester = cmbSemester.SelectedValue.ToString();
                    Student21.DynamicArgList = this.DynamicArgList;
                    Student21.ProcessSummary();
                    break;

                case "HRS21D":
                    FrmRptStudent21Det Student21D = new FrmRptStudent21Det();
                    Student21D.strYear = cmbYear.Text.ToString();
                    Student21D.strSemester = cmbSemester.SelectedValue.ToString();
                    Student21D.DynamicArgList = this.DynamicArgList;
                    Student21D.ProcessSummary();
                    break;
                case "HRSISI":
                    FrmRptStudentIdentityStatImport HRSISI = new FrmRptStudentIdentityStatImport();
                    HRSISI.strYear = cmbYear.Text.ToString();
                    HRSISI.strSemester = cmbSemester.SelectedValue.ToString();
                    HRSISI.DynamicArgList = this.DynamicArgList;
                    HRSISI.ProcessSummary();
                    break;
                case "HRS_SRFG":
                    FrmRequirementForGraduations HRS_SRFG = new FrmRequirementForGraduations();
                    HRS_SRFG.strYear = cmbYear.Text.ToString();
                    HRS_SRFG.strSemester = cmbSemester.SelectedValue.ToString();
                    HRS_SRFG.DynamicArgList = this.DynamicArgList;
                    HRS_SRFG.ProcessSummary();
                    break;
                case "HRS_SDRFG":
                    FrmDepartmentRequirementForGraduations HRS_SDRFG = new FrmDepartmentRequirementForGraduations();
                    HRS_SDRFG.strYear = cmbYear.Text.ToString();
                    HRS_SDRFG.strSemester = cmbSemester.SelectedValue.ToString();
                    HRS_SDRFG.DynamicArgList = this.DynamicArgList;
                    HRS_SDRFG.ProcessSummary();
                    break;
                case "HRS_SSP":
                    FrmStudentParticipateResult HRS_SSP = new FrmStudentParticipateResult();
                    HRS_SSP.strYear = cmbYear.Text.ToString();
                    HRS_SSP.strSemester = cmbSemester.SelectedValue.ToString();
                    HRS_SSP.DynamicArgList = this.DynamicArgList;
                    HRS_SSP.ProcessSummary();
                    break;
                case "HRSC1":
                    FrmRptSchool1 School1 = new FrmRptSchool1();
                    School1.strYear = cmbYear.Text.ToString();
                    School1.strSemester = cmbSemester.SelectedValue.ToString();
                    School1.DynamicArgList = this.DynamicArgList;
                    School1.ProcessSummary();
                    break;

                case "HRSC8":
                    FrmRptSchool8 School8 = new FrmRptSchool8();
                    School8.strYear = cmbYear.Text.ToString();
                    School8.strSemester = cmbSemester.SelectedValue.ToString();
                    School8.DynamicArgList = this.DynamicArgList;
                    School8.ProcessSummary();
                    break;

                case "HRJ1":
                    FrmRptJob1 Job1 = new FrmRptJob1();
                    Job1.strYear = cmbYear.Text.ToString();
                    Job1.strSemester = cmbSemester.SelectedValue.ToString();
                    Job1.DynamicArgList = this.DynamicArgList;
                    Job1.ProcessSummary();
                    break;

                case "HRJ2":
                    FrmRptJob2 Job2 = new FrmRptJob2();
                    Job2.strYear = cmbYear.Text.ToString();
                    Job2.strSemester = cmbSemester.SelectedValue.ToString();
                    Job2.DynamicArgList = this.DynamicArgList;
                    Job2.ProcessSummary();
                    break;

                case "HRT1":
                    FrmRptTeacher1 tea1 = new FrmRptTeacher1();
                    tea1.strYear = cmbYear.Text.ToString();
                    tea1.strSemester = cmbSemester.SelectedValue.ToString();
                    tea1.DynamicArgList = this.DynamicArgList;
                    tea1.ProcessSummary();
                    break;

                case "HRT4":
                    FrmRptTeacher4 tea4 = new FrmRptTeacher4();
                    tea4.strYear = cmbYear.Text.ToString();
                    tea4.strSemester = cmbSemester.SelectedValue.ToString();
                    tea4.DynamicArgList = this.DynamicArgList;
                    tea4.ProcessSummary();
                    break;
                case "HREC":
                    FrmRptEmploymentCounselor EmploymentCounselor = new FrmRptEmploymentCounselor();
                    EmploymentCounselor.strYear = cmbYear.Text.ToString();
                    EmploymentCounselor.strSemester = cmbSemester.SelectedValue.ToString();
                    EmploymentCounselor.DynamicArgList = this.DynamicArgList;
                    EmploymentCounselor.ProcessSummary();
                    break;
                case "HRECT":
                    FrmRptJob4Transfer Job4Transfer = new FrmRptJob4Transfer();
                    Job4Transfer.strYear = cmbYear.Text.ToString();
                    Job4Transfer.strSemester = cmbSemester.SelectedValue.ToString();
                    Job4Transfer.DynamicArgList = this.DynamicArgList;
                    Job4Transfer.ProcessSummary();
                    break;
                case "SBR_COURSES_TAUGHT_IN_ENGLISH":
                    FrmCoursesTaughtInEnglish SBR_COURSES_TAUGHT_IN_ENGLISH = new FrmCoursesTaughtInEnglish();
                    SBR_COURSES_TAUGHT_IN_ENGLISH.strYear = cmbYear.Text.ToString();
                    SBR_COURSES_TAUGHT_IN_ENGLISH.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_COURSES_TAUGHT_IN_ENGLISH.DynamicArgList = this.DynamicArgList;
                    SBR_COURSES_TAUGHT_IN_ENGLISH.ProcessSummary();
                    break;
                case "SBR_ADJUNT_TEACHER_HIRING_STATISTICS":
                    FrmAdjuntTeacherHiringStatistics SBR_ADJUNT_TEACHER_HIRING_STATISTICS = new FrmAdjuntTeacherHiringStatistics();
                    SBR_ADJUNT_TEACHER_HIRING_STATISTICS.strYear = cmbYear.Text.ToString();
                    SBR_ADJUNT_TEACHER_HIRING_STATISTICS.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_ADJUNT_TEACHER_HIRING_STATISTICS.DynamicArgList = this.DynamicArgList;
                    SBR_ADJUNT_TEACHER_HIRING_STATISTICS.ProcessSummary();
                    break;
                case "SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER":
                    FrmReasonsToNotRehireAdjunctTeacher SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER = new FrmReasonsToNotRehireAdjunctTeacher();
                    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.strYear = cmbYear.Text.ToString();
                    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.DynamicArgList = this.DynamicArgList;
                    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.ProcessSummary();
                    break;
                case "HRR2":
                    FrmRptResearch2 Reseach2 = new FrmRptResearch2();
                    Reseach2.strYear = cmbYear.Text.ToString();
                    Reseach2.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach2.DynamicArgList = this.DynamicArgList;
                    Reseach2.ProcessSummary();
                    break;

                case "HRR3":
                    FrmRptResearch3 Reseach3 = new FrmRptResearch3();
                    Reseach3.strYear = cmbYear.Text.ToString();
                    Reseach3.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach3.DynamicArgList = this.DynamicArgList;
                    Reseach3.ProcessSummary();
                    break;

                case "HRR4":
                    FrmRptResearch4 Reseach4 = new FrmRptResearch4();
                    Reseach4.strYear = cmbYear.Text.ToString();
                    Reseach4.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach4.DynamicArgList = this.DynamicArgList;
                    Reseach4.ProcessSummary();
                    break;
                case "HRRTRS":
                    FrmRptTeacherResearchSponsor TeacherResearchSponsor = new FrmRptTeacherResearchSponsor();
                    TeacherResearchSponsor.strYear = cmbYear.Text.ToString();
                    TeacherResearchSponsor.strSemester = cmbSemester.SelectedValue.ToString();
                    TeacherResearchSponsor.DynamicArgList = this.DynamicArgList;
                    TeacherResearchSponsor.ProcessSummary();
                    break;
                case "HRR5":
                    FrmRptResearch5 Reseach5 = new FrmRptResearch5();
                    Reseach5.strYear = cmbYear.Text.ToString();
                    Reseach5.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach5.DynamicArgList = this.DynamicArgList;
                    Reseach5.ProcessSummary();
                    break;

                case "HRR6":
                    FrmRptResearch6 Reseach6 = new FrmRptResearch6();
                    Reseach6.strYear = cmbYear.Text.ToString();
                    Reseach6.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach6.DynamicArgList = this.DynamicArgList;
                    Reseach6.ProcessSummary();
                    break;

                case "HRR7":
                    FrmRptResearch7 Reseach7 = new FrmRptResearch7();
                    Reseach7.strYear = cmbYear.Text.ToString();
                    Reseach7.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach7.DynamicArgList = this.DynamicArgList;
                    Reseach7.ProcessSummary();
                    break;

                case "HRR8":
                    FrmRptResearch8 Reseach8 = new FrmRptResearch8();
                    Reseach8.strYear = cmbYear.Text.ToString();
                    Reseach8.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach8.DynamicArgList = this.DynamicArgList;
                    Reseach8.ProcessSummary();
                    break;

                case "HRR9":
                    FrmRptResearch9 Reseach9 = new FrmRptResearch9();
                    Reseach9.strYear = cmbYear.Text.ToString();
                    Reseach9.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach9.DynamicArgList = this.DynamicArgList;
                    Reseach9.ProcessSummary();
                    break;
                case "HRRA":
                    FrmRptResearchAuthorization ResearchImport = new FrmRptResearchAuthorization();
                    ResearchImport.strYear = cmbYear.Text.ToString();
                    ResearchImport.strSemester = cmbSemester.SelectedValue.ToString();
                    ResearchImport.DynamicArgList = this.DynamicArgList;
                    ResearchImport.ProcessSummary();
                    break;
                case "HRR10":
                    FrmRptResearch10 Reseach10 = new FrmRptResearch10();
                    Reseach10.strYear = cmbYear.Text.ToString();
                    Reseach10.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach10.DynamicArgList = this.DynamicArgList;
                    Reseach10.ProcessSummary();
                    break;

                case "HRR11":
                    FrmRptResearch11 Reseach11 = new FrmRptResearch11();
                    Reseach11.strYear = cmbYear.Text.ToString();
                    Reseach11.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach11.DynamicArgList = this.DynamicArgList;
                    Reseach11.ProcessSummary();
                    break;

                case "HRR12":
                    FrmRptResearch12 Reseach12 = new FrmRptResearch12();
                    Reseach12.strYear = cmbYear.Text.ToString();
                    Reseach12.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach12.DynamicArgList = this.DynamicArgList;
                    Reseach12.ProcessSummary();
                    break;

                case "HRR13":
                    FrmRptResearch13 Reseach13 = new FrmRptResearch13();
                    Reseach13.strYear = cmbYear.Text.ToString();
                    Reseach13.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach13.DynamicArgList = this.DynamicArgList;
                    Reseach13.ProcessSummary();
                    break;

                case "HRR14":
                    FrmRptResearch14 Reseach14 = new FrmRptResearch14();
                    Reseach14.strYear = cmbYear.Text.ToString();
                    Reseach14.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach14.DynamicArgList = this.DynamicArgList;
                    Reseach14.ProcessSummary();
                    break;

                case "HRR15":
                    FrmRptResearch15 Reseach15 = new FrmRptResearch15();
                    Reseach15.strYear = cmbYear.Text.ToString();
                    Reseach15.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach15.DynamicArgList = this.DynamicArgList;
                    Reseach15.ProcessSummary();
                    break;

                case "HRR16":
                    FrmRptResearch16 Reseach16 = new FrmRptResearch16();
                    Reseach16.strYear = cmbYear.Text.ToString();
                    Reseach16.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach16.DynamicArgList = this.DynamicArgList;
                    Reseach16.ProcessSummary();
                    break;

                case "HRR17":
                    FrmRptResearch17 Reseach17 = new FrmRptResearch17();
                    Reseach17.strYear = cmbYear.Text.ToString();
                    Reseach17.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach17.DynamicArgList = this.DynamicArgList;
                    Reseach17.ProcessSummary();
                    break;

                case "HRR18":
                    FrmRptResearch18 Reseach18 = new FrmRptResearch18();
                    Reseach18.strYear = cmbYear.Text.ToString();
                    Reseach18.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach18.DynamicArgList = this.DynamicArgList;
                    Reseach18.ProcessSummary();
                    break;

                case "HRR19":
                    FrmRptResearch19 Reseach19 = new FrmRptResearch19();
                    Reseach19.strYear = cmbYear.Text.ToString();
                    Reseach19.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach19.DynamicArgList = this.DynamicArgList;
                    Reseach19.ProcessSummary();
                    break;
                case "HRR19Det":
                    FrmRptResearch19Det Reseach19Det = new FrmRptResearch19Det();
                    Reseach19Det.strYear = cmbYear.Text.ToString();
                    Reseach19Det.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach19Det.DynamicArgList = this.DynamicArgList;
                    Reseach19Det.ProcessSummary();
                    break;
                case "HRR19T":
                    FrmRptResearch19Transfer Reseach19Transfer= new FrmRptResearch19Transfer();
                    Reseach19Transfer.strYear = cmbYear.Text.ToString();
                    Reseach19Transfer.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach19Transfer.DynamicArgList = this.DynamicArgList;
                    Reseach19Transfer.ProcessSummary();
                    break;

                case "HRR20":
                    FrmRptResearch20 Reseach20 = new FrmRptResearch20();
                    Reseach20.strYear = cmbYear.Text.ToString();
                    Reseach20.strSemester = cmbSemester.SelectedValue.ToString();
                    Reseach20.DynamicArgList = this.DynamicArgList;
                    Reseach20.ProcessSummary();
                    break;
                case "HRRSS":
                    FrmResearchSeminarStat HRRSS = new FrmResearchSeminarStat();
                    HRRSS.strYear = cmbYear.Text.ToString();
                    HRRSS.strSemester = cmbSemester.SelectedValue.ToString();
                    HRRSS.DynamicArgList = this.DynamicArgList;
                    HRRSS.ProcessSummary();
                    break;
                case "HRF1":
                    FrmRptFinancial1 Financial1 = new FrmRptFinancial1();
                    Financial1.strYear = cmbYear.Text.ToString();
                    Financial1.strSemester = cmbSemester.SelectedValue.ToString();
                    Financial1.DynamicArgList = this.DynamicArgList;
                    Financial1.ProcessSummary();
                    break;

                case "HRF8":
                    FrmRptFinancial8 Financial8 = new FrmRptFinancial8();
                    Financial8.strYear = cmbYear.Text.ToString();
                    Financial8.strSemester = cmbSemester.SelectedValue.ToString();
                    Financial8.DynamicArgList = this.DynamicArgList;
                    Financial8.ProcessSummary();
                    break;

                case "HCR6":
                    FrmChartResearch6 ChartResearch6 = new FrmChartResearch6();
                    ChartResearch6.strYear = cmbYear.Text.ToString();
                    ChartResearch6.strSemester = cmbSemester.SelectedValue.ToString();
                    ChartResearch6.DynamicArgList = this.DynamicArgList;
                    ChartResearch6.ProcessSummary();
                    break;

                case "HRSC2":
                    FrmRptSchool2 School2 = new FrmRptSchool2();
                    School2.strYear = cmbYear.Text.ToString();
                    School2.strSemester = cmbSemester.SelectedValue.ToString();
                    School2.DynamicArgList = this.DynamicArgList;
                    School2.ProcessSummary();
                    break;

                case "HRSC3":
                    FrmRptSchool3 School3 = new FrmRptSchool3();
                    School3.strYear = cmbYear.Text.ToString();
                    School3.strSemester = cmbSemester.SelectedValue.ToString();
                    School3.DynamicArgList = this.DynamicArgList;
                    School3.ProcessSummary();
                    break;

                case "HRSC4":
                    FrmRptSchool4 School4 = new FrmRptSchool4();
                    School4.strYear = cmbYear.Text.ToString();
                    School4.strSemester = cmbSemester.SelectedValue.ToString();
                    School4.DynamicArgList = this.DynamicArgList;
                    School4.ProcessSummary();
                    break;

                case "HRSC5":
                    FrmRptSchool5 School5 = new FrmRptSchool5();
                    School5.strYear = cmbYear.Text.ToString();
                    School5.strSemester = cmbSemester.SelectedValue.ToString();
                    School5.DynamicArgList = this.DynamicArgList;
                    School5.ProcessSummary();
                    break;

                case "HRSC6":
                    FrmRptSchool6 School6 = new FrmRptSchool6();
                    School6.strYear = cmbYear.Text.ToString();
                    School6.strSemester = cmbSemester.SelectedValue.ToString();
                    School6.DynamicArgList = this.DynamicArgList;
                    School6.ProcessSummary();
                    break;

                case "HRSC7":
                    FrmRptSchool7 School7 = new FrmRptSchool7();
                    School7.strYear = cmbYear.Text.ToString();
                    School7.strSemester = cmbSemester.SelectedValue.ToString();
                    School7.DynamicArgList = this.DynamicArgList;
                    School7.ProcessSummary();
                    break;

                case "HRSC9":
                    FrmRptSchool9 School9 = new FrmRptSchool9();
                    School9.strYear = cmbYear.Text.ToString();
                    School9.strSemester = cmbSemester.SelectedValue.ToString();
                    School9.DynamicArgList = this.DynamicArgList;
                    School9.ProcessSummary();
                    break;

                case "HRSC10":
                    FrmRptSchool10 School10 = new FrmRptSchool10();
                    School10.strYear = cmbYear.Text.ToString();
                    School10.strSemester = cmbSemester.SelectedValue.ToString();
                    School10.DynamicArgList = this.DynamicArgList;
                    School10.ProcessSummary();
                    break;
                case "SBR_FTS":
                    FrmForeignLanguageTeacherAndStudent SBR_FTS = new FrmForeignLanguageTeacherAndStudent();
                    SBR_FTS.strYear = cmbYear.Text.ToString();
                    SBR_FTS.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_FTS.DynamicArgList = this.DynamicArgList;
                    SBR_FTS.ProcessSummary();
                    break;
                case "SBR_CCCS":
                    FrmCompulsoryCourseCredits SBR_CCCS = new FrmCompulsoryCourseCredits();
                    SBR_CCCS.strYear = cmbYear.Text.ToString();
                    SBR_CCCS.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_CCCS.DynamicArgList = this.DynamicArgList;
                    SBR_CCCS.ProcessSummary();
                    break;
                case "SBR_GCS":
                    FrmGraduateCreditStructure SBR_GCS = new FrmGraduateCreditStructure();
                    SBR_GCS.strYear = cmbYear.Text.ToString();
                    SBR_GCS.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_GCS.DynamicArgList = this.DynamicArgList;
                    SBR_GCS.ProcessSummary();
                    break;
                case "SBR_GEEC":
                    FrmSirdGenderEquityEducationCommittee SBR_GEEC = new FrmSirdGenderEquityEducationCommittee();
                    SBR_GEEC.strYear = cmbYear.Text.ToString();
                    SBR_GEEC.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_GEEC.DynamicArgList = this.DynamicArgList;
                    SBR_GEEC.ProcessSummary();
                    break;
                case "SBR_UFMC":
                    FrmUniversityFundsManagmentCommittee SBR_UFMC = new FrmUniversityFundsManagmentCommittee();
                    SBR_UFMC.strYear = cmbYear.Text.ToString();
                    SBR_UFMC.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_UFMC.DynamicArgList = this.DynamicArgList;
                    SBR_UFMC.ProcessSummary();
                    break;
                case "SBR_PTAES":
                    FrmPartTimeAssistantExpenditureSourece SBR_PTAES = new FrmPartTimeAssistantExpenditureSourece();
                    SBR_PTAES.strYear = cmbYear.Text.ToString();
                    SBR_PTAES.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_PTAES.DynamicArgList = this.DynamicArgList;
                    SBR_PTAES.ProcessSummary();
                    break;
                case "SBR_SIE":
                    FrmStipendImpleMentationEffect SBR_SIE = new FrmStipendImpleMentationEffect();
                    SBR_SIE.strYear = cmbYear.Text.ToString();
                    SBR_SIE.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_SIE.DynamicArgList = this.DynamicArgList;
                    SBR_SIE.ProcessSummary();
                    break;
                case "SBR_AVMEOA":
                    FrmAvgMonthlyExpensesOfAssistant SBR_AVMEOA = new FrmAvgMonthlyExpensesOfAssistant();
                    SBR_AVMEOA.strYear = cmbYear.Text.ToString();
                    SBR_AVMEOA.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_AVMEOA.DynamicArgList = this.DynamicArgList;
                    SBR_AVMEOA.ProcessSummary();
                    break;
                case "SBR_MOQFSP":
                    FrmMonthlyOfQuotasForSpecialPersonnel SBR_MOQFSP = new FrmMonthlyOfQuotasForSpecialPersonnel();
                    SBR_MOQFSP.strYear = cmbYear.Text.ToString();
                    SBR_MOQFSP.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_MOQFSP.DynamicArgList = this.DynamicArgList;
                    SBR_MOQFSP.ProcessSummary();
                    break;
                case "SBR_PTAAE":
                    FrmPartTimeAssistantAndExpenditure SBR_PTAAE = new FrmPartTimeAssistantAndExpenditure();
                    SBR_PTAAE.strYear = cmbYear.Text.ToString();
                    SBR_PTAAE.strSemester = cmbSemester.SelectedValue.ToString();
                    SBR_PTAAE.DynamicArgList = this.DynamicArgList;
                    SBR_PTAAE.ProcessSummary();
                    break;
                case "QS1":
                    FrmQuery1 Query1 = new FrmQuery1();
                    Query1.strYear = cmbYear.Text.ToString();
                    Query1.strSemester = cmbSemester.SelectedValue.ToString();
                    Query1.DynamicArgList = this.DynamicArgList;
                    Query1.ProcessSummary();
                    break;

                case "QB":
                    FrmQueryBook QueryBook = new FrmQueryBook();
                    QueryBook.strYear = cmbYear.Text.ToString();
                    QueryBook.strSemester = cmbSemester.SelectedValue.ToString();
                    QueryBook.DynamicArgList = this.DynamicArgList;
                    QueryBook.ProcessSummary();
                    //QueryBook.CreateSampleDocument();
                    break;

                case "QI":
                    FrmRptQueryImport QueryImport = new FrmRptQueryImport();
                    QueryImport.strYear = cmbYear.Text.ToString();
                    QueryImport.strSemester = cmbSemester.SelectedValue.ToString();
                    QueryImport.DynamicArgList = this.DynamicArgList;
                    QueryImport.ProcessSummary();
                    break;

                case "QSC":
                    FrmStringLevenshteinDistance LevenshteinDistance = new FrmStringLevenshteinDistance();
                    LevenshteinDistance.strYear = cmbYear.Text.ToString();
                    LevenshteinDistance.strSemester = cmbSemester.SelectedValue.ToString();
                    LevenshteinDistance.DynamicArgList = this.DynamicArgList;
                    LevenshteinDistance.ProcessSummary();
                    break;

                case "QTI":
                    FrmTeacherQuery TeacherQuery = new FrmTeacherQuery();
                    TeacherQuery.strYear = cmbYear.Text.ToString();
                    TeacherQuery.strSemester = cmbSemester.SelectedValue.ToString();
                    TeacherQuery.DynamicArgList = this.DynamicArgList;
                    TeacherQuery.ProcessSummary();
                    break;
                case "QTIED":
                    FrmRptUlistTeacherExpertiseDifferent teacherExpertiseDifferent = new FrmRptUlistTeacherExpertiseDifferent();
                    teacherExpertiseDifferent.strYear = cmbYear.Text.ToString();
                    teacherExpertiseDifferent.strSemester = cmbSemester.SelectedValue.ToString();
                    teacherExpertiseDifferent.DynamicArgList = this.DynamicArgList;
                    teacherExpertiseDifferent.ProcessSummary();
                    break;
                case "SYS_B_POSTAL_CODE":
                    FrmPostalCode PostalCode = new FrmPostalCode();
                    PostalCode.strYear = cmbYear.Text.ToString();
                    PostalCode.strSemester = cmbSemester.SelectedValue.ToString();
                    PostalCode.DynamicArgList = this.DynamicArgList;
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