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

        private bool isExportAll { get; set; }


        public ExportReport()
        {          
            new Initial().VirtualContext();
            path = ConfigurationSettings.AppSettings["ExportPath"];
        }
               
        public void ExportAll()
        {
            isExportAll = true;
            AllReport(isExportAll);
            writeLog.Log("全部表冊匯出完成");
        }

        public void ExportUniversity()
        {
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();
            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;

                AllReport(false);
               
                var zipPath = $@"{path}\{folder}";
                writeLog.Log($"壓縮打包…{ university.UNIVERSITY_CHT_NAME}");
                CreateZipFile(zipPath, university.UNIVERSITY_CHT_NAME);               
            }
            writeLog.Log("壓縮完成");
        }
        public void CreateZipFile(string zipPath,string zipName)
        {
            //var path = zipPath + @"\zip\";
            Directory.CreateDirectory(path);
        
            ZipFile.CreateFromDirectory(zipPath, $"{path+@"\"+ zipName}.zip");
          
            System.Threading.Thread.Sleep(500);

        }

        public void AllReport(bool isExportAll)
        {           
            StudentReport(isExportAll);
            TeacherReport(isExportAll);
        }          
             
        public void StudentReport(bool isExportAll)
        {      
            var student = new Student(isExportAll);
            student.unit = unit;
            student.folder = folder;
            writeLog.Log($"{DateTime.Now}：StudentReport ,{folder} Start Export...", path);
              
            student.StatStudent();         
            student.StatUniversityStudent();
            student.StatGraduateStudent();
            student.StatUniversityGraduateStudent();
            student.StatStudentOverseasHK();
            student.StatStudentChina();
            student.SirdProlongedStudyStudent();
            student.SirdStudySituationInterscholastic();
            student.SirdStudySituationMinor();
            student.SirdStudySituationDoubleMajor();
            student.StatDepartmentRegistrationRate();
            student.StatSystemRegistrationRate();
            student.StatUniversityRegistrationRate();
            student.StatDropOutStudent();
            student.StatSuspendStudent();
            student.StatUniversityDropOutStudent();
            student.SirdUniversityParticipation();
            student.StudbUniversityStudentSchoolAttendanceRate();
            student.SirdCollegeGrandPeople();
            student.StatForeignStudentGroupByIdentity();
            student.StatOutlandStudent();
            student.StatForeignStudent();
            student.StatForeignGraduateStudent108();
            student.StatUniversityForeignGraduateStudent108();
            student.SirdJointDualDegreeStudent108();
            student.SirdJointDualTransnationalDegree108();
            student.SirdJointDualDegreeCase108();
            student.StatUniversitySuspendStudent();
        }
       
        public void TeacherReport(bool isExportAll)
        {
            var teacher = new Teacher(isExportAll);
            teacher.unit = unit;
            teacher.folder = folder;
            writeLog.Log($"{DateTime.Now}：TeacherReport ,{folder} Start Export...", path);
         
            teacher.StatRegularTeacher();
            teacher.StatUniversityRegularTeacher();
            teacher.StatPartTimeTeacher();
            teacher.StatUniversityPartTimeTeacher();
            teacher.StatForeignTeacher();
            teacher.SirdRegularTeacherClassHour();
            teacher.StatForeignTeacherUniversity();
            teacher.SirdUniversityRegularTeacherClassHour();
            teacher.StatUniversityTeacherStudentRatio();
            teacher.StatUniversityRegularTeacherYearRatio();
            teacher.SirdEmplotmentCounselor();
            teacher.SirdUniversityFullTeacherLvUpAndRate();
            teacher.SirdUniversityOutsideTeacherAndRate();
            teacher.MoePrivateUniversityInsideRegularTeacherPayAndRate();
            teacher.MoeUniversityOutsideRegularTeacherPayAndRate();
            teacher.SirdUniversityUnqualifiedAcadDirector();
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
            SheetHeader = export.ExportSheetHeader(ReportName);
            SheetColumn = export.ExportSheetColumn(true);
        }
    }
}
