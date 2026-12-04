# AccountingPublicFinancialStatusFollowUpController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Finance/AccountingPublicFinancialStatusFollowUpController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Finance/IP_Web.Domain.Finance.csproj`

## Service Interface Paths

- `IAccountingPublicFinancialStatusFollowUpService` -> IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPublicFinancialStatusFollowUpService.cs

## Service Implementation Paths

- `AccountingPublicFinancialStatusFollowUpService` -> IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinancialStatusFollowUpService.cs

## Fourth Layer Chain

### `IAccountingPublicFinancialStatusFollowUpService`

- service file：`IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinancialStatusFollowUpService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW.cs
- constructor deps：IAccountingPublicFinancialStatusFollowUp, IReportDisplayFormService, AccountingPublicFinancialStatusFollowUpDefinitionCollection
- open data interfaces：IAccountingPublicFinancialStatusFollowUp
  - `IAccountingPublicFinancialStatusFollowUp` -> IP_Web.Domain.Finance/OpenData/Interface/IAccountingPublicFinancialStatusFollowUp.cs
- parameter requests：AccountingPublicFinancialStatusFollowUpParameterRequest
  - `AccountingPublicFinancialStatusFollowUpParameterRequest` -> IP_Web.Domain.Finance/ServiceLayer/PageParameter/AccountingPublicFinancialStatusFollowUpParameterRequest.cs
- card models：AccountingPublicFinancialStatusFollowUpCardModel
  - `AccountingPublicFinancialStatusFollowUpCardModel` -> IP_Web.Domain.Finance/ServiceLayer/ToruCard/AccountingPublicFinancialStatusFollowUpCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IAccountingPublicFinancialStatusFollowUp` implementation：`IP_Web.Domain.Finance/OpenData/AccountingPublicFinancialStatusFollowUp.cs`
    - repository base：`RepositoryBase<OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Finance/ServiceLayer/ViewModel/AccountingPublicFinancialStatusFollowUpViewModel.cs
- `AccountingPublicFinancialStatusFollowUpDefinitionCollection`：IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPublicFinancialStatusFollowUpDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/finance/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
