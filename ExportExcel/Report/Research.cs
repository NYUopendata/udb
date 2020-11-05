using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.OpenData;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using IP_Web.Domain.Service.Interface;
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
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }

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
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_DESC).FirstOrDefault();
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
        }

        public void ListExport(List<string> ReportList, bool isAll)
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
                }
            }
        }

        public void SirdIndustryCooperativeResearchProjectRatio()
        {
            ReportID = "SirdIndustryCooperativeResearchProjectRatio";
            ISirdIndustryCooperativeResearchProjectRatio IServcie = new SirdIndustryCooperativeResearchProjectRatio();
            SirdIndustryCooperativeResearchProjectRatioDefinitionCollection DefinitionCollection = new SirdIndustryCooperativeResearchProjectRatioDefinitionCollection();

            var DataService = new SirdIndustryCooperativeResearchProjectRatioService(IServcie, DefinitionCollection);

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
        
        public void SirdIndustryCooperativeResearchProject()
        {
            ReportID = "SirdIndustryCooperativeResearchProject";
            ISirdIndustryCooperativeResearchProject IServcie = new SirdIndustryCooperativeResearchProject();
            SirdIndustryCooperativeResearchProjectDefinitionCollection DefinitionCollection = new SirdIndustryCooperativeResearchProjectDefinitionCollection();

            var DataService = new SirdIndustryCooperativeResearchProjectService(IServcie, DefinitionCollection);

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

        public void SirdPatentAndAuthorizedCountRatio()
        {
            ReportID = "SirdPatentAndAuthorizedCountRatio";
            ISirdPatentAndAuthorizedCountRatio IServcie = new SirdPatentAndAuthorizedCountRatio();
            SirdPatentAndAuthorizedCountRatioDefinitionCollection DefinitionCollection = new SirdPatentAndAuthorizedCountRatioDefinitionCollection();

            var DataService = new SirdPatentAndAuthorizedCountRatioService(IServcie, DefinitionCollection);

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

        public void SirdIntellectualPropertyUse()
        {
            ReportID = "SirdIntellectualPropertyUse";
            ISirdIntellectualPropertyUse IServcie = new SirdIntellectualPropertyUse();
            SirdIntellectualPropertyUseDefinitionCollection DefinitionCollection = new SirdIntellectualPropertyUseDefinitionCollection();

            var DataService = new SirdIntellectualPropertyUseService(IServcie, DefinitionCollection);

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
        public void SirdRegularTeacherSurveyProjectFunds()
        {
            ReportID = "SirdRegularTeacherSurveyProjectFunds";
            ISirdRegularTeacherSurveyProjectFunds IServcie = new SirdRegularTeacherSurveyProjectFunds();
            SirdRegularTeacherSurveyProjectFundsDefinitionCollection DefinitionCollection = new SirdRegularTeacherSurveyProjectFundsDefinitionCollection();

            var DataService = new SirdRegularTeacherSurveyProjectFundsService(IServcie, DefinitionCollection);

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
