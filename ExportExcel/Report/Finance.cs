using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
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
    public  class Finance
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

        public Finance(bool _isExportAll)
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
      
        public void AccountingCashFlowsStatement()
        {
            ReportID = "AccountingCashFlowsStatement";
            IAccountingCashFlowsStatement IServcie = new AccountingCashFlowsStatement();
            AccountingCashFlowsStatementDefinitionCollection DefinitionCollection = new AccountingCashFlowsStatementDefinitionCollection();

            var DataService = new AccountingCashFlowsStatementService(IServcie, DefinitionCollection);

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

        public void AccountingTuitionsFeesIncome()
        {
            ReportID = "AccountingTuitionsFeesIncome";
            IAccountingTuitionsFeesIncome IServcie = new AccountingTuitionsFeesIncome();
            AccountingTuitionsFeesIncomeDefinitionCollection DefinitionCollection = new AccountingTuitionsFeesIncomeDefinitionCollection();

            var DataService = new AccountingTuitionsFeesIncomeService(IServcie, DefinitionCollection);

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

        public void AccountingBalanceSheet()
        {
            ReportID = "AccountingBalanceSheet";
            IAccountingBalanceSheet IServcie = new AccountingBalanceSheet();
            AccountingBalanceSheetDefinitionCollection DefinitionCollection = new AccountingBalanceSheetDefinitionCollection();

            var DataService = new AccountingBalanceSheetService(IServcie, DefinitionCollection);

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

        public void AccountingFinanceUrl()
        {
            ReportID = "AccountingFinanceUrl";
            IAccountingFinanceUrl IServcie = new AccountingFinanceUrl();
            AccountingFinanceUrlDefinitionCollection DefinitionCollection = new AccountingFinanceUrlDefinitionCollection();

            var DataService = new AccountingFinanceUrlService(IServcie, DefinitionCollection);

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

        public void AccountingPublicFinanceRatio()
        {
            ReportID = "AccountingPublicFinanceRatio";
            IAccountingPublicFinanceRatio IServcie = new AccountingPublicFinanceRatio();
            AccountingPublicFinanceRatioDefinitionCollection DefinitionCollection = new AccountingPublicFinanceRatioDefinitionCollection();

            var DataService = new AccountingPublicFinanceRatioService(IServcie, DefinitionCollection);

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

        public void AccountingPublicFinancialStatusFollowUp()
        {
            ReportID = "AccountingPublicFinancialStatusFollowUp";
            IAccountingPublicFinancialStatusFollowUp IServcie = new AccountingPublicFinancialStatusFollowUp();
            AccountingPublicFinancialStatusFollowUpDefinitionCollection DefinitionCollection = new AccountingPublicFinancialStatusFollowUpDefinitionCollection();

            var DataService = new AccountingPublicFinancialStatusFollowUpService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateCashFlowsStatement()
        {
            ReportID = "AccountingPrivateCashFlowsStatement";
            IAccountingCashFlowsStatement IServcie = new AccountingCashFlowsStatement();
            AccountingPrivateCashFlowsStatementDefinitionCollection DefinitionCollection = new AccountingPrivateCashFlowsStatementDefinitionCollection();

            var DataService = new AccountingPrivateCashFlowsStatementService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateTuitionsFeesIncome()
        {
            ReportID = "AccountingPrivateTuitionsFeesIncome";
            IAccountingTuitionsFeesIncome IServcie = new AccountingTuitionsFeesIncome();
            AccountingPrivateTuitionsFeesIncomeDefinitionCollection DefinitionCollection = new AccountingPrivateTuitionsFeesIncomeDefinitionCollection();

            var DataService = new AccountingPrivateTuitionsFeesIncomeService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateBalanceSheet()
        {
            ReportID = "AccountingPrivateBalanceSheet";
            IAccountingBalanceSheet IServcie = new AccountingBalanceSheet();
            AccountingPrivateBalanceSheetDefinitionCollection DefinitionCollection = new AccountingPrivateBalanceSheetDefinitionCollection();

            var DataService = new AccountingPrivateBalanceSheetService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateFinanceUrl()
        {
            ReportID = "AccountingPrivateFinanceUrl";
            IAccountingFinanceUrl IServcie = new AccountingFinanceUrl();
            AccountingPrivateFinanceUrlDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceUrlDefinitionCollection(IServcie);

            var DataService = new AccountingPrivateFinanceUrlService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateFinanceRatio()
        {
            ReportID = "AccountingPrivateFinanceRatio";
            IAccountingPrivateFinanceRatio IServcie = new AccountingPrivateFinanceRatio();
            AccountingPrivateFinanceRatioDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceRatioDefinitionCollection();

            var DataService = new AccountingPrivateFinanceRatioService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateIncome()
        {
            ReportID = "AccountingPrivateIncome";
            IAccountingPrivateIncome IServcie = new AccountingPrivateIncome();
            AccountingPrivateIncomeDefinitionCollection DefinitionCollection = new AccountingPrivateIncomeDefinitionCollection();

            var DataService = new AccountingPrivateIncomeService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateCurrentExpenditure()
        {
            ReportID = "AccountingPrivateCurrentExpenditure";
            IAccountingPrivateCurrentExpenditure IServcie = new AccountingPrivateCurrentExpenditure();
            AccountingPrivateCurrentExpenditureDefinitionCollection DefinitionCollection = new AccountingPrivateCurrentExpenditureDefinitionCollection();

            var DataService = new AccountingPrivateCurrentExpenditureService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateCapitalExpenditures()
        {
            ReportID = "AccountingPrivateCapitalExpenditures";
            IAccountingPrivateCapitalExpenditures IServcie = new AccountingPrivateCapitalExpenditures();
            AccountingPrivateCapitalExpendituresDefinitionCollection DefinitionCollection = new AccountingPrivateCapitalExpendituresDefinitionCollection();

            var DataService = new AccountingPrivateCapitalExpendituresService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateFinancialStatusFollowUp()
        {
            ReportID = "AccountingPrivateFinancialStatusFollowUp";
            IAccountingPrivateFinancialStatusFollowUp IServcie = new AccountingPrivateFinancialStatusFollowUp();
            AccountingPrivateFinancialStatusFollowUpDefinitionCollection DefinitionCollection = new AccountingPrivateFinancialStatusFollowUpDefinitionCollection();

            var DataService = new AccountingPrivateFinancialStatusFollowUpService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateBalanceOfPayments()
        {
            ReportID = "AccountingPrivateBalanceOfPayments";
            IAccountingPrivateBalanceOfPayments IServcie = new AccountingPrivateBalanceOfPayments();
            AccountingPrivateBalanceOfPaymentsDefinitionCollection DefinitionCollection = new AccountingPrivateBalanceOfPaymentsDefinitionCollection();

            var DataService = new AccountingPrivateBalanceOfPaymentsService(IServcie, DefinitionCollection);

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

        public void AccountingPrivateFinanceRatioAndMonitoringIndicator()
        {
            ReportID = "AccountingPrivateFinanceRatioAndMonitoringIndicator";
            IAccountingPrivateFinanceRatioAndMonitoringIndicator IServcie = new AccountingPrivateFinanceRatioAndMonitoringIndicator();
            AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection();

            var DataService = new AccountingPrivateFinanceRatioAndMonitoringIndicatorService(IServcie, DefinitionCollection);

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
