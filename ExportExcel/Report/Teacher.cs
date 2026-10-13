using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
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
    public  class Teacher
    {
        private HEIPEntities HEIPContext= new HEIPEntities();
        private IPEntities IPContext = new IPEntities();
        private ExcelFile ExportFile;
        private WriteLog writeLog = new WriteLog();

        private string path { get; set; }
        private string[] SheetHeader { get; set; }
        private string[] SheetColumn { get; set; }
        private string[] StatisticalDefinition { get; set; }

        public string folder { get; set; }
        public string unit { get; set; }
        public string unitkey { get; set; }
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }
        private string MoneyUnit { get; set; }
        private string FileType { get; set; } = "xlsx";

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
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            var header = IPContext.SBR_REPORT_DISPLAY_FORM.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.SHEET_HEADER).FirstOrDefault().ToArray();
            MoneyUnit=_reportService.MoneyUnit;
             StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,false);
            SheetColumn = export.ExportSheetColumn(false);
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
            if (SheetColumn.Count() == 0 || SheetHeader.Count() == 0)
                writeLog.Log($"{DateTime.Now}：ERROR-{ReportID}-{ReportName}||SheetHeader:{SheetHeader.Count()} ||SheetColumn:{SheetColumn.Count()}", path);
        }

        public async void DataExportToExcel<T>(IEnumerable<T> FilterData, bool isExportAll)
        {
            if (isExportAll)
                foreach (var filetype in ExcelObject.GemboxeExportExcel.FileTypeList())
                    Config.ProcessingThread(new Thread(() => ExcelObject.GemboxeExportExcel.EntityToExcel_IPService(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, $@"AllReports\{filetype}", MoneyUnit, filetype)));

            else
                Config.ProcessingThread(new Thread(() => ExcelObject.GemboxeExportExcel.EntityToExcel_IPService(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder, MoneyUnit, FileType)));
        }

        public void ListExport(List<string> ReportList, bool isAll)
        {
            var teacher = new Teacher(isAll);
            teacher.unit = unit;
            teacher.unitkey = unitkey;
            teacher.folder = folder;
            foreach (var report in ReportList)
            {
                //writeLog.Log($"{report} Start Export...", path);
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
                    case "SirdEmplotmentCounselor_New":
                        teacher.SirdEmplotmentCounselor_New();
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

                    case "StatUniversityRegularTeacherPreparedByAge":
                        teacher.StatUniversityRegularTeacherPreparedByAge();
                        break;
                    case "StatUniversityRegularTeacherPreparedByTotal":
                        teacher.StatUniversityRegularTeacherPreparedByTotal();
                        break; 
                    case "StatUniversityRegularTeacherPreparedByDegree":
                        teacher.StatUniversityRegularTeacherPreparedByDegree();
                        break;
                    case "StatUniversityPartTimeTeacherHourlyFee":
                        teacher.StatUniversityPartTimeTeacherHourlyFee();
                        break;
                    case "SirdUniversityRetirePrivateSchool":
                        teacher.SirdUniversityRetirePrivateSchool();
                        break;
                    case "SirdUniversityPartTimeTeacherEmploymentSituation":
                        teacher.SirdUniversityPartTimeTeacherEmploymentSituation();
                        break;
                    case "SirdUniversityPartTimeTeacherNotRehireReasons":
                        teacher.SirdUniversityPartTimeTeacherNotRehireReasons();
                        break;
                    case "SirdUniversityPaymentOfAcademic":
                        teacher.SirdUniversityPaymentOfAcademic();
                        break;
                    case "SirdUniversityBasicTeachHours":
                        teacher.SirdUniversityBasicTeachHours();
                        break;
                    case "SirdActualTeachingMoreThanBasicTeachHours":
                        teacher.SirdActualTeachingMoreThanBasicTeachHours();
                        break;
                    case "SirdUniversityActualTeachingMoreThanBasicTeachHours":
                        teacher.SirdUniversityActualTeachingMoreThanBasicTeachHours();
                        break;
                    case "SirdReduceTeachingHours":
                        teacher.SirdReduceTeachingHours();
                        break;
                    case "SirdUniversityReduceTeachingHours":
                        teacher.SirdUniversityReduceTeachingHours();
                        break;
                    case "SirdPrivateUniversityBackPay":
                        teacher.SirdPrivateUniversityBackPay();
                        break;
                    case "SirdUniversityOutsideTeacherAndRate_New":
                        teacher.SirdUniversityOutsideTeacherAndRate_New();
                        break;
                }
            }
        }

        public void StatRegularTeacher()
        {
            ReportID = "StatRegularTeacher";
            IStatRegularTeacher IServcie = new StatRegularTeacher();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatRegularTeacherDefinitionCollection DefinitionCollection = new StatRegularTeacherDefinitionCollection();

            var DataService = new StatRegularTeacherService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityRegularTeacher()
        {
            ReportID = "StatUniversityRegularTeacher";
            IStatUniversityRegularTeacher IServcie = new StatUniversityRegularTeacher();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityRegularTeacherDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatPartTimeTeacher()
        {
            ReportID = "StatPartTimeTeacher";
            IStatPartTimeTeacher IServcie = new StatPartTimeTeacher();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatPartTimeTeacherDefinitionCollection DefinitionCollection = new StatPartTimeTeacherDefinitionCollection();

            var DataService = new StatPartTimeTeacherService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityPartTimeTeacher()
        {
            ReportID = "StatUniversityPartTimeTeacher";
            IStatUniversityPartTimeTeacher IServcie = new StatUniversityPartTimeTeacher();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityPartTimeTeacherDefinitionCollection DefinitionCollection = new StatUniversityPartTimeTeacherDefinitionCollection();

            var DataService = new StatUniversityPartTimeTeacherService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatForeignTeacher()
        {
            ReportID = "StatForeignTeacher";
            IStatForeignTeacher IServcie = new StatForeignTeacher();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatForeignTeacherDefinitionCollection DefinitionCollection = new StatForeignTeacherDefinitionCollection();

            var DataService = new StatForeignTeacherService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdRegularTeacherClassHour()
        {
            ReportID = "SirdRegularTeacherClassHour";
            ISirdRegularTeacherClassHour IServcie = new SirdRegularTeacherClassHour();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdRegularTeacherClassHourDefinitionCollection DefinitionCollection = new SirdRegularTeacherClassHourDefinitionCollection();

            var DataService = new SirdRegularTeacherClassHourService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatForeignTeacherUniversity()
        {
            ReportID = "StatForeignTeacherUniversity";
            IStatForeignTeacherUniversity IServcie = new StatForeignTeacherUniversity();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatForeignTeacherUniversityDefinitionCollection DefinitionCollection = new StatForeignTeacherUniversityDefinitionCollection();

            var DataService = new StatForeignTeacherUniversityService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityRegularTeacherClassHour()
        {
            ReportID = "SirdUniversityRegularTeacherClassHour";
            ISirdUniversityRegularTeacherClassHour IServcie = new SirdUniversityRegularTeacherClassHour();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityRegularTeacherClassHourDefinitionCollection DefinitionCollection = new SirdUniversityRegularTeacherClassHourDefinitionCollection();

            var DataService = new SirdUniversityRegularTeacherClassHourService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityTeacherStudentRatio()
        {
            ReportID = "StatUniversityTeacherStudentRatio";
            IStatUniversityTeacherStudentRatio IServcie = new StatUniversityTeacherStudentRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityTeacherStudentRatioDefinitionCollection DefinitionCollection = new StatUniversityTeacherStudentRatioDefinitionCollection();

            var DataService = new StatUniversityTeacherStudentRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void StatUniversityRegularTeacherYearRatio()
        {
            ReportID = "StatUniversityRegularTeacherYearRatio";
            IStatUniversityRegularTeacherYearRatio IServcie = new StatUniversityRegularTeacherYearRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityRegularTeacherYearRatioDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherYearRatioDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherYearRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdEmplotmentCounselor()
        {
            ReportID = "SirdEmplotmentCounselor";
            ISirdEmplotmentCounselor IServcie = new SirdEmplotmentCounselor();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdEmplotmentCounselorDefinitionCollection DefinitionCollection = new SirdEmplotmentCounselorDefinitionCollection();

            var DataService = new SirdEmplotmentCounselorService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdEmplotmentCounselor_New()
        {
            ReportID = "SirdEmplotmentCounselor_New";
            ISirdEmplotmentCounselor_New IServcie = new SirdEmplotmentCounselor_New();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdEmplotmentCounselor_NewDefinitionCollection DefinitionCollection = new SirdEmplotmentCounselor_NewDefinitionCollection();

            var DataService = new SirdEmplotmentCounselor_NewService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityFullTeacherLvUpAndRate()
        {
            ReportID = "SirdUniversityFullTeacherLvUpAndRate";
            ISirdUniversityFullTeacherLvUpAndRate IServcie = new SirdUniversityFullTeacherLvUpAndRate();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityFullTeacherLvUpAndRateDefinitionCollection DefinitionCollection = new SirdUniversityFullTeacherLvUpAndRateDefinitionCollection();

            var DataService = new SirdUniversityFullTeacherLvUpAndRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityOutsideTeacherAndRate()
        {
            ReportID = "SirdUniversityOutsideTeacherAndRate";
            ISirdUniversityOutsideTeacherAndRate IServcie = new SirdUniversityOutsideTeacherAndRate();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityOutsideTeacherAndRateDefinitionCollection DefinitionCollection = new SirdUniversityOutsideTeacherAndRateDefinitionCollection();

            var DataService = new SirdUniversityOutsideTeacherAndRateService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void MoePrivateUniversityInsideRegularTeacherPayAndRate()
        {
            ReportID = "MoePrivateUniversityInsideRegularTeacherPayAndRate";
            IMoePrivateUniversityInsideRegularTeacherPayAndRate IServcie = new MoePrivateUniversityInsideRegularTeacherPayAndRate();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection DefinitionCollection = new MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection();

            var DataService = new MoePrivateUniversityInsideRegularTeacherPayAndRateService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void MoeUniversityOutsideRegularTeacherPayAndRate()
        {
            ReportID = "MoeUniversityOutsideRegularTeacherPayAndRate";
            IMoeUniversityOutsideRegularTeacherPayAndRate IServcie = new MoeUniversityOutsideRegularTeacherPayAndRate();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection DefinitionCollection = new MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection();

            var DataService = new MoeUniversityOutsideRegularTeacherPayAndRateService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityUnqualifiedAcadDirector()
        {
            ReportID = "SirdUniversityUnqualifiedAcadDirector";
            ISirdUniversityUnqualifiedAcadDirector IServcie = new SirdUniversityUnqualifiedAcadDirector();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityUnqualifiedAcadDirectorDefinitionCollection DefinitionCollection = new SirdUniversityUnqualifiedAcadDirectorDefinitionCollection();

            var DataService = new SirdUniversityUnqualifiedAcadDirectorService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        } 
        public void StatUniversityRegularTeacherPreparedByAge()
        {
            ReportID = "StatUniversityRegularTeacherPreparedByAge";
            IStatUniversityRegularTeacherPreparedByAge IServcie = new StatUniversityRegularTeacherPreparedByAge();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityRegularTeacherPreparedByAgeDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherPreparedByAgeDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherPreparedByAgeService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void StatUniversityRegularTeacherPreparedByTotal()
        {
            ReportID = "StatUniversityRegularTeacherPreparedByTotal";
            IStatUniversityRegularTeacherPreparedByTotal IServcie = new StatUniversityRegularTeacherPreparedByTotal();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityRegularTeacherPreparedByTotalDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherPreparedByTotalDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherPreparedByTotalService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void StatUniversityRegularTeacherPreparedByDegree()
        {
            ReportID = "StatUniversityRegularTeacherPreparedByDegree";
            IStatUniversityRegularTeacherPreparedByDegree IServcie = new StatUniversityRegularTeacherPreparedByDegree();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection DefinitionCollection = new StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection();

            var DataService = new StatUniversityRegularTeacherPreparedByDegreeService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void StatUniversityPartTimeTeacherHourlyFee()
        {
            ReportID = "StatUniversityPartTimeTeacherHourlyFee";
            IStatUniversityPartTimeTeacherHourlyFee IServcie = new StatUniversityPartTimeTeacherHourlyFee();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection DefinitionCollection = new StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection();

            var DataService = new StatUniversityPartTimeTeacherHourlyFeeService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityRetirePrivateSchool()
        {
            ReportID = "SirdUniversityRetirePrivateSchool";
            ISirdUniversityRetirePrivateSchool IServcie = new SirdUniversityRetirePrivateSchool();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityRetirePrivateSchoolDefinitionCollection DefinitionCollection = new SirdUniversityRetirePrivateSchoolDefinitionCollection();

            var DataService = new SirdUniversityRetirePrivateSchoolService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityPartTimeTeacherEmploymentSituation()
        {
            ReportID = "SirdUniversityPartTimeTeacherEmploymentSituation";
            ISirdUniversityPartTimeTeacherEmploymentSituation IServcie = new SirdUniversityPartTimeTeacherEmploymentSituation();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection DefinitionCollection = new SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection();

            var DataService = new SirdUniversityPartTimeTeacherEmploymentSituationService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdUniversityPartTimeTeacherNotRehireReasons()
        {
            ReportID = "SirdUniversityPartTimeTeacherNotRehireReasons";
            ISirdUniversityPartTimeTeacherNotRehireReasons IServcie = new SirdUniversityPartTimeTeacherNotRehireReasons();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection DefinitionCollection = new SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection();

            var DataService = new SirdUniversityPartTimeTeacherNotRehireReasonsService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityPaymentOfAcademic()
        {
            ReportID = "SirdUniversityPaymentOfAcademic";
            ISirdUniversityPaymentOfAcademic IServcie = new SirdUniversityPaymentOfAcademic();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityPaymentOfAcademicDefinitionCollection DefinitionCollection = new SirdUniversityPaymentOfAcademicDefinitionCollection();

            var DataService = new SirdUniversityPaymentOfAcademicService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdPrivateUniversityBackPay()
        {
            ReportID = "SirdPrivateUniversityBackPay";
            ISirdPrivateUniversityBackPay IServcie = new SirdPrivateUniversityBackPay();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdPrivateUniversityBackPayDefinitionCollection DefinitionCollection = new SirdPrivateUniversityBackPayDefinitionCollection();

            var DataService = new SirdPrivateUniversityBackPayService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityBasicTeachHours()
        {
            ReportID = "SirdUniversityBasicTeachHours";
            ISirdUniversityBasicTeachHours IServcie = new SirdUniversityBasicTeachHours();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityBasicTeachHoursDefinitionCollection DefinitionCollection = new SirdUniversityBasicTeachHoursDefinitionCollection();

            var DataService = new SirdUniversityBasicTeachHoursService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdActualTeachingMoreThanBasicTeachHours()
        {
            ReportID = "SirdActualTeachingMoreThanBasicTeachHours";
            ISirdActualTeachingMoreThanBasicTeachHours IServcie = new SirdActualTeachingMoreThanBasicTeachHours();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection DefinitionCollection = new SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection();

            var DataService = new SirdActualTeachingMoreThanBasicTeachHoursService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdReduceTeachingHours()
        {
            ReportID = "SirdReduceTeachingHours";
            ISirdReduceTeachingHours IServcie = new SirdReduceTeachingHours();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdReduceTeachingHoursDefinitionCollection DefinitionCollection = new SirdReduceTeachingHoursDefinitionCollection();

            var DataService = new SirdReduceTeachingHoursService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdUniversityReduceTeachingHours()
        {
            ReportID = "SirdUniversityReduceTeachingHours";
            ISirdUniversityReduceTeachingHours IServcie = new SirdUniversityReduceTeachingHours();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityReduceTeachingHoursDefinitionCollection DefinitionCollection = new SirdUniversityReduceTeachingHoursDefinitionCollection();

            var DataService = new SirdUniversityReduceTeachingHoursService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdUniversityActualTeachingMoreThanBasicTeachHours()
        {
            ReportID = "SirdUniversityActualTeachingMoreThanBasicTeachHours";
            ISirdUniversityActualTeachingMoreThanBasicTeachHours IServcie = new SirdUniversityActualTeachingMoreThanBasicTeachHours();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection DefinitionCollection = new SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection();

            var DataService = new SirdUniversityActualTeachingMoreThanBasicTeachHoursService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
        public void SirdUniversityOutsideTeacherAndRate_New()
        {
            ReportID = "SirdUniversityOutsideTeacherAndRate_New";
            ISirdUniversityOutsideTeacherAndRate_New IServcie = new SirdUniversityOutsideTeacherAndRate_New();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection DefinitionCollection = new SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection();

            var DataService = new SirdUniversityOutsideTeacherAndRate_NewService(IServcie, reportDisplayFormService, DefinitionCollection);
            MoneyUnit = DataService.MoneyUnit;
            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
    }
}
