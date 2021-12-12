using IP_Web.DataAccess.IP;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using System.IO;
using GemBox.Spreadsheet;
//using Infrastructure.Service.Interface;
using System.Net;
using IP_Web.DataAccess.Heip;
using System.Web;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Security.Cryptography;
using IP_Web.Service.Report;
using Infrastructure.Helper.Log;
using System.Collections.ObjectModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Repository.Interface;
using ExportExcel.Report;
using System.Configuration;
using System.IO.Compression;
using System.Threading;
using ExportExcel.ExcelObject;
using ExportExcel.Stage;

namespace ExportExcel
{
    public class ExportReport
    {    
        private IPEntities IPContext = new IPEntities();
        private WriteLog writeLog = new WriteLog();
        private string folder;
        private string unit;
        private string unitKey;
        private string path { get; set; }
        private string outPath { get; set; }

        private bool isAll { get; set; }


        public ExportReport()
        {          
            new Initial().VirtualContext();
            var ConifgPath = ConfigurationSettings.AppSettings["ExportPath"];
            //path = $@"{ConifgPath}\全表冊匯出\2020";
            outPath = path + $@"\Zip\";
        }
               
        public void ExportAll()
        {
            isAll = true;
            AllReport(isAll);
            writeLog.Log("全部表冊匯出完成",path);
        }

        public async void ExportToUniversity()
        {
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();
            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;


                Task StudentReportTask = Task.Run(() => StudentReport(isAll));
                Task TeacherReportTask = Task.Run(() => TeacherReport(isAll));
                Task SchoolReportTask = Task.Run(() => SchoolReport(isAll));
                Task ResearchReportTask = Task.Run(() => Research(isAll));
                Task FinanceTask = Task.Run(() => Finance(isAll));

                var ReportBagTask = new List<Task>{ StudentReportTask, TeacherReportTask,SchoolReportTask,
                    ResearchReportTask,ResearchReportTask };

                await Task.WhenAll(ReportBagTask);

                //AllReport(false);

              
                //var zipPath = $@"{path}\{folder}";
                //writeLog.Log($"壓縮打包…{ university.UNIVERSITY_CHT_NAME}",path);
                //Config.CreateZipFile(zipPath,outPath, university.UNIVERSITY_CHT_NAME);               
            }
            //writeLog.Log($"壓縮完成",path);
        }
       
        public async void AllReport(bool isAll)
        {
            Task StudentReportTask = Task.Run(() => StudentReport(isAll));
            Task TeacherReportTask = Task.Run(() => TeacherReport(isAll));
            Task SchoolReportTask = Task.Run(() => SchoolReport(isAll));
            Task ResearchReportTask = Task.Run(() => Research(isAll));
            Task FinanceTask = Task.Run(() => Finance(isAll));

            var taskBag=new List<Task>{ StudentReportTask,TeacherReportTask,SchoolReportTask,ResearchReportTask,FinanceTask};

            var taskWhenAll = Task.WhenAll(taskBag);

            taskWhenAll.Wait();          
            //StudentReport(isAll);
            //TeacherReport(isAll);
            //SchoolReport(isAll);
            //Research(isAll);
            //Finance(isAll);
        }          
             
