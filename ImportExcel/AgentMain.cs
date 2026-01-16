using ImportExcel.Interface;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.Registry;
using IP_Web.Service.System.Interface;
using System;
using System.Windows.Forms;
using Unity;

namespace ImportExcel
{
    public partial class AgentMain : Form
    {
        private IPeriodQueryService _periodQueryService;
        private IUniversityQueryService _universityQueryService;
        InputDataAction<STAT_STUDENT_STATISTICS> _frmStatStudentStatistics;
        private ISysSequenceService _sysSequence;
        private Func<IUnitOfWork> _unitOfWorkFactory;
        public AgentMain()
        {
            _periodQueryService= UnityConfig.Container.Resolve<IPeriodQueryService>();
            _universityQueryService = UnityConfig.Container.Resolve<IUniversityQueryService>();
            _sysSequence = UnityConfig.Container.Resolve<ISysSequenceService>();
            _frmStatStudentStatistics = UnityConfig.Container.Resolve<InputDataAction<STAT_STUDENT_STATISTICS>>();
            _unitOfWorkFactory = () => UnityConfig.Container.Resolve<IUnitOfWork>();
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ProcRptImportTime(string SumType)
        {
            RptImportTime fr = new RptImportTime(
                _periodQueryService,
                _universityQueryService,
                _frmStatStudentStatistics,
                _sysSequence,
                _unitOfWorkFactory)
            {
                strSumType = SumType
            };
            fr.strSumType = SumType;
            fr.ShowDialog();
        }

        private void btnstudent14_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student14Agent);
        }

