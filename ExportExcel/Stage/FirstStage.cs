using ExportExcel.ExcelObject;
using ExportExcel.Report;
using Infrastructure.Helper.Log;
using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public class FirstStage
    {
        private IPEntities IPContext = new IPEntities();
        private WriteLog writeLog = new WriteLog();
        private string folder;
        private string unit;
        private string path { get; set; }
        private string unitKey;
        public FirstStage()
        {
            path = ConfigurationSettings.AppSettings["ExportPath"];
        }
        public List<string> FirstStageReportList()
        {
            List<string> ReportList = new List<string>() {
             //學生
            "StatStudent",
            "StatUniversityStudent",
            "StatGraduateStudent" ,
            "StatUniversityGraduateStudent",
            "SirdCollegeGrandPeople",
            "StatOutlandStudent",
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
            "StudbChineseDegreeSuspensionStatus",
            "StatDropOutStudent",
            "StatUniversityDropOutStudent",
            "StudbChineseDegreeDropOutStatus",
            "StudbUniversityStudentSchoolAttendanceRate",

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

            //研究
            "SirdIndustryCooperativeResearchProjectRatio",
            "SirdIndustryCooperativeResearchProject",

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


            };

            return ReportList;
        }
      
        public void ExportUniversity()
        {            
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();
            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;

                writeLog.Log("第一階段表冊匯出...");
                FirstStageReportExport();

                var zipPath = $@"{path}\{folder}";
                writeLog.Log($"壓縮打包…{ university.UNIVERSITY_CHT_NAME}");
                Config.CreateZipFile(zipPath, university.UNIVERSITY_CHT_NAME);
            }
            writeLog.Log("壓縮完成");
        }

        public void FirstStageReportExport()
        {
            writeLog.Log("第一階段表冊匯出...", path);
            writeLog.Log("學生類...",path);
            StudentExport(FirstStageReportList(), false);
            writeLog.Log("教職類...", path);
            TeacherExport(FirstStageReportList(), false);
            writeLog.Log("校務類...", path);
            SchoolExport(FirstStageReportList(), false);
        }

        public void StudentExport(List<string> ReportList, bool isAll)
        {
            var student = new Student(isAll);
            student.unit = unit;
            student.folder = folder;
            writeLog.Log($"{DateTime.Now}：StudentExport ,{folder} Start Export...", path);

            foreach (var report in ReportList)
            {
                switch (report)
                {
                    case "StatStudent":
                        student.StatStudent();
                        break;
                    case "StatUniversityStudent":
                        student.StatUniversityStudent();
                        break;
                    case "StatGraduateStudent":
                        student.StatGraduateStudent();
                        break;
                    case "StatUniversityGraduateStudent":
                        student.StatUniversityGraduateStudent();
                        break;
                    case "StatStudentOverseasHK":
                        student.StatStudentOverseasHK();
                        break;
                    case "StatStudentChina":
                        student.StatStudentChina();
                        break;
                    case "SirdProlongedStudyStudent":
                        student.SirdProlongedStudyStudent();
                        break;
                    case "SirdStudySituationInterscholastic":
                        student.SirdStudySituationInterscholastic();
                        break;
                    case "SirdStudySituationMinor":
                        student.SirdStudySituationMinor();
                        break;
                    case "SirdStudySituationDoubleMajor":
                        student.SirdStudySituationDoubleMajor();
                        break;
                    case "StatDepartmentRegistrationRate":
                        student.StatDepartmentRegistrationRate();
                        break;
                    case "StatSystemRegistrationRate":
                        student.StatSystemRegistrationRate();
                        break;
                    case "StatUniversityRegistrationRate":
                        student.StatUniversityRegistrationRate();
                        break;
                    case "StatDropOutStudent":
                        student.StatDropOutStudent();
                        break;
                    case "StatSuspendStudent":
                        student.StatSuspendStudent();
                        break;
                    case "StatUniversityDropOutStudent":
                        student.StatUniversityDropOutStudent();
                        break;
                    case "SirdUniversityParticipation":
                        student.SirdUniversityParticipation();
                        break;
                    case "StudbUniversityStudentSchoolAttendanceRate":
                        student.StudbUniversityStudentSchoolAttendanceRate();
                        break;
                    case "SirdCollegeGrandPeople":
                        student.SirdCollegeGrandPeople();
                        break;
                    case "StatForeignStudentGroupByIdentity":
                        student.StatForeignStudentGroupByIdentity();
                        break;
                    case "StatOutlandStudent":
                        student.StatOutlandStudent();
                        break;
                    case "StatForeignStudent":
                        student.StatForeignStudent();
                        break;
                    case "StatForeignGraduateStudent108":
                        student.StatForeignGraduateStudent108();
                        break;
                    case "StatUniversityForeignGraduateStudent108":
                        student.StatUniversityForeignGraduateStudent108();
                        break;
                    case "SirdJointDualDegreeStudent108":
                        student.SirdJointDualDegreeStudent108();
                        break;
                    case "SirdJointDualTransnationalDegree108":
                        student.SirdJointDualTransnationalDegree108();
                        break;
                    case "SirdJointDualDegreeCase108":
                        student.SirdJointDualDegreeCase108();
                        break;
                    case "StatUniversitySuspendStudent":
                        student.StatUniversitySuspendStudent();
                        break;
                }
            }
        }
        public void TeacherExport(List<string> ReportList, bool isAll)
        {
            var teacher = new Teacher(isAll);
            teacher.unit = unit;
            teacher.folder = folder;
            foreach (var report in ReportList)
            {
                writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "StatRegularTeacher":
                        teacher.StatRegularTeacher();
                        break;
                    case "StatUniversityRegularTeacher":
                        teacher.StatUniversityRegularTeacher();
                        break;
                    case "StatPartTimeTeacher":
                        teacher.StatPartTimeTeacher();
                        break;
                    case "StatUniversityPartTimeTeacher":
                        teacher.StatUniversityPartTimeTeacher();
                        break;
                    case "StatForeignTeacher":
                        teacher.StatForeignTeacher();
                        break;
                    case "SirdRegularTeacherClassHour":
                        teacher.SirdRegularTeacherClassHour();
                        break;
                    case "StatForeignTeacherUniversity":
                        teacher.StatForeignTeacherUniversity();
                        break;
                    case "SirdUniversityRegularTeacherClassHour":
                        teacher.SirdUniversityRegularTeacherClassHour();
                        break;
                    case "StatUniversityTeacherStudentRatio":
                        teacher.StatUniversityTeacherStudentRatio();
                        break;
                    case "StatUniversityRegularTeacherYearRatio":
                        teacher.StatUniversityRegularTeacherYearRatio();
                        break;
                    case "SirdEmplotmentCounselor":
                        teacher.SirdEmplotmentCounselor();
                        break;
                    case "SirdUniversityFullTeacherLvUpAndRate":
                        teacher.SirdUniversityFullTeacherLvUpAndRate();
                        break;
                    case "SirdUniversityOutsideTeacherAndRate":
                        teacher.SirdUniversityOutsideTeacherAndRate();
                        break;
                    case "MoePrivateUniversityInsideRegularTeacherPayAndRate":
                        teacher.MoePrivateUniversityInsideRegularTeacherPayAndRate();
                        break;
                    case "MoeUniversityOutsideRegularTeacherPayAndRate":
                        teacher.MoeUniversityOutsideRegularTeacherPayAndRate();
                        break;
                    case "SirdUniversityUnqualifiedAcadDirector":
                        teacher.SirdUniversityUnqualifiedAcadDirector();
                        break;
                }
            }
        }

        public void SchoolExport(List<string> ReportList, bool isAll)
        {
            var school = new School(isAll);
            school.unit = unit;
            school.folder = folder;
            foreach (var report in ReportList)
            {
                writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "SirdTuitionTollCollege":
                        school.SirdTuitionTollCollege();
                        break;
                    case "SirdRequiredElectiveSubjectEarn":
                        school.SirdRequiredElectiveSubjectEarn();
                        break;
                    case "SirdSchoolEstablishForeighnLanguageTeaching":
                        school.SirdSchoolEstablishForeighnLanguageTeaching();
                        break;
                    case "SirdGraduateEarn":
                        school.SirdGraduateEarn();
                        break;
                    case "StatLibary":
                        school.StatLibary();
                        break;
                    case "StatLibaryBookInforMationFunding":
                        school.StatLibaryBookInforMationFunding();
                        break;
                    case "StatSchoolBuildingsAndArea":
                        school.StatSchoolBuildingsAndArea();
                        break;
                    case "StatStudentDormitory":
                        school.StatStudentDormitory();
                        break;
                    case "StatAccommodationStatus":
                        school.StatAccommodationStatus();
                        break;
                    case "SirdAssistancesForStudent":
                        school.SirdAssistancesForStudent();
                        break;
                    case "SirdAssistancesForStudentResource":
                        school.SirdAssistancesForStudentResource();
                        break;
                    case "MoeTuitionsFeesWavier":
                        school.MoeTuitionsFeesWavier();
                        break;
                    case "SirdSchoolFeesChargesStandards":
                        school.SirdSchoolFeesChargesStandards();
                        break;
                    case "SirdCoursesAndRatio":
                        school.SirdCoursesAndRatio();
                        break;
                    case "SirdDirectorAndSupervisorList":
                        school.SirdDirectorAndSupervisorList();
                        break;
                    case "SirdIRWebsiteList":
                        school.SirdIRWebsiteList();
                        break;
                }
            }
        }

        public void ResearchExport(List<string> ReportList, bool isAll)
        {
            var research = new Research(isAll);
            research.unit = unit;
            research.folder = folder;
            foreach (var report in ReportList)
            {
                writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "SirdIndustryCooperativeResearchProjectRatio":
                        research.SirdIndustryCooperativeResearchProjectRatio();
                        break;
                 
                }
            }
        }
    }
}