        public void StudentReport(bool isAll)
        {      
            var student = new Student(isAll);
            student.unit = unit;
            student.folder = folder;
            writeLog.Log($"StudentReport ,{folder} Start Export...", path);
                        
            student.ListExport(StageList.FirstStage, isAll);     
            //student.StatStudent();
            //student.StatUniversityStudent();
            //student.StatGraduateStudent();
            //student.StatUniversityGraduateStudent();
            //student.StatStudentOverseasHK();
            //student.StatStudentChina();
            //student.SirdProlongedStudyStudent();
            //student.SirdStudySituationInterscholastic();
            //student.SirdStudySituationMinor();
            //student.SirdStudySituationDoubleMajor();
            //student.StatDepartmentRegistrationRate();
            //student.StatSystemRegistrationRate();
            //student.StatUniversityRegistrationRate();
            //student.StatDropOutStudent();
            //student.StatSuspendStudent();
            //student.StatUniversityDropOutStudent();
            //student.SirdUniversityParticipation();
            //student.StudbUniversityStudentSchoolAttendanceRate();
            //student.SirdCollegeGrandPeople();
            //student.StatForeignStudentGroupByIdentity();
            //student.StatOutlandStudent();
            //student.StatForeignStudent();
            //student.StatForeignGraduateStudent108();
            //student.StatUniversityForeignGraduateStudent108();
            //student.SirdJointDualDegreeStudent108();
            //student.SirdJointDualTransnationalDegree108();
            //student.SirdJointDualDegreeCase108();
            //student.StatUniversitySuspendStudent();


            //Task StatStudentTask=Task.Run(()=> student.StatStudent());
            // Task StatUniversityStudent = Task.Run(() => student.StatUniversityStudent());
            // Task StatGraduateStudent = Task.Run(()=> student.StatGraduateStudent());
            // Task StatUniversityGraduateStudent = Task.Run(()=> student.StatUniversityGraduateStudent());
            // Task StatStudentOverseasHK = Task.Run(()=> student.StatStudentOverseasHK());
            // Task StatStudentChina = Task.Run(()=> student.StatStudentChina());
            // Task SirdProlongedStudyStudent = Task.Run(()=> student.SirdProlongedStudyStudent());
            // Task SirdStudySituationInterscholastic = Task.Run(()=> student.SirdStudySituationInterscholastic());
            // Task SirdStudySituationMinor = Task.Run(()=> student.SirdStudySituationMinor());
            // Task SirdStudySituationDoubleMajor = Task.Run(()=> student.SirdStudySituationDoubleMajor());
            // Task StatDepartmentRegistrationRate = Task.Run(()=> student.StatDepartmentRegistrationRate());
            // Task StatSystemRegistrationRate = Task.Run(()=> student.StatSystemRegistrationRate());
            // Task StatUniversityRegistrationRate = Task.Run(()=> student.StatUniversityRegistrationRate());
            // Task StatDropOutStudent = Task.Run(()=> student.StatDropOutStudent());
            // Task StatSuspendStudent = Task.Run(()=> student.StatSuspendStudent());
            // Task StatUniversityDropOutStudent = Task.Run(()=> student.StatUniversityDropOutStudent());
            // Task SirdUniversityParticipation = Task.Run(()=> student.SirdUniversityParticipation());
            // Task StudbUniversityStudentSchoolAttendanceRate = Task.Run(()=> student.StudbUniversityStudentSchoolAttendanceRate());
            // Task SirdCollegeGrandPeople = Task.Run(()=> student.SirdCollegeGrandPeople());
            // Task StatForeignStudentGroupByIdentity = Task.Run(()=> student.StatForeignStudentGroupByIdentity());
            // Task StatOutlandStudent = Task.Run(()=> student.StatOutlandStudent());
            // Task StatForeignStudent = Task.Run(()=> student.StatForeignStudent());
            // Task StatForeignGraduateStudent108 = Task.Run(()=> student.StatForeignGraduateStudent108());
            // Task StatUniversityForeignGraduateStudent108 = Task.Run(()=> student.StatUniversityForeignGraduateStudent108());
            // Task SirdJointDualDegreeStudent108 = Task.Run(()=> student.SirdJointDualDegreeStudent108());
            // Task SirdJointDualTransnationalDegree108 = Task.Run(()=> student.SirdJointDualTransnationalDegree108());
            // Task SirdJointDualDegreeCase108 = Task.Run(()=> student.SirdJointDualDegreeCase108());
            //Task StatUniversitySuspendStudent = Task.Run(() => student.StatUniversitySuspendStudent());
        }
       
