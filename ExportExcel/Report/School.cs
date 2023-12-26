using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ExportExcel.Report
{
    public class School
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
        public string unitkey { get; set; }
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }
        private string MoneyUnit { get; set; } = "";
        private string FileType { get; set; } = "xlsx";

        public School(bool _isExportAll)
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
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
            MoneyUnit = _reportService.MoneyUnit;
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
            var school = new School(isAll);
            school.unit = unit;
            school.unitkey = unitkey;
            school.folder = folder;
            foreach (var report in ReportList)
            {
                //writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "SirdTuitionTollCollege":
                        school.SirdTuitionTollCollege();
                        break;
                    case "SirdTuitionTollCollege_New":
                        school.SirdTuitionTollCollege_New();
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
                    case "SirdMemberOfTheBoardRelativesByBlood":
                        school.SirdMemberOfTheBoardRelativesByBlood();
                        break;
                    case "SirdRegularAdjunctTeacherRatio":
                        school.SirdRegularAdjunctTeacherRatio();
                        break;

                }
            }
        }


        public List<string> ReportList()
        {
            var reportList = new List<string>{
            "SirdTuitionTollCollege",
            "SirdTuitionTollCollege_New",
            "SirdRequiredElectiveSubjectEarn",
            "SirdGraduateEarn",
            "StatLibary",
            "StatLibaryBookInforMationFunding",
            "StatSchoolBuildingsAndArea",
            "StatStudentDormitory",
            "StatAccommodationStatus",
            "SirdAssistancesForStudent",
            "SirdAssistancesForStudentResource",
            "MoeTuitionsFeesWavier",
            "SirdSchoolFeesChargesStandards",
            "SirdCoursesAndRatio",
            "SirdDirectorAndSupervisorList",
            "SirdIRWebsiteList",
            "SirdRegularAdjunctTeacherRatio"
            };
            return reportList;
        }

    
        public void SirdTuitionTollCollege()
        {
            ReportID = "SirdTuitionTollCollege";
            ISirdTuitionTollCollege IServcie = new SirdTuitionTollCollege();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdTuitionTollCollegeDefinitionCollection DefinitionCollection = new SirdTuitionTollCollegeDefinitionCollection();

            var DataService = new SirdTuitionTollCollegeService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdTuitionTollCollege_New()
        {
            ReportID = "SirdTuitionTollCollege_New";
            ISirdTuitionTollCollege_New IServcie = new SirdTuitionTollCollege_New();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdTuitionTollCollege_NewDefinitionCollection DefinitionCollection = new SirdTuitionTollCollege_NewDefinitionCollection();

            var DataService = new SirdTuitionTollCollege_NewService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdRequiredElectiveSubjectEarn()
        {
            ReportID = "SirdRequiredElectiveSubjectEarn";
            ISirdRequiredElectiveSubjectEarn IServcie = new SirdRequiredElectiveSubjectEarn();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdRequiredElectiveSubjectEarnDefinitionCollection DefinitionCollection = new SirdRequiredElectiveSubjectEarnDefinitionCollection();

            var DataService = new SirdRequiredElectiveSubjectEarnService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdGraduateEarn()
        {
            ReportID = "SirdGraduateEarn";
            ISirdGraduateEarn IServcie = new SirdGraduateEarn();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdGraduateEarnDefinitionCollection DefinitionCollection = new SirdGraduateEarnDefinitionCollection();

            var DataService = new SirdGraduateEarnService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void StatLibary()
        {
            ReportID = "StatLibary";
            IStatLibary IServcie = new StatLibary();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatLibaryDefinitionCollection DefinitionCollection = new StatLibaryDefinitionCollection();

            var DataService = new StatLibaryService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void StatLibaryBookInforMationFunding()
        {
            ReportID = "StatLibaryBookInforMationFunding";
            IStatLibaryBookInforMationFunding IServcie = new StatLibaryBookInforMationFunding();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatLibaryBookInforMationFundingDefinitionCollection DefinitionCollection = new StatLibaryBookInforMationFundingDefinitionCollection();

            var DataService = new StatLibaryBookInforMationFundingService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void StatSchoolBuildingsAndArea()
        {
            ReportID = "StatSchoolBuildingsAndArea";
            IStatSchoolBuildingsAndArea IServcie = new StatSchoolBuildingsAndArea();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatSchoolBuildingsAndAreaDefinitionCollection DefinitionCollection = new StatSchoolBuildingsAndAreaDefinitionCollection();

            var DataService = new StatSchoolBuildingsAndAreaService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void StatStudentDormitory()
        {
            ReportID = "StatStudentDormitory";
            IStatStudentDormitory IServcie = new StatStudentDormitory();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatStudentDormitoryDefinitionCollection DefinitionCollection = new StatStudentDormitoryDefinitionCollection();

            var DataService = new StatStudentDormitoryService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void StatAccommodationStatus()
        {
            ReportID = "StatAccommodationStatus";
            IStatAccommodationStatus IServcie = new StatAccommodationStatus();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            StatAccommodationStatusDefinitionCollection DefinitionCollection = new StatAccommodationStatusDefinitionCollection();

            var DataService = new StatAccommodationStatusService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdAssistancesForStudent()
        {
            ReportID = "SirdAssistancesForStudent";
            ISirdAssistancesForStudent IServcie = new SirdAssistancesForStudent();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdAssistancesForStudentDefinitionCollection DefinitionCollection = new SirdAssistancesForStudentDefinitionCollection();

            var DataService = new SirdAssistancesForStudentService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdAssistancesForStudentResource()
        {
            ReportID = "SirdAssistancesForStudentResource";
            ISirdAssistancesForStudentResource IServcie = new SirdAssistancesForStudentResource();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdAssistancesForStudentResourceDefinitionCollection DefinitionCollection = new SirdAssistancesForStudentResourceDefinitionCollection();

            var DataService = new SirdAssistancesForStudentResourceService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void MoeTuitionsFeesWavier()
        {
            ReportID = "MoeTuitionsFeesWavier";
            IMoeTuitionsFeesWavier IServcie = new MoeTuitionsFeesWavier();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            MoeTuitionsFeesWavierDefinitionCollection DefinitionCollection = new MoeTuitionsFeesWavierDefinitionCollection();

            var DataService = new MoeTuitionsFeesWavierService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdSchoolFeesChargesStandards()
        {
            ReportID = "SirdSchoolFeesChargesStandards";
            ISirdSchoolFeesChargesStandards IServcie = new SirdSchoolFeesChargesStandards();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdSchoolFeesChargesStandardsDefinitionCollection DefinitionCollection = new SirdSchoolFeesChargesStandardsDefinitionCollection();

            var DataService = new SirdSchoolFeesChargesStandardsService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => Convert.ToInt32(x.YEAR));
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdCoursesAndRatio()
        {
            ReportID = "SirdCoursesAndRatio";
            ISirdCoursesAndRatio IServcie = new SirdCoursesAndRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdCoursesAndRatioDefinitionCollection DefinitionCollection = new SirdCoursesAndRatioDefinitionCollection();

            var DataService = new SirdCoursesAndRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdDirectorAndSupervisorList()
        {
            ReportID = "SirdDirectorAndSupervisorList";
            ISirdDirectorAndSupervisorList IServcie = new SirdDirectorAndSupervisorList();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdDirectorAndSupervisorListDefinitionCollection DefinitionCollection = new SirdDirectorAndSupervisorListDefinitionCollection();

            var DataService = new SirdDirectorAndSupervisorListService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max( x =>Convert.ToInt32(x.YEAR));
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) );
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void SirdIRWebsiteList()
        {
            ReportID = "SirdIRWebsiteList";
            ISirdIRWebsiteList IServcie = new SirdIRWebsiteList();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdIRWebsiteListDefinitionCollection DefinitionCollection = new SirdIRWebsiteListDefinitionCollection();

            var DataService = new SirdIRWebsiteListService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdSchoolEstablishForeighnLanguageTeaching()
        {
            ReportID = "SirdSchoolEstablishForeighnLanguageTeaching";
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            ISirdSchoolEstablishForeighnLanguageTeaching IServcie = new SirdSchoolEstablishForeighnLanguageTeaching();
            SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection DefinitionCollection = new SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection();

            var DataService = new SirdSchoolEstablishForeighnLanguageTeachingService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdMemberOfTheBoardRelativesByBlood()
        {
            ReportID = "SirdMemberOfTheBoardRelativesByBlood";
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            ISirdMemberOfTheBoardRelativesByBlood IServcie = new SirdMemberOfTheBoardRelativesByBlood();
            SirdMemberOfTheBoardRelativesByBloodDefinitionCollection DefinitionCollection = new SirdMemberOfTheBoardRelativesByBloodDefinitionCollection();

            var DataService = new SirdMemberOfTheBoardRelativesByBloodService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdRegularAdjunctTeacherRatio()
        {
            ReportID = "SirdRegularAdjunctTeacherRatio";
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            ISirdRegularAdjunctTeacherRatio IServcie = new SirdRegularAdjunctTeacherRatio();
            SirdRegularAdjunctTeacherRatioDefinitionCollection DefinitionCollection = new SirdRegularAdjunctTeacherRatioDefinitionCollection();

            var DataService = new SirdRegularAdjunctTeacherRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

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
