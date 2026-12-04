# AccountingPrivateFinanceRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Finance/AccountingPrivateFinanceRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Finance/IP_Web.Domain.Finance.csproj`

## Service Interface Paths

- `IAccountingPrivateFinanceRatioService` -> IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateFinanceRatioService.cs

## Service Implementation Paths

- `AccountingPrivateFinanceRatioService` -> IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinanceRatioService.cs

## Fourth Layer Chain

### `IAccountingPrivateFinanceRatioService`

- service file：`IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinanceRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW.cs
- constructor deps：IAccountingPrivateFinanceRatio, IReportDisplayFormService, AccountingPrivateFinanceRatioDefinitionCollection
- open data interfaces：IAccountingPrivateFinanceRatio
  - `IAccountingPrivateFinanceRatio` -> IP_Web.Domain.Finance/OpenData/Interface/IAccountingPrivateFinanceRatio.cs
- parameter requests：AccountingPrivateFinanceRatioParameterRequest
  - `AccountingPrivateFinanceRatioParameterRequest` -> IP_Web.Domain.Finance/ServiceLayer/PageParameter/AccountingPrivateFinanceRatioParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IAccountingPrivateFinanceRatio` implementation：`IP_Web.Domain.Finance/OpenData/AccountingPrivateFinanceRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Finance/ServiceLayer/ViewModel/AccountingPrivateFinanceRatioViewModel.cs
- `AccountingPrivateFinanceRatioDefinitionCollection`：IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateFinanceRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/finance/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
