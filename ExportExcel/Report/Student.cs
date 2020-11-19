using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ExportExcel.Report
{
    public  class Student
    {
        private IPEntities IPContext = new IPEntities();
        private ExcelFile ExportFile;
        private WriteLog writeLog = new WriteLog();

        private string path { get; set; }
        private string[] SheetHeader { get; set; }
        private string[] SheetColumn { get; set; }
        private string[] StatisticalDefinition { get; set; }

        public string folder { get; set; }
        public string unit { get; set; }        
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }

        public Student(bool _isExportAll)
        {
            isExportAll = _isExportAll;
            path =ConfigurationSettings.AppSettings["ExportPath"];
            DataStatus = ConfigurationSettings.AppSettings["DataStatus"];

            if (DataStatus.Equals("Y"))
                IsAudit = false;
            else
                IsAudit = true;
        }

        public void ExportBase(IReportExport _reportService)
        {
            //writeLog.Log(DateTime.Now + "-" + ReportID + "||" + ReportName, path);
            IReportExport export = _reportService as IReportExport;
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_DESC).FirstOrDefault();
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
            
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");

     
        }

        public void ListExport(List<string> ReportList, bool isAll)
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
                    case "SirdGraudatedMasterAndDoctorateThesis":
                        student.SirdGraudatedMasterAndDoctorateThesis();
                        break;
                }
            }
        }

        /// <summary>
        /// 學1-1.正式學籍在學學生人數-以「系(所)」統計
        ///  ReportID = "StatStudent"
        /// </summary>
        public void StatStudent()
        {           
            ReportID = "StatStudent";            
            IStatStudent statStudent = new StatStudent();
            StatStudentDefinitionCollection statStudentDefinitionCollection = new StatStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatStudentService(statStudent, reportDisplayFormService, statStudentDefinitionCollection);
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_DESC).FirstOrDefault();
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            StatisticalDefinition = DataService.ExportStatisticalDefinition(true);
            SheetHeader = DataService.ExportSheetHeader(ReportName,true);
            SheetColumn = DataService.ExportSheetColumn(true);

            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);

        }

        /// <summary>
        /// 學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計
        ///   ReportID = "StatUniversityStudent";
        /// </summary>
        public void StatUniversityStudent()
        {
            ReportID = "StatUniversityStudent";
            IStatUniversityStudent statUniversityStudent = new StatUniversityStudent();
            StatUniversityStudentDefinitionCollection DefinitionCollection = new StatUniversityStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatUniversityStudentService(statUniversityStudent, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

               var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);

        }

        public void StatGraduateStudent()
        {
            ReportID = "StatGraduateStudent";
            IStatGraduateStudent IServcie = new StatGraduateStudent();
            StatGraduateStudentDefinitionCollection DefinitionCollection = new StatGraduateStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatGraduateStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

               var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityGraduateStudent()
        {
            ReportID = "StatUniversityGraduateStudent";
            IStatUniversityGraduateStudent IServcie = new StatUniversityGraduateStudent();
            StatUniversityGraduateStudentDefinitionCollection DefinitionCollection = new StatUniversityGraduateStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatUniversityGraduateStudentService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatStudentOverseasHK()
        {
            ReportID = "StatStudentOverseasHK";
            IStatStudentOverseasHK IServcie = new StatStudentOverseasHK();
            StatStudentOverseasHKDefinitionCollection DefinitionCollection = new StatStudentOverseasHKDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatStudentOverseasHKService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatStudentChina()
        {
            ReportID = "StatStudentChina";
            IStatStudentChina IServcie = new StatStudentChina();
            StatStudentChinaDefinitionCollection DefinitionCollection = new StatStudentChinaDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatStudentChinaService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdProlongedStudyStudent()
        {
            ReportID = "SirdProlongedStudyStudent";
            ISirdProlongedStudyStudent IServcie = new SirdProlongedStudyStudent();
            SirdProlongedStudyStudentDefinitionCollection DefinitionCollection = new SirdProlongedStudyStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdProlongedStudyStudentService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.Year);
                FilterData = FilterData.Where(x => x.University_ID.Equals(unit) && x.Year.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdStudySituationInterscholastic()
        {
            ReportID = "SirdStudySituationInterscholastic";
            ISirdStudySituationInterscholastic IServcie = new SirdStudySituationInterscholastic();
            SirdStudySituationInterscholasticDefinitionCollection DefinitionCollection = new SirdStudySituationInterscholasticDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdStudySituationInterscholasticService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdStudySituationMinor()
        {
            ReportID = "SirdStudySituationMinor";
            ISirdStudySituationMinor IServcie = new SirdStudySituationMinor();
            SirdStudySituationMinorDefinitionCollection DefinitionCollection = new SirdStudySituationMinorDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdStudySituationMinorService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdStudySituationDoubleMajor()
        {
            ReportID = "SirdStudySituationDoubleMajor";
            ISirdStudySituationDoubleMajor IServcie = new SirdStudySituationDoubleMajor();
            SirdStudySituationDoubleMajorDefinitionCollection DefinitionCollection = new SirdStudySituationDoubleMajorDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdStudySituationDoubleMajorService(IServcie, reportDisplayFormService, DefinitionCollection);
            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatDepartmentRegistrationRate()
        {
            ReportID = "StatDepartmentRegistrationRate";
            IStatDepartmentRegistrationRate IServcie = new StatDepartmentRegistrationRate();           
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatDepartmentRegistrationRateDefinitionCollection DefinitionCollection = new StatDepartmentRegistrationRateDefinitionCollection();

            var DataService = new StatDepartmentRegistrationRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatSystemRegistrationRate()
        {
            ReportID = "StatSystemRegistrationRate";
            IStatSystemRegistrationRate IServcie = new StatSystemRegistrationRate();
            StatSystemRegistrationRateDefinitionCollection DefinitionCollection = new StatSystemRegistrationRateDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatSystemRegistrationRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityRegistrationRate()
        {
            ReportID = "StatUniversityRegistrationRate";
            IStatUniversityRegistrationRate IServcie = new StatUniversityRegistrationRate();
            StatUniversityRegistrationRateDefinitionCollection DefinitionCollection = new StatUniversityRegistrationRateDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatUniversityRegistrationRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatDropOutStudent()
        {
            ReportID = "StatDropOutStudent";
            IStatDropOutStudent IServcie = new StatDropOutStudent();
            StatDropOutStudentDefinitionCollection DefinitionCollection = new StatDropOutStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            var DataService = new StatDropOutStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

         public void StatSuspendStudent()
        {
            ReportID = "StatSuspendStudent";
            IStatSuspendStudent IServcie = new StatSuspendStudent();
            StatSuspendStudentDefinitionCollection DefinitionCollection = new StatSuspendStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            var DataService = new StatSuspendStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityDropOutStudent()
        {
            ReportID = "StatUniversityDropOutStudent";
            IStatUniversityDropOutStudent IServcie = new StatUniversityDropOutStudent();
            StatUniversityDropOutStudentDefinitionCollection DefinitionCollection = new StatUniversityDropOutStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            var DataService = new StatUniversityDropOutStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityParticipation()
        {
            ReportID = "SirdUniversityParticipation";
            ISirdUniversityParticipation IServcie = new SirdUniversityParticipation();
            SirdUniversityParticipationDefinitionCollection DefinitionCollection = new SirdUniversityParticipationDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdUniversityParticipationService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StudbUniversityStudentSchoolAttendanceRate()
        {
            ReportID = "StudbUniversityStudentSchoolAttendanceRate";
            IStudbUniversityStudentSchoolAttendanceRate IServcie = new StudbUniversityStudentSchoolAttendanceRate();
            StudbUniversityStudentSchoolAttendanceRateDefinitionCollection DefinitionCollection = new StudbUniversityStudentSchoolAttendanceRateDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StudbUniversityStudentSchoolAttendanceRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdCollegeGrandPeople()
        {
            ReportID = "SirdCollegeGrandPeople";
            ISirdCollegeGrandPeople IServcie = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection DefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdCollegeGrandPeopleService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatForeignStudentGroupByIdentity()
        {
            ReportID = "StatForeignStudentGroupByIdentity";
            IStatForeignStudentGroupByIdentity IServcie = new StatForeignStudentGroupByIdentity();
            StatForeignStudentGroupByIdentityDefinitionCollection DefinitionCollection = new StatForeignStudentGroupByIdentityDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatForeignStudentGroupByIdentityService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatOutlandStudent()
        {
            ReportID = "StatOutlandStudent";
            IStatOutlandStudent IServcie = new StatOutlandStudent();
            StatOutlandStudentDefinitionCollection DefinitionCollection = new StatOutlandStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatOutlandStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatForeignStudent()
        {
            ReportID = "StatForeignStudent";
            IStatForeignStudent IServcie = new StatForeignStudent();
            StatForeignStudentDefinitionCollection DefinitionCollection = new StatForeignStudentDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatForeignStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatForeignGraduateStudent108()
        {
            ReportID = "StatForeignGraduateStudent108";
            IStatForeignGraduateStudent108 IServcie = new StatForeignGraduateStudent108();
            StatForeignGraduateStudent108DefinitionCollection DefinitionCollection = new StatForeignGraduateStudent108DefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatForeignGraduateStudent108Service(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityForeignGraduateStudent108()
        {
            ReportID = "StatUniversityForeignGraduateStudent108";
            IStatUniversityForeignGraduateStudent108 IServcie = new StatUniversityForeignGraduateStudent108();
            StatUniversityForeignGraduateStudent108DefinitionCollection DefinitionCollection = new StatUniversityForeignGraduateStudent108DefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new StatUniversityForeignGraduateStudent108Service(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdJointDualDegreeStudent108()
        {
            ReportID = "SirdJointDualDegreeStudent108";
            ISirdJointDualDegreeStudent108 IServcie = new SirdJointDualDegreeStudent108();
            SirdJointDualDegreeStudent108DefinitionCollection DefinitionCollection = new SirdJointDualDegreeStudent108DefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdJointDualDegreeStudent108Service(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdJointDualTransnationalDegree108()
        {
            ReportID = "SirdJointDualTransnationalDegree108";
            ISirdJointDualTransnationalDegree108 IServcie = new SirdJointDualTransnationalDegree108();
            SirdJointDualTransnationalDegree108DefinitionCollection DefinitionCollection = new SirdJointDualTransnationalDegree108DefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdJointDualTransnationalDegree108Service(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void  SirdJointDualDegreeCase108()
        {
            ReportID = "SirdJointDualDegreeCase108";
            ISirdJointDualDegreeCase108 IServcie = new SirdJointDualDegreeCase108();
            SirdJointDualDegreeCase108DefinitionCollection DefinitionCollection = new SirdJointDualDegreeCase108DefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdJointDualDegreeCase108Service(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        } 

        public void StatUniversitySuspendStudent()
        {
            ReportID = "StatUniversitySuspendStudent";
            IStatUniversitySuspendStudent IServcie = new StatUniversitySuspendStudent();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversitySuspendStudentDefinitionCollection DefinitionCollection = new StatUniversitySuspendStudentDefinitionCollection();

            var DataService = new StatUniversitySuspendStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdGraudatedMasterAndDoctorateThesis()
        {
            ReportID = "SirdGraudatedMasterAndDoctorateThesis";
            ISirdGraudatedMasterAndDoctorateThesis IServcie = new SirdGraudatedMasterAndDoctorateThesis();
            SirdGraudatedMasterAndDoctorateThesisDefinitionCollection DefinitionCollection = new SirdGraudatedMasterAndDoctorateThesisDefinitionCollection();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();

            var DataService = new SirdGraudatedMasterAndDoctorateThesisService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isExportAll && isData)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                Config.ProcessingThread(thread);
            }
            if (isData)
            {            
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                Config.ProcessingThread(thread);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        
    }
}
