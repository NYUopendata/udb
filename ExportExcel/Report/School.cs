using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Service.Interface;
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
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }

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
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_DESC).FirstOrDefault();
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName);
            SheetColumn = export.ExportSheetColumn(true);
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
        }

        public List<string> ReportList()
        {
            var reportList = new List<string>{
            "SirdTuitionTollCollege",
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
            };
            return reportList;
        }

        public void SirdTuitionTollCollege()
        {
            ReportID = "SirdTuitionTollCollege";
            ISirdTuitionTollCollege IServcie = new SirdTuitionTollCollege();
            SirdTuitionTollCollegeDefinitionCollection DefinitionCollection = new SirdTuitionTollCollegeDefinitionCollection();

            var DataService = new SirdTuitionTollCollegeService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdRequiredElectiveSubjectEarn()
        {
            ReportID = "SirdRequiredElectiveSubjectEarn";
            ISirdRequiredElectiveSubjectEarn IServcie = new SirdRequiredElectiveSubjectEarn();
            SirdRequiredElectiveSubjectEarnDefinitionCollection DefinitionCollection = new SirdRequiredElectiveSubjectEarnDefinitionCollection();

            var DataService = new SirdRequiredElectiveSubjectEarnService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdGraduateEarn()
        {
            ReportID = "SirdGraduateEarn";
            ISirdGraduateEarn IServcie = new SirdGraduateEarn();
            SirdGraduateEarnDefinitionCollection DefinitionCollection = new SirdGraduateEarnDefinitionCollection();

            var DataService = new SirdGraduateEarnService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void StatLibary()
        {
            ReportID = "StatLibary";
            IStatLibary IServcie = new StatLibary();
            StatLibaryDefinitionCollection DefinitionCollection = new StatLibaryDefinitionCollection();

            var DataService = new StatLibaryService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void StatLibaryBookInforMationFunding()
        {
            ReportID = "StatLibaryBookInforMationFunding";
            IStatLibaryBookInforMationFunding IServcie = new StatLibaryBookInforMationFunding();
            StatLibaryBookInforMationFundingDefinitionCollection DefinitionCollection = new StatLibaryBookInforMationFundingDefinitionCollection();

            var DataService = new StatLibaryBookInforMationFundingService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void StatSchoolBuildingsAndArea()
        {
            ReportID = "StatSchoolBuildingsAndArea";
            IStatSchoolBuildingsAndArea IServcie = new StatSchoolBuildingsAndArea();
            StatSchoolBuildingsAndAreaDefinitionCollection DefinitionCollection = new StatSchoolBuildingsAndAreaDefinitionCollection();

            var DataService = new StatSchoolBuildingsAndAreaService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void StatStudentDormitory()
        {
            ReportID = "StatStudentDormitory";
            IStatStudentDormitory IServcie = new StatStudentDormitory();
            StatStudentDormitoryDefinitionCollection DefinitionCollection = new StatStudentDormitoryDefinitionCollection();

            var DataService = new StatStudentDormitoryService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void StatAccommodationStatus()
        {
            ReportID = "StatAccommodationStatus";
            IStatAccommodationStatus IServcie = new StatAccommodationStatus();
            StatAccommodationStatusDefinitionCollection DefinitionCollection = new StatAccommodationStatusDefinitionCollection();

            var DataService = new StatAccommodationStatusService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdAssistancesForStudent()
        {
            ReportID = "SirdAssistancesForStudent";
            ISirdAssistancesForStudent IServcie = new SirdAssistancesForStudent();
            SirdAssistancesForStudentDefinitionCollection DefinitionCollection = new SirdAssistancesForStudentDefinitionCollection();

            var DataService = new SirdAssistancesForStudentService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdAssistancesForStudentResource()
        {
            ReportID = "SirdAssistancesForStudentResource";
            ISirdAssistancesForStudentResource IServcie = new SirdAssistancesForStudentResource();
            SirdAssistancesForStudentResourceDefinitionCollection DefinitionCollection = new SirdAssistancesForStudentResourceDefinitionCollection();

            var DataService = new SirdAssistancesForStudentResourceService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void MoeTuitionsFeesWavier()
        {
            ReportID = "MoeTuitionsFeesWavier";
            IMoeTuitionsFeesWavier IServcie = new MoeTuitionsFeesWavier();
            MoeTuitionsFeesWavierDefinitionCollection DefinitionCollection = new MoeTuitionsFeesWavierDefinitionCollection();

            var DataService = new MoeTuitionsFeesWavierService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdSchoolFeesChargesStandards()
        {
            ReportID = "SirdSchoolFeesChargesStandards";
            ISirdSchoolFeesChargesStandards IServcie = new SirdSchoolFeesChargesStandards();
            SirdSchoolFeesChargesStandardsDefinitionCollection DefinitionCollection = new SirdSchoolFeesChargesStandardsDefinitionCollection();

            var DataService = new SirdSchoolFeesChargesStandardsService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = Convert.ToInt32(FilterData.Max(x => x.YEAR));
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdCoursesAndRatio()
        {
            ReportID = "SirdCoursesAndRatio";
            ISirdCoursesAndRatio IServcie = new SirdCoursesAndRatio();
            SirdCoursesAndRatioDefinitionCollection DefinitionCollection = new SirdCoursesAndRatioDefinitionCollection();

            var DataService = new SirdCoursesAndRatioService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdDirectorAndSupervisorList()
        {
            ReportID = "SirdDirectorAndSupervisorList";
            ISirdDirectorAndSupervisorList IServcie = new SirdDirectorAndSupervisorList();
            SirdDirectorAndSupervisorListDefinitionCollection DefinitionCollection = new SirdDirectorAndSupervisorListDefinitionCollection();

            var DataService = new SirdDirectorAndSupervisorListService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = Convert.ToInt32(FilterData.Max(x => x.YEAR));
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdIRWebsiteList()
        {
            ReportID = "SirdIRWebsiteList";
            ISirdIRWebsiteList IServcie = new SirdIRWebsiteList();
            SirdIRWebsiteListDefinitionCollection DefinitionCollection = new SirdIRWebsiteListDefinitionCollection();

            var DataService = new SirdIRWebsiteListService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }

        public void SirdSchoolEstablishForeighnLanguageTeaching()
        {
            ReportID = "SirdSchoolEstablishForeighnLanguageTeaching";
            ISirdSchoolEstablishForeighnLanguageTeaching IServcie = new SirdSchoolEstablishForeighnLanguageTeaching();
            SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection DefinitionCollection = new SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection();

            var DataService = new SirdSchoolEstablishForeighnLanguageTeachingService(IServcie, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);

            if (isExportAll)
            {
                Thread thread = new Thread(() => ExportFile = GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
                thread.Start();
            }

            else
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit) && x.YEAR.Equals(CurrentYear));
                Thread thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
                thread.Start();
            }
        }


    }
}
