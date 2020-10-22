using ExportExcel.ExcelObject;
using ExportExcel.Report;
using Infrastructure.Helper.Log;
using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.Heip;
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
            "SirdGraudatedMasterAndDoctorateThesis", //2020 新表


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
                writeLog.Log($"壓縮路徑：{zipPath}");
                Config.CreateZipFile(zipPath, university.UNIVERSITY_CHT_NAME);
            }
            writeLog.Log("壓縮完成");
        }

        public void FirstStageReportExport()
        {
            var student = new Student(false);
            var teacher = new Teacher(false);
            var research = new Research(false);
            var school = new School(false);
            var finance = new Finance(false);

            writeLog.Log("第一階段表冊匯出...", path);
            writeLog.Log("學生類...",path);
            student.unit = unit;
            student.folder = folder;
            student.ListExport(FirstStageReportList(), false);

            writeLog.Log("教職類...", path);
            teacher.unit = unit;
            teacher.folder = folder;
            teacher.ListExport(FirstStageReportList(), false);

            writeLog.Log("校務類...", path);
            school.unit = unit;
            school.folder = folder;
            school.ListExport(FirstStageReportList(), false);

            writeLog.Log("研究類...", path);
            research.unit = unit;
            research.folder = folder;
            research.ListExport(FirstStageReportList(), false);

            writeLog.Log("財務類...", path);
            finance.unit = unit;
            finance.folder = folder;
            finance.ListExport(FirstStageReportList(), false);
         
        }

       

     
    }
}
