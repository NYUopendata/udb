using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.ReportBase.FormModel.Report;
using IP_Web.ReportBase.FormModel.Report.Interface;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public class PrivateAccountingServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            //container.RegisterType<IAccountingCashFlowsStatement, AccountingCashFlowsStatement>();
            container.RegisterType<IReadOnlyReportModel<AccountingPrivateCashFlowsStatementViewModel>, ReadOnlyReportModel<AccountingPrivateCashFlowsStatementViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateCashFlowsStatementService, AccountingPrivateCashFlowsStatementService>();
            container.RegisterType<AccountingPrivateCashFlowsStatementDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCashFlowsStatementViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCashFlowsStatementViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCashFlowsStatementViewModel>), typeof(AccountingPrivateCashFlowsStatementService));

            //container.RegisterType<AccountingPrivateCashFlowsStatementController>(new InjectionConstructor(container.Resolve<IAccountingCashFlowsStatementService>("PrivateCashFlowsStatement")));
            container.RegisterType<IReadOnlyReportModel<AccountingPrivateBalanceSheetViewModel>, ReadOnlyReportModel<AccountingPrivateBalanceSheetViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateBalanceSheetService, AccountingPrivateBalanceSheetService>();
            container.RegisterType<AccountingPrivateBalanceSheetDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateBalanceSheetViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateBalanceSheetViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateBalanceSheetViewModel>), typeof(AccountingPrivateBalanceSheetService));

            //container.RegisterType<AccountingPrivateBalanceSheetController>(new InjectionConstructor(container.Resolve<IAccountingBalanceSheetService>("PrivateBalanceOfPayments")));
            container.RegisterType<IReadOnlyReportModel<AccountingPrivateTuitionsFeesIncomeViewModel>, ReadOnlyReportModel<AccountingPrivateTuitionsFeesIncomeViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateTuitionsFeesIncomeService, AccountingPrivateTuitionsFeesIncomeService>();
            container.RegisterType<AccountingPrivateTuitionsFeesIncomeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateTuitionsFeesIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateTuitionsFeesIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateTuitionsFeesIncomeViewModel>), typeof(AccountingPrivateTuitionsFeesIncomeService));

            //container.RegisterType<AccountingPrivateTuitionsFeesIncomeController>(new InjectionConstructor(container.Resolve<IAccountingTuitionsFeesIncomeService>("PrivateTuitionsFeesIncome")));
            container.RegisterType<IReadOnlyReportModel<AccountingPublicFinanceUrlViewModel>, ReadOnlyReportModel<AccountingPublicFinanceUrlViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingFinanceUrlService, AccountingFinanceUrlService>();

            container.RegisterType(typeof(IReadOnlyAppService<AccountingPublicFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPublicFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPublicFinanceUrlViewModel>), typeof(AccountingFinanceUrlService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateFinanceUrlViewModel>, ReadOnlyReportModel<AccountingPrivateFinanceUrlViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateFinanceUrlService, AccountingPrivateFinanceUrlService>();
            container.RegisterType<AccountingPrivateFinanceUrlDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceUrlViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceUrlViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceUrlViewModel>), typeof(AccountingPrivateFinanceUrlService));

            //container.RegisterType<AccountingPrivateFinanceUrlController>(new InjectionConstructor(container.Resolve<IAccountingFinanceUrlService>("PrivateFinanceUrl")));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateFinanceRatioViewModel>, ReadOnlyReportModel<AccountingPrivateFinanceRatioViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateFinanceRatioService, AccountingPrivateFinanceRatioService>();
            container.RegisterType<AccountingPrivateFinanceRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceRatioViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceRatioViewModel>), typeof(AccountingPrivateFinanceRatioService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateIncomeViewModel>, ReadOnlyReportModel<AccountingPrivateIncomeViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateIncome, AccountingPrivateIncome>();
            container.RegisterType<IAccountingPrivateIncomeService, AccountingPrivateIncomeService>();
            container.RegisterType<AccountingPrivateIncomeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateIncomeViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateIncomeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateIncomeViewModel>), typeof(AccountingPrivateIncomeService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateCurrentExpenditureViewModel>, ReadOnlyReportModel<AccountingPrivateCurrentExpenditureViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateCurrentExpenditure, AccountingPrivateCurrentExpenditure>();
            container.RegisterType<IAccountingPrivateCurrentExpenditureService, AccountingPrivateCurrentExpenditureService>();
            container.RegisterType<AccountingPrivateCurrentExpenditureDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCurrentExpenditureViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCurrentExpenditureViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCurrentExpenditureViewModel>), typeof(AccountingPrivateCurrentExpenditureService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateCapitalExpendituresViewModel>, ReadOnlyReportModel<AccountingPrivateCapitalExpendituresViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateCapitalExpenditures, AccountingPrivateCapitalExpenditures>();
            container.RegisterType<IAccountingPrivateCapitalExpendituresService, AccountingPrivateCapitalExpendituresService>();
            container.RegisterType<AccountingPrivateCapitalExpendituresDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateCapitalExpendituresViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateCapitalExpendituresViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateCapitalExpendituresViewModel>), typeof(AccountingPrivateCapitalExpendituresService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateFinancialStatusFollowUpViewModel>, ReadOnlyReportModel<AccountingPrivateFinancialStatusFollowUpViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateFinancialStatusFollowUp, AccountingPrivateFinancialStatusFollowUp>();
            container.RegisterType<IAccountingPrivateFinancialStatusFollowUpService, AccountingPrivateFinancialStatusFollowUpService>();
            container.RegisterType<AccountingPrivateFinancialStatusFollowUpDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinancialStatusFollowUpViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinancialStatusFollowUpViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinancialStatusFollowUpViewModel>), typeof(AccountingPrivateFinancialStatusFollowUpService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateBalanceOfPaymentsViewModel>, ReadOnlyReportModel<AccountingPrivateBalanceOfPaymentsViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateBalanceOfPayments, AccountingPrivateBalanceOfPayments>();
            container.RegisterType<IAccountingPrivateBalanceOfPaymentsService, AccountingPrivateBalanceOfPaymentsService>();
            container.RegisterType<AccountingPrivateBalanceOfPaymentsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateBalanceOfPaymentsViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateBalanceOfPaymentsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateBalanceOfPaymentsViewModel>), typeof(AccountingPrivateBalanceOfPaymentsService));

            container.RegisterType<IReadOnlyReportModel<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>, ReadOnlyReportModel<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>>(TypeLifetime.Scoped);
            container.RegisterType<IAccountingPrivateFinanceRatioAndMonitoringIndicator, AccountingPrivateFinanceRatioAndMonitoringIndicator>();
            container.RegisterType<IAccountingPrivateFinanceRatioAndMonitoringIndicatorService, AccountingPrivateFinanceRatioAndMonitoringIndicatorService>();
            container.RegisterType<AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>), typeof(ReadOnlyAppReportService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>), typeof(AccountingPrivateFinanceRatioAndMonitoringIndicatorService));
        }
    }
}