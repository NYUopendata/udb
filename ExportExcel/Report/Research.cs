using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.OpenData;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using IP_Web.Domain.Service.Interface;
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
    public class Research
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

        public Research(bool _isExportAll)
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
            var research = new Research(isAll);
            research.unit = unit;
            research.unitkey = unitkey;
            research.folder = folder;
            foreach (var report in ReportList)
            {
                //writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "SirdIndustryCooperativeResearchProjectRatio":
                        research.SirdIndustryCooperativeResearchProjectRatio();
                        break;
                    case "SirdIndustryCooperativeResearchProject":
                        research.SirdIndustryCooperativeResearchProject();
                        break;
                    case "SirdPatentAndAuthorizedCountRatio":
                        research.SirdPatentAndAuthorizedCountRatio();
                        break;
                    case "SirdIntellectualPropertyUse":
                        research.SirdIntellectualPropertyUse();
                        break;
                    case "SirdRegularTeacherSurveyProjectFunds":
                        research.SirdRegularTeacherSurveyProjectFunds();
                        break;
                    case "SirdSpinOutAndCooperativeEmployees":
                        research.SirdSpinOutAndCooperativeEmployees();
                        break;
                    case "SirdDerivatives":
                        research.SirdDerivatives();
                        break;
                }
            }
        }

        public void SirdIndustryCooperativeResearchProjectRatio()
        {
            ReportID = "SirdIndustryCooperativeResearchProjectRatio";
            ISirdIndustryCooperativeResearchProjectRatio IServcie = new SirdIndustryCooperativeResearchProjectRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdIndustryCooperativeResearchProjectRatioDefinitionCollection DefinitionCollection = new SirdIndustryCooperativeResearchProjectRatioDefinitionCollection();

            var DataService = new SirdIndustryCooperativeResearchProjectRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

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
        
        public void SirdIndustryCooperativeResearchProject()
        {
            ReportID = "SirdIndustryCooperativeResearchProject";
            ISirdIndustryCooperativeResearchProject IServcie = new SirdIndustryCooperativeResearchProject();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdIndustryCooperativeResearchProjectDefinitionCollection DefinitionCollection = new SirdIndustryCooperativeResearchProjectDefinitionCollection();

            var DataService = new SirdIndustryCooperativeResearchProjectService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdPatentAndAuthorizedCountRatio()
        {
            ReportID = "SirdPatentAndAuthorizedCountRatio";
            ISirdPatentAndAuthorizedCountRatio IServcie = new SirdPatentAndAuthorizedCountRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdPatentAndAuthorizedCountRatioDefinitionCollection DefinitionCollection = new SirdPatentAndAuthorizedCountRatioDefinitionCollection();

            var DataService = new SirdPatentAndAuthorizedCountRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdIntellectualPropertyUse()
        {
            ReportID = "SirdIntellectualPropertyUse";
            ISirdIntellectualPropertyUse IServcie = new SirdIntellectualPropertyUse();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdIntellectualPropertyUseDefinitionCollection DefinitionCollection = new SirdIntellectualPropertyUseDefinitionCollection();

            var DataService = new SirdIntellectualPropertyUseService(IServcie, reportDisplayFormService, DefinitionCollection);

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
        public void SirdRegularTeacherSurveyProjectFunds()
        {
            ReportID = "SirdRegularTeacherSurveyProjectFunds";
            ISirdRegularTeacherSurveyProjectFunds IServcie = new SirdRegularTeacherSurveyProjectFunds();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdRegularTeacherSurveyProjectFundsDefinitionCollection DefinitionCollection = new SirdRegularTeacherSurveyProjectFundsDefinitionCollection();

            var DataService = new SirdRegularTeacherSurveyProjectFundsService(IServcie, reportDisplayFormService, DefinitionCollection);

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

        public void SirdSpinOutAndCooperativeEmployees()
        {
            ReportID = "SirdSpinOutAndCooperativeEmployees";
            ISirdSpinOutAndCooperativeEmployees IServcie = new SirdSpinOutAndCooperativeEmployees();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdSpinOutAndCooperativeEmployeesDefinitionCollection DefinitionCollection = new SirdSpinOutAndCooperativeEmployeesDefinitionCollection();

            var DataService = new SirdSpinOutAndCooperativeEmployeesService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit).Where(x => x.category.Equals(2));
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
        public void SirdDerivatives()
        {
            ReportID = "SirdDerivatives";
            ISirdDerivatives IServcie = new SirdDerivatives();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            SirdDerivativesDefinitionCollection DefinitionCollection = new SirdDerivativesDefinitionCollection();

            var DataService = new SirdDerivativesService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit).Where(x=>x.category.Equals(1));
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
    }
}
