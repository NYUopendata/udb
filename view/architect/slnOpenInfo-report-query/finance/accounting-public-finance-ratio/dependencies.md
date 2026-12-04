# AccountingPublicFinanceRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Finance/AccountingPublicFinanceRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Finance/IP_Web.Domain.Finance.csproj`

## Service Interface Paths

- `IAccountingPublicFinanceRatioService` -> IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPublicFinanceRatioService.cs

## Service Implementation Paths

- `AccountingPublicFinanceRatioService` -> IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinanceRatioService.cs

## Fourth Layer Chain

### `IAccountingPublicFinanceRatioService`

- service file：`IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinanceRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW.cs
- constructor deps：IAccountingPublicFinanceRatio, IReportDisplayFormService, AccountingPublicFinanceRatioDefinitionCollection
- open data interfaces：IAccountingPublicFinanceRatio
  - `IAccountingPublicFinanceRatio` -> IP_Web.Domain.Finance/OpenData/Interface/IAccountingPublicFinanceRatio.cs
- parameter requests：AccountingPublicFinanceRatioParameterRequest
  - `AccountingPublicFinanceRatioParameterRequest` -> IP_Web.Domain.Finance/ServiceLayer/PageParameter/AccountingPublicFinanceRatioParameterRequest.cs
- card models：AccountingPublicFinanceRatioCardModel
  - `AccountingPublicFinanceRatioCardModel` -> IP_Web.Domain.Finance/ServiceLayer/ToruCard/AccountingPublicFinanceRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IAccountingPublicFinanceRatio` implementation：`IP_Web.Domain.Finance/OpenData/AccountingPublicFinanceRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Finance/ServiceLayer/ViewModel/AccountingPublicFinanceRatioViewModel.cs
- `AccountingPublicFinanceRatioDefinitionCollection`：IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPublicFinanceRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/finance/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
