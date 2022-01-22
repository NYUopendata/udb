using ExportExcel.ExcelObject;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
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
        public string unitkey { get; set; }
        private string TableName { get; set; }
        private string ReportName { get; set; }
        private string ReportID { get; set; }
        private bool isExportAll { get; set; }
        private string DataStatus { get; set; }
        private bool IsAudit { get; set; }
        private string MoneyUnit { get; set; } = "";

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
            TableName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
            MoneyUnit = _reportService.MoneyUnit;
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
        }
        public async void DataExportToExcel<T>(IEnumerable<T> FilterData, bool isExportAll)
        {
            Thread thread;
            if (isExportAll)
                thread = new Thread(() => GemboxeExportExcel.EntityToExcel_IPService(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "AllReports", MoneyUnit));
            //thread = new Thread(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
            else
                thread = new Thread(() => GemboxeExportExcel.EntityToExcel_IPService(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder, MoneyUnit));
            Config.ProcessingThread(thread);
            //if (isExportAll)
            //    await Task.Run(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, "ALL"));
            //else
            //    await Task.Run(() => GemboxeExportExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, TableName, StatisticalDefinition, folder));
        }

        public void ListExport(List<string> ReportList, bool isAll)
        {
            var finance = new Finance(isAll);
            finance.unit = unit;
            finance.unitkey = unitkey;
            finance.folder = folder;
            foreach (var report in ReportList)
            {
                writeLog.Log($"{report} Start Export...", path);
                switch (report)
                {
                    case "AccountingCashFlowsStatement":
                        finance.AccountingCashFlowsStatement();
                        break;
                    case "AccountingTuitionsFeesIncome":
                        finance.AccountingTuitionsFeesIncome();
                        break;
                    case "AccountingBalanceSheet":
                        finance.AccountingBalanceSheet();
                        break;
                    case "AccountingFinanceUrl":
                        finance.AccountingFinanceUrl();
                        break;
                    case "AccountingPublicFinanceRatio":
                        finance.AccountingPublicFinanceRatio();
                        break;
                    case "AccountingPublicFinancialStatusFollowUp":
                        finance.AccountingPublicFinancialStatusFollowUp();
                        break;
                    case "AccountingPrivateCashFlowsStatement":
                        finance.AccountingPrivateCashFlowsStatement();
                        break;
                    case "AccountingPrivateTuitionsFeesIncome":
                        finance.AccountingPrivateTuitionsFeesIncome();
                        break;
                    case "AccountingPrivateBalanceSheet":
                        finance.AccountingPrivateBalanceSheet();
                        break;
                    case "AccountingPrivateFinanceUrl":
                        finance.AccountingPrivateFinanceUrl();
                        break;
                    case "AccountingPrivateFinanceRatio":
                        finance.AccountingPrivateFinanceRatio();
                        break;
                    case "AccountingPrivateIncome":
                        finance.AccountingPrivateIncome();
                        break;
                    case "AccountingPrivateCurrentExpenditure":
                        finance.AccountingPrivateCurrentExpenditure();
                        break;
                    case "AccountingPrivateCapitalExpenditures":
                        finance.AccountingPrivateCapitalExpenditures();
                        break;
                    case "AccountingPrivateFinancialStatusFollowUp":
                        finance.AccountingPrivateFinancialStatusFollowUp();
                        break;
                    case "AccountingPrivateBalanceOfPayments":
                        finance.AccountingPrivateBalanceOfPayments();
                        break;
                    case "AccountingPrivateFinanceRatioAndMonitoringIndicator":
                        finance.AccountingPrivateFinanceRatioAndMonitoringIndicator();
                        break;

                }
            }
        }


        public void AccountingCashFlowsStatement()
        {
            ReportID = "AccountingCashFlowsStatement";
            IAccountingCashFlowsStatement IServcie = new AccountingCashFlowsStatement();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingCashFlowsStatementDefinitionCollection DefinitionCollection = new AccountingCashFlowsStatementDefinitionCollection();

            var DataService = new AccountingCashFlowsStatementService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingTuitionsFeesIncome()
        {
            ReportID = "AccountingTuitionsFeesIncome";
            IAccountingTuitionsFeesIncome IServcie = new AccountingTuitionsFeesIncome();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingTuitionsFeesIncomeDefinitionCollection DefinitionCollection = new AccountingTuitionsFeesIncomeDefinitionCollection();

            var DataService = new AccountingTuitionsFeesIncomeService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }               

        public void AccountingBalanceSheet()
        {
            ReportID = "AccountingBalanceSheet";
            IAccountingBalanceSheet IServcie = new AccountingBalanceSheet();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingBalanceSheetDefinitionCollection DefinitionCollection = new AccountingBalanceSheetDefinitionCollection();

            var DataService = new AccountingBalanceSheetService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingFinanceUrl()
        {
            ReportID = "AccountingFinanceUrl";
            IAccountingFinanceUrl IServcie = new AccountingFinanceUrl();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingFinanceUrlDefinitionCollection DefinitionCollection = new AccountingFinanceUrlDefinitionCollection();

            var DataService = new AccountingFinanceUrlService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPublicFinanceRatio()
        {
            ReportID = "AccountingPublicFinanceRatio";
            IAccountingPublicFinanceRatio IServcie = new AccountingPublicFinanceRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPublicFinanceRatioDefinitionCollection DefinitionCollection = new AccountingPublicFinanceRatioDefinitionCollection();

            var DataService = new AccountingPublicFinanceRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPublicFinancialStatusFollowUp()
        {
            ReportID = "AccountingPublicFinancialStatusFollowUp";
            IAccountingPublicFinancialStatusFollowUp IServcie = new AccountingPublicFinancialStatusFollowUp();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPublicFinancialStatusFollowUpDefinitionCollection DefinitionCollection = new AccountingPublicFinancialStatusFollowUpDefinitionCollection();

            var DataService = new AccountingPublicFinancialStatusFollowUpService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateCashFlowsStatement()
        {
            ReportID = "AccountingPrivateCashFlowsStatement";
            IAccountingCashFlowsStatement IServcie = new AccountingCashFlowsStatement();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateCashFlowsStatementDefinitionCollection DefinitionCollection = new AccountingPrivateCashFlowsStatementDefinitionCollection();

            var DataService = new AccountingPrivateCashFlowsStatementService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateTuitionsFeesIncome()
        {
            ReportID = "AccountingPrivateTuitionsFeesIncome";
            IAccountingTuitionsFeesIncome IServcie = new AccountingTuitionsFeesIncome();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateTuitionsFeesIncomeDefinitionCollection DefinitionCollection = new AccountingPrivateTuitionsFeesIncomeDefinitionCollection();

            var DataService = new AccountingPrivateTuitionsFeesIncomeService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateBalanceSheet()
        {
            ReportID = "AccountingPrivateBalanceSheet";
            IAccountingBalanceSheet IServcie = new AccountingBalanceSheet();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateBalanceSheetDefinitionCollection DefinitionCollection = new AccountingPrivateBalanceSheetDefinitionCollection();

            var DataService = new AccountingPrivateBalanceSheetService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateFinanceUrl()
        {
            ReportID = "AccountingPrivateFinanceUrl";
            IAccountingFinanceUrl IServcie = new AccountingFinanceUrl();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateFinanceUrlDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceUrlDefinitionCollection(IServcie);

            var DataService = new AccountingPrivateFinanceUrlService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateFinanceRatio()
        {
            ReportID = "AccountingPrivateFinanceRatio";
            IAccountingPrivateFinanceRatio IServcie = new AccountingPrivateFinanceRatio();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateFinanceRatioDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceRatioDefinitionCollection();

            var DataService = new AccountingPrivateFinanceRatioService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateIncome()
        {
            ReportID = "AccountingPrivateIncome";
            IAccountingPrivateIncome IServcie = new AccountingPrivateIncome();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateIncomeDefinitionCollection DefinitionCollection = new AccountingPrivateIncomeDefinitionCollection();

            var DataService = new AccountingPrivateIncomeService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateCurrentExpenditure()
        {
            ReportID = "AccountingPrivateCurrentExpenditure";
            IAccountingPrivateCurrentExpenditure IServcie = new AccountingPrivateCurrentExpenditure();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateCurrentExpenditureDefinitionCollection DefinitionCollection = new AccountingPrivateCurrentExpenditureDefinitionCollection();

            var DataService = new AccountingPrivateCurrentExpenditureService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateCapitalExpenditures()
        {
            ReportID = "AccountingPrivateCapitalExpenditures";
            IAccountingPrivateCapitalExpenditures IServcie = new AccountingPrivateCapitalExpenditures();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateCapitalExpendituresDefinitionCollection DefinitionCollection = new AccountingPrivateCapitalExpendituresDefinitionCollection();

            var DataService = new AccountingPrivateCapitalExpendituresService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateFinancialStatusFollowUp()
        {
            ReportID = "AccountingPrivateFinancialStatusFollowUp";
            IAccountingPrivateFinancialStatusFollowUp IServcie = new AccountingPrivateFinancialStatusFollowUp();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateFinancialStatusFollowUpDefinitionCollection DefinitionCollection = new AccountingPrivateFinancialStatusFollowUpDefinitionCollection();

            var DataService = new AccountingPrivateFinancialStatusFollowUpService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateBalanceOfPayments()
        {
            ReportID = "AccountingPrivateBalanceOfPayments";
            IAccountingPrivateBalanceOfPayments IServcie = new AccountingPrivateBalanceOfPayments();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateBalanceOfPaymentsDefinitionCollection DefinitionCollection = new AccountingPrivateBalanceOfPaymentsDefinitionCollection();

            var DataService = new AccountingPrivateBalanceOfPaymentsService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }

        public void AccountingPrivateFinanceRatioAndMonitoringIndicator()
        {
            ReportID = "AccountingPrivateFinanceRatioAndMonitoringIndicator";
            IAccountingPrivateFinanceRatioAndMonitoringIndicator IServcie = new AccountingPrivateFinanceRatioAndMonitoringIndicator();
            IReportDisplayFormService reportDisplayFormService = new ReportDisplayFormService();
            AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection DefinitionCollection = new AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection();

            var DataService = new AccountingPrivateFinanceRatioAndMonitoringIndicatorService(IServcie, reportDisplayFormService, DefinitionCollection);

            ExportBase(DataService);

            var FilterData = DataService.FilterExecuting("", IsAudit);
            var isData = FilterData.Any(x => x.ACTIVE.Contains(DataStatus));

            if (isData)
            {
                int CurrentYear = FilterData.Max(x => x.YEAR);
                if (!isExportAll)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(unitkey) && x.YEAR.Equals(CurrentYear));
                DataExportToExcel(FilterData, isExportAll);
            }
            else
                writeLog.Log($"{ReportID}...狀態{DataStatus},無資料匯出", path);
        }
    }
}