        private void btnNative_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student2Agent);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student4Agent);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student14_1Agent);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student14_2Agent);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student14_3Agent);
        }

        private void btnResearch2_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research2Agent);
        }

        private void btnResearch3_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research3Agent);
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {
        }

        private void btnResearch4_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research4Agent);
        }

        private void btnResearch16_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research16Agent);
        }

        private void btnResearch15_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research15Agent);
        }

        private void btnResearch14_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research14Agent);
        }

        private void btnRptResearch13_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research13Agent);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research12Agent);
        }

        private void btnResearch11_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research11Agent);
        }

        private void btnRptResearch10_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research10Agent);
        }

        private void btnRptResearch9_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research9Agent);
        }

        private void btnRptResearch8_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research8Agent);
        }

        private void btnRptFinancial1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Financial1Agent);
        }

        private void btnRptSchool1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School1Agent);
        }

        private void btn_S1_SUM_VIEW_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S1_SUM_VIEW_Agent);
        }

        private void btnRptResearch7_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research7Agent);
        }

        private void btnRptStudent1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student1Agent);
        }

        private void btn_S2_Sum_View_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S2_SUM_VIEW_Agent);
        }

        private void btnRptStudent3_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student3Agent);
        }

        private void btnStudent3_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S3_SUM_VIEW_Agent);
        }

        private void btnRptStudent4_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S4_SUM_VIEW_Agent);
        }

        private void btnRptStudent7_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S7_SUM_VIEW_Agent);
        }

        private void btnStudent8_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S8_SUM_VIEW_Agent);
        }

        private void btnstudent9_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S9_SUM_VIEW_Agent);
        }

        private void btnStudent10_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S10_SUM_VIEW_Agent);
        }

        private void btnStudent11_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S11_SUM_VIEW_Agent);
        }

        private void btnStudent12_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S12_SUM_VIEW_Agent);
        }

        private void btnStudent13_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S13_SUM_VIEW_Agent);
        }

        private void btnStudent14Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S14_SUM_VIEW_Agent);
        }

        private void btnStudentSum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S15_SUM_VIEW_Agent);
        }

        private void btnStudent16_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S16_SUM_VIEW_Agent);
        }

        private void btnStudent17Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S17_SUM_VIEW_Agent);
        }

        private void btnStudent18Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S18_SUM_VIEW_Agent);
        }

        private void btnStudent19Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S19_SUM_VIEW_Agent);
        }

        private void btnStudent20Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S20_SUM_VIEW_Agent);
        }

        private void btnStudent21Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S21_SUM_VIEW_Agent);
        }

        private void btnStudent22Sum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_S22_SUM_VIEW_Agent);
        }

        private void btnTeacherSum_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T1_Sum_View_Agent);
        }

        private void btnJob2_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Job2_Agent);
        }

        private void btnStudent9_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student9Agent);
        }

        private void btnStudent10_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student10Agent);
        }

        private void btnRptFinancial8_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Financial8Agent);
        }

        private void btnStudent15_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student15Agent);
        }

        private void btnRptJob1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Job1_Agent);
        }

        private void btnStudent13_3_Click(object sender, EventArgs e)
        {
        }

        private void btnStudent8Det_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student8DetAgent);
        }

        private void btnRptSchool8_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School8Agent);
        }

        private void btnChartResearch6_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Chart_Research6Agent);
        }

        private void btnF24_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School2Agent);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student16Agent);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Teacher4_Agent);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research5Agent);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research6Agent);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School3Agent);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School4Agent);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School5Agent);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School6Agent);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School7Agent);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School9Agent);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_School10Agent);
        }

        private void btnStudent4_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student4Agent);
        }

        private void btnQuery1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_Stop);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_Book);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_Import);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student18Agent);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_stringCHeck);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student19Agent);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T1_Work_Status_Sum_View_Agent);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T1_Teach_Hour__Sum_View_Agent);
        }

        private void button24_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research17Agent);
        }

        private void button25_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research18Agent);
        }

        private void button26_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research19Agent);
        }

        private void button27_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research20Agent);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_TeacherImport);
        }

        private void button30_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student20Agent);
        }

        private void button31_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T2_Teach_Sum_View_Agent);
        }

        private void button32_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T3_Teach_Sum_View_Agent);
        }

        private void button33_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_T1_Secondment_Sum_View_Agent);
        }

        private void btnStudent5_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student5Agent);
        }

        private void btnStudent6_1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student6_1Agent);
        }

        private void btnStudent6_2_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student6_2Agent);
        }

        private void btnStudent7_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student7Agent);
        }

        private void btnStudent12_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student12Agent);
        }

        private void button34_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student21Agent);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student21DetAgent);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Teacher1_Agent);
        }

        private void button36_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Teach_Age_View_Agent);
        }

        private void button37_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Teach_TYPE_View_Agent);
        }

        private void btnStudent8_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student8Agent);
        }

        private void btnStudent11_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student11Agent);
        }

        private void btnStudent13_1_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Student13_1Agent);
        }

        private void button38_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_EMPLOYMENT_COUNSELOR);
        }

        private void button39_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_ResearchTeacherResearchSponsor);
        }

        private void button40_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_ResearchAuthorization);
        }

        private void button41_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_ResearchSeminarStat);
        }

        private void button42_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_University_Department_Stat_Agent);
        }

        private void button43_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_EMPLOYMENT_COUNSELOR_TRANSFER);
        }

        private void button44_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_StudentIdentityStatImport);
        }

        private void button45_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_StudentIdentityStatImport);
        }

        private void button46_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Query_TeacherImportExpertiseDifferent);
        }

        private void button47_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_REQUIREMENT_FOR_GRADUATION);
        }

        private void button48_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION);
        }

        private void button49_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC);
        }

        private void button50_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_COMPULSORY_COURSE_CREDITS);
        }

        private void button51_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_GRADUATE_CREDIT_STRUCTURE);
        }

        private void button52_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_GENDER_EQUITY_EDUCATION_COMMITTEE);
        }

        private void button53_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE);
        }

        private void button54_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE);
        }

        private void button55_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_STIPEND_IMPLEMENTATION_EFFECT);
        }

        private void button56_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT);
        }

        private void button57_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL);
        }

        private void button58_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_COURSES_TAUGHT_IN_ENGLISH);
        }

        private void button59_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER);
        }

        private void button60_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_STUDENT_PARTICIPATE);
        }

        private void button61_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE);
        }

        private void button62_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.StatISCED_F);
        }

        private void button63_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.STAT_ISCED_MTL);
        }

        private void button64_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS);
        }

        private void button65_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_STUDY_SITUATION_STATISTICS);
        }

        private void button66_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_ACCOMMODATION_STATUS);
        }

        private void button67_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_ASSISTANCES_FOR_STUDENT);
        }

        private void button68_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SIRD_EMPLOYMENT_COUNSELOR);
        }

        private void button69_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SIRD_TEACHER_STATISTICS);
        }

        private void button70_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS);
        }

        private void button71_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_STUDENT_STATISTICS);
        }

        private void button72_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_FOREIGN_STUDENT_STATISTICS);
        }

        private void button73_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS);
        }

        private void button74_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_SYSTEM_REGISTRATION_RATE_STATISTICS);
        }

        private void button75_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS);
        }

        private void button76_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_SUSPEND_STUDENT_STATISTICS);
        }

        private void button77_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_DROP_OUT_STUDENT_STATISTICS);
        }

        private void button78_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.STAT_TEACHER_STATISTICS);
        }

        private void button79_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Stat.STAT_ACCOMMODATION_STATUS);
        }

        private void button80_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_CASH_FLOWS_STATEMENT);
        }

        private void button81_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_TUITIONS_FEES_INCOME);
        }

        private void button82_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_BALANCE_SHEET);
        }

        private void button83_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT);
        }

        private void button84_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS);
        }

        private void button85_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS);
        }

        private void button86_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.STAT_UNIVERSITY_TEACHER_STATISTICS);
        }

        private void button87_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SYS_B_POSTAL_CODE);
        }

        private void button88_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.STAT_FOREIGN_TEACHER_STATISTICS);
        }

        private void button89_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.STAT_REGULAR_TEACHER_GROWTH_RATE);
        }

        private void button90_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Stat.STAT_UNIVERSITY_LIBEARY);
        }

        private void button91_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Stat.STAT_UNIVERSITY_LIBEARY_AVG_FEE);
        }

        private void button92_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Stat.STAT_UNIVERSITY_AREA_OF_LAND);
        }

        private void button93_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SIRD_RESEARCH_AUTHORIZATION_STATISTIC);
        }

        private void button94_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SIRD_INTELLECTUAL_PROPERTY_STATISTICS);
        }

        private void button95_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SIRD_TEACHER_RESEARCH_SPONSOR);
        }

        private void button96_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.SIRD_COMPULSORY_COURSE_CREDITS);
        }

        private void button97_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.SIRD_GRADUATE_CREDIT_STRUCTURE);
        }

        private void button98_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION);
        }

        private void button99_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SIRD_DELAY_GRADUATION_STATISTICS);
        }

        private void button100_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Stat.MOE_TUITION_FEE_STANDARD);
        }

        private void button101_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_PRIVATE_ALL_INCOMES);
        }

        private void button102_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE);
        }

        private void button103_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE);
        }

        private void button104_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_WEB_ADDRESS);
        }

        private void button105_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_RELATED_RATIO);
        }

        private void button106_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_FINANCIAL_SITUATION);
        }

        private void button107_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Moe.TuitionAndMiscellaneousFeesExemption);
        }

        private void button108_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.SBR_ADJUNT_TEACHER_HIRING_STATISTICS);
        }

        private void button109_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_FINANCIAL_RATIO);
        }

        private void button110_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Financial.Accounting.ACCOUNTING_BALANCE_OF_PAYMENTS);
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
        }

        private void button111_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research19AgentTransfer);
        }

        private void button112_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.Heip_Rpt_Research19AgentDet);
        }

        private void button113_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.QueryBookbyGemBox);
        }

        private void button124_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdFreshmanSourceStatistics);
        }

        private void button125_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdParticipationStatisticscs);
        }

        private void button114_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdUniversityOutsideTeachingStaffPayAndRate);
        }

        private void button115_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdUniversityOutsideTechnicianPayAndRate);
        }

        private void button116_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdUniversityOutsideTeacherAndRate);
        }

        private void button117_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.StatUniversityTeacherType);
        }

        private void button118_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.SirdUniversityUnqualifiedAcadDirector);
        }

        private void button119_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdUniversityRegularResearchers);
        }

        private void button120_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SirdFullTeacherAndForeignExpertAcadExchange);
        }

        private void button121_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SirdInternationalAndCorssStraitSeminar);
        }

        private void button122_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SirdRegularTeacherActivities);
        }

        private void button123_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdRegularTeacherPromotionStatistics);
        }

        private void button126_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.SirdDirectorAndSupervisorList);
        }

        private void button127_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.SirdOpenDataWebSiteList);
        }

        private void button128_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.SirdSchoolFeesChargesStandards);
        }

        private void button129_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.HedbAndTvedb.SirdInternationalUniversityCollaboration);
        }

        private void button130_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdStudentOutSideSchoolTraining);
        }

        private void button131_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Stat.StatStudentRetentionRateStatistics);
        }

        private void button114_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.MoeNonRegularTeacherAvgSalary);
        }

        private void button116_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.MoeNonRegularTeacherStatistics);
        }

        private void button131_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.StuDB.StatStudentRetentionRate);
        }

        private void button115_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.StatUniversityTeacherStudentRatio);
        }

        private void button132_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Moe.MOE_TUITION_REMISSION);
        }

        private void button133_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Moe.MoeLectureInfo);
        }

        private void button134_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdStudentCounselingAndGuidance);
        }

        private void button135_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdCollegeGrandPeopleStatisticsAndDegreeInfo);
        }

        private void button136_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.HedbAndTvedb.ForeignLanguageTeacherAndStudent);
        }

        private void button137_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.System.UniversityUserUpdate);
        }

        private void button138_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.StuDB.StudbFllowUpOfStudentStatus);
        }

        private void button139_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.StuDB.StudbFllowUpOfDropOutStudent);
        }

        private void button140_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.StuDB.StudbStudentStatistics);
        }

        private void button141_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdGraudatedMasterAndDoctorateThesis);
        }

        private void button142_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdPartTimeTeacherHourlyFare);
        }

        private void button143_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.HedbAndTvedb.SirdFullTimeTeacherArrears);
        }

        private void button144_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.HedbAndTvedb.SirdStudyProgramingSituation);
        }

        private void button145_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.UlistErrorExport);
        }

        private void button146_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.UlistWebAddressExport);
        }

        private void button148_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.StatTeacherIntegation);
        }

        private void button149_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.MoePartTimeTeacherEmploymentSituation);
        }

        private void button150_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Moe.MoePartTimeStudentAssistant);
        }

        private void button151_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Moe.MoePartTimeStudentAssistantImplementation);
        }

        private void button152_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Moe.MoePartTimeStudentAssistantAvgSalary);
        }

        private void button153_Click(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.System.UniversityContactNotification);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.School.Moe.MemberOfTheBoardRelativeByBlood);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Research.Moe.SirdSpinOutAndCooperative);
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.RegularTeacherReducingTeachingHours);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.RegularTeacherTeachingHoursGreaterThanRules);
        }

        private void button5_Click_2(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.RegularTeacherTeachingHours);
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.PaymentOfAcademic);
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.PartTimeTeacherNotRehireReason);
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.PartTimeTeacherRecruitment);
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.WorkingAfterRetirement);
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Moe.StudentInternshipInstitution);
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Student.Moe.StudentInternshipSituation);
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.PrivateUniversityBackPay);
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Stat.StatTeacherSerialNumber);
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Teacher.Moe.StatTeacherTeachingRatio);
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            ProcRptImportTime(Procedure.OpenData.Evaluation.InstituionalEvaluation);
        }
    }
}
