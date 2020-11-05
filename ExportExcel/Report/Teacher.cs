using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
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
    public  class Teacher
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

        public Teacher(bool _isExportAll)
        {
            isExportAll = _isExportAll;
            path = ConfigurationSettings.AppSettings["ExportPath"];
            DataStatus = ConfigurationSettings.AppSettings["DataStatus"];
            if (DataStatus.Equals("Y"))
                IsAudit = false;
            else
                IsAudit = true;
        }
        public void ExportBase(IReportExport _reportService)
        {
            //writeLog.Log(DateTime.Now+"-" + ReportID + "||" + ReportName, path);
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

        public void StatRegularTeacher()
        {
            ReportID = "StatRegularTeacher";
            IStatRegularTeacher IServcie = new StatRegularTeacher();
            StatRegularTeacherDefinitionCollection DefinitionCollection = new StatRegularTeacherDefinitionCollection();

            var DataService = new StatRegularTeacherService(IServcie, DefinitionCollection);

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

        public void StatUniversityRegularTeacher()
        {
            ReportID = "StatUniversityRegularTeacher";
            IStatUniversityRegularTeacher IServcie = new StatUniversityRegularTeacher();
            StatUniversityRegularTeacherDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherService(IServcie, DefinitionCollection);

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

        public void StatPartTimeTeacher()
        {
            ReportID = "StatPartTimeTeacher";
            IStatPartTimeTeacher IServcie = new StatPartTimeTeacher();
            StatPartTimeTeacherDefinitionCollection DefinitionCollection = new StatPartTimeTeacherDefinitionCollection();

            var DataService = new StatPartTimeTeacherService(IServcie, DefinitionCollection);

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

        public void StatUniversityPartTimeTeacher()
        {
            ReportID = "StatUniversityPartTimeTeacher";
            IStatUniversityPartTimeTeacher IServcie = new StatUniversityPartTimeTeacher();
            StatUniversityPartTimeTeacherDefinitionCollection DefinitionCollection = new StatUniversityPartTimeTeacherDefinitionCollection();

            var DataService = new StatUniversityPartTimeTeacherService(IServcie, DefinitionCollection);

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

        public void StatForeignTeacher()
        {
            ReportID = "StatForeignTeacher";
            IStatForeignTeacher IServcie = new StatForeignTeacher();
            StatForeignTeacherDefinitionCollection DefinitionCollection = new StatForeignTeacherDefinitionCollection();

            var DataService = new StatForeignTeacherService(IServcie, DefinitionCollection);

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

        public void SirdRegularTeacherClassHour()
        {
            ReportID = "SirdRegularTeacherClassHour";
            ISirdRegularTeacherClassHour IServcie = new SirdRegularTeacherClassHour();
            SirdRegularTeacherClassHourDefinitionCollection DefinitionCollection = new SirdRegularTeacherClassHourDefinitionCollection();

            var DataService = new SirdRegularTeacherClassHourService(IServcie, DefinitionCollection);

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

        public void StatForeignTeacherUniversity()
        {
            ReportID = "StatForeignTeacherUniversity";
            IStatForeignTeacherUniversity IServcie = new StatForeignTeacherUniversity();
            StatForeignTeacherUniversityDefinitionCollection DefinitionCollection = new StatForeignTeacherUniversityDefinitionCollection();

            var DataService = new StatForeignTeacherUniversityService(IServcie, DefinitionCollection);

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

        public void SirdUniversityRegularTeacherClassHour()
        {
            ReportID = "SirdUniversityRegularTeacherClassHour";
            ISirdUniversityRegularTeacherClassHour IServcie = new SirdUniversityRegularTeacherClassHour();
            SirdUniversityRegularTeacherClassHourDefinitionCollection DefinitionCollection = new SirdUniversityRegularTeacherClassHourDefinitionCollection();

            var DataService = new SirdUniversityRegularTeacherClassHourService(IServcie, DefinitionCollection);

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

        public void StatUniversityTeacherStudentRatio()
        {
            ReportID = "StatUniversityTeacherStudentRatio";
            IStatUniversityTeacherStudentRatio IServcie = new StatUniversityTeacherStudentRatio();
            StatUniversityTeacherStudentRatioDefinitionCollection DefinitionCollection = new StatUniversityTeacherStudentRatioDefinitionCollection();

            var DataService = new StatUniversityTeacherStudentRatioService(IServcie, DefinitionCollection);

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

        public void StatUniversityRegularTeacherYearRatio()
        {
            ReportID = "StatUniversityRegularTeacherYearRatio";
            IStatUniversityRegularTeacherYearRatio IServcie = new StatUniversityRegularTeacherYearRatio();
            StatUniversityRegularTeacherYearRatioDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherYearRatioDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherYearRatioService(IServcie, DefinitionCollection);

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

        public void SirdEmplotmentCounselor()
        {
            ReportID = "SirdEmplotmentCounselor";
            ISirdEmplotmentCounselor IServcie = new SirdEmplotmentCounselor();
            SirdEmplotmentCounselorDefinitionCollection DefinitionCollection = new SirdEmplotmentCounselorDefinitionCollection();

            var DataService = new SirdEmplotmentCounselorService(IServcie, DefinitionCollection);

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

        public void SirdUniversityFullTeacherLvUpAndRate()
        {
            ReportID = "SirdUniversityFullTeacherLvUpAndRate";
            ISirdUniversityFullTeacherLvUpAndRate IServcie = new SirdUniversityFullTeacherLvUpAndRate();
            SirdUniversityFullTeacherLvUpAndRateDefinitionCollection DefinitionCollection = new SirdUniversityFullTeacherLvUpAndRateDefinitionCollection();

            var DataService = new SirdUniversityFullTeacherLvUpAndRateService(IServcie, DefinitionCollection);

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

        public void SirdUniversityOutsideTeacherAndRate()
        {
            ReportID = "SirdUniversityOutsideTeacherAndRate";
            ISirdUniversityOutsideTeacherAndRate IServcie = new SirdUniversityOutsideTeacherAndRate();
            SirdUniversityOutsideTeacherAndRateDefinitionCollection DefinitionCollection = new SirdUniversityOutsideTeacherAndRateDefinitionCollection();

            var DataService = new SirdUniversityOutsideTeacherAndRateService(IServcie, DefinitionCollection);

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

        public void MoePrivateUniversityInsideRegularTeacherPayAndRate()
        {
            ReportID = "MoePrivateUniversityInsideRegularTeacherPayAndRate";
            IMoePrivateUniversityInsideRegularTeacherPayAndRate IServcie = new MoePrivateUniversityInsideRegularTeacherPayAndRate();
            MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection DefinitionCollection = new MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection();

            var DataService = new MoePrivateUniversityInsideRegularTeacherPayAndRateService(IServcie, DefinitionCollection);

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

        public void MoeUniversityOutsideRegularTeacherPayAndRate()
        {
            ReportID = "MoeUniversityOutsideRegularTeacherPayAndRate";
            IMoeUniversityOutsideRegularTeacherPayAndRate IServcie = new MoeUniversityOutsideRegularTeacherPayAndRate();
            MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection DefinitionCollection = new MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection();

            var DataService = new MoeUniversityOutsideRegularTeacherPayAndRateService(IServcie, DefinitionCollection);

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

        public void SirdUniversityUnqualifiedAcadDirector()
        {
            ReportID = "SirdUniversityUnqualifiedAcadDirector";
            ISirdUniversityUnqualifiedAcadDirector IServcie = new SirdUniversityUnqualifiedAcadDirector();
            SirdUniversityUnqualifiedAcadDirectorDefinitionCollection DefinitionCollection = new SirdUniversityUnqualifiedAcadDirectorDefinitionCollection();

            var DataService = new SirdUniversityUnqualifiedAcadDirectorService(IServcie, DefinitionCollection);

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