        public void TeacherReport(bool isAll)
        {
            var teacher = new Teacher(isAll);
            teacher.unit = unit;
            teacher.folder = folder;
            writeLog.Log($"TeacherReport ,{folder} Start Export...", path);

            teacher.ListExport(StageList.FirstStage, isAll);
            //teacher.StatRegularTeacher();
            //teacher.StatUniversityRegularTeacher();
            //teacher.StatPartTimeTeacher();
            //teacher.StatUniversityPartTimeTeacher();
            //teacher.StatForeignTeacher();
            //teacher.SirdRegularTeacherClassHour();
            //teacher.StatForeignTeacherUniversity();
            //teacher.SirdUniversityRegularTeacherClassHour();
            //teacher.StatUniversityTeacherStudentRatio();
            //teacher.StatUniversityRegularTeacherYearRatio();
            //teacher.SirdEmplotmentCounselor();
            //teacher.SirdUniversityFullTeacherLvUpAndRate();
            //teacher.SirdUniversityOutsideTeacherAndRate();
            //teacher.MoePrivateUniversityInsideRegularTeacherPayAndRate();
            //teacher.MoeUniversityOutsideRegularTeacherPayAndRate();
            //teacher.SirdUniversityUnqualifiedAcadDirector();
        }
  
        public void SchoolReport(bool isAll)
        {
            var school = new School(isAll);
            school.unit = unit;
            school.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            school.ListExport(StageList.FirstStage, isAll);
            //school.SirdTuitionTollCollege();
            //school.SirdRequiredElectiveSubjectEarn();
            //school.SirdGraduateEarn();
            //school.StatLibary();
            //school.StatLibaryBookInforMationFunding();
            //school.StatSchoolBuildingsAndArea();
            //school.StatStudentDormitory();
            //school.StatAccommodationStatus();
            //school.SirdAssistancesForStudent();
            //school.SirdAssistancesForStudentResource();
            //school.MoeTuitionsFeesWavier();
            //school.SirdSchoolFeesChargesStandards();
            //school.SirdCoursesAndRatio();
            //school.SirdDirectorAndSupervisorList();
            //school.SirdIRWebsiteList();
            //school.SirdSchoolEstablishForeighnLanguageTeaching();
        }

        public void Research(bool isAll)
        {
            var research = new Research(isAll);
            research.unit = unit;
            research.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            research.ListExport(StageList.FirstStage, isAll);
            //research.SirdIndustryCooperativeResearchProjectRatio();
            //research.SirdIndustryCooperativeResearchProject();
            //research.SirdPatentAndAuthorizedCountRatio();
            //research.SirdIntellectualPropertyUse();
            //research.SirdRegularTeacherSurveyProjectFunds();
        }

        public void Finance(bool isAll)
        {
            var finance = new Finance(isAll);
            finance.unit = unit;
            finance.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            finance.ListExport(StageList.FirstStage, isAll);
            //finance.AccountingCashFlowsStatement();
            //finance.AccountingTuitionsFeesIncome();
            //finance.AccountingBalanceSheet();
            //finance.AccountingFinanceUrl();
            //finance.AccountingPublicFinanceRatio();
            //finance.AccountingPublicFinancialStatusFollowUp();
            //finance.AccountingPrivateCashFlowsStatement();
            //finance.AccountingPrivateTuitionsFeesIncome();
            //finance.AccountingPrivateBalanceSheet();
            //finance.AccountingPrivateFinanceUrl();
            //finance.AccountingPrivateFinanceRatio();
            //finance.AccountingPrivateIncome();
            //finance.AccountingPrivateCurrentExpenditure();
            //finance.AccountingPrivateCapitalExpenditures();
            //finance.AccountingPrivateFinancialStatusFollowUp();
            //finance.AccountingPrivateBalanceOfPayments();
            //finance.AccountingPrivateFinanceRatioAndMonitoringIndicator();
        }
    }

    public class DynamicReportExport<TViewModel>
        where TViewModel:class
    {
        private string[] SheetHeader { get; set; }
        private string[] SheetColumn { get; set; }

        private string[] StatisticalDefinition { get; set; }

        private string ReportName { get; }

        public DynamicReportExport(string reportName)
        {
            ReportName = reportName;
        }

        public void Export(IReadOnlyAppService<TViewModel> _reportService)
        {
            IReportExport export = _reportService as IReportExport;
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
        }
    }
}
