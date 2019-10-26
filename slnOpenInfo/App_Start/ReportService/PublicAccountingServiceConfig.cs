using Infrastructure.WebExtension.Form.FormModel.Report;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public class PublicAccountingServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<AccountingCashFlowsStatementViewModel>, ReadOnlyReportModel<AccountingCashFlowsStatementViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingCashFlowsStatement, AccountingCashFlowsStatement>();
            container.RegisterType<IAccountingCashFlowsStatementService, AccountingCashFlowsStatementService>();
            container.RegisterType<AccountingCashFlowsStatementDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingCashFlowsStatementViewModel>), typeof(ReadOnlyAppReportService<AccountingCashFlowsStatementViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingCashFlowsStatementViewModel>), typeof(AccountingCashFlowsStatementService));

            container.RegisterType<IReadOnlyReportModel<AccountingTuitionsFeesIncomeViewModel>, ReadOnlyReportModel<AccountingTuitionsFeesIncomeViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingTuitionsFeesIncome, AccountingTuitionsFeesIncome>();
            container.RegisterType<IAccountingTuitionsFeesIncomeService, AccountingTuitionsFeesIncomeService>();
            container.RegisterType<AccountingTuitionsFeesIncomeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingTuitionsFeesIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingTuitionsFeesIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingTuitionsFeesIncomeViewModel>), typeof(AccountingTuitionsFeesIncomeService));

            container.RegisterType<IReadOnlyReportModel<AccountingBalanceSheetViewModel>, ReadOnlyReportModel<AccountingBalanceSheetViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingBalanceSheet, AccountingBalanceSheet>();
            container.RegisterType<IAccountingBalanceSheetService, AccountingBalanceSheetService>();
            container.RegisterType<AccountingBalanceSheetDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingBalanceSheetViewModel>), typeof(ReadOnlyAppReportService<AccountingBalanceSheetViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingBalanceSheetViewModel>), typeof(AccountingBalanceSheetService));

            container.RegisterType<IReadOnlyReportModel<AccountingPublicFinanceUrlViewModel>, ReadOnlyReportModel<AccountingPublicFinanceUrlViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingFinanceUrl, AccountingFinanceUrl>();
            container.RegisterType<IAccountingFinanceUrlService, AccountingFinanceUrlService>();
            container.RegisterType<AccountingFinanceUrlDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceUrlViewModel>), typeof(AccountingFinanceUrlService));

            container.RegisterType<IReadOnlyReportModel<AccountingPublicFinanceRatioViewModel>, ReadOnlyReportModel<AccountingPublicFinanceRatioViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPublicFinanceRatio, AccountingPublicFinanceRatio>();
            container.RegisterType<IAccountingPublicFinanceRatioService, AccountingPublicFinanceRatioService>();
            container.RegisterType<AccountingPublicFinanceRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceRatioViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceRatioViewModel>), typeof(AccountingPublicFinanceRatioService));

            container.RegisterType<IReadOnlyReportModel<AccountingPublicFinancialStatusFollowUpViewModel>, ReadOnlyReportModel<AccountingPublicFinancialStatusFollowUpViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPublicFinancialStatusFollowUp, AccountingPublicFinancialStatusFollowUp>();
            container.RegisterType<IAccountingPublicFinancialStatusFollowUpService, AccountingPublicFinancialStatusFollowUpService>();
            container.RegisterType<AccountingPublicFinancialStatusFollowUpDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinancialStatusFollowUpViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinancialStatusFollowUpViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinancialStatusFollowUpViewModel>), typeof(AccountingPublicFinancialStatusFollowUpService));
        }
    }
}