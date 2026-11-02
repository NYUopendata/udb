# StatLibaryBookInforMationFundingController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/StatLibaryBookInforMationFundingController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `IStatLibaryBookInforMationFundingService` -> IP_Web.Domain.School/ServiceLayer/Interface/IStatLibaryBookInforMationFundingService.cs

## Service Implementation Paths

- `StatLibaryBookInforMationFundingService` -> IP_Web.Domain.School/ServiceLayer/StatLibaryBookInforMationFundingService.cs

## Fourth Layer Chain

### `IStatLibaryBookInforMationFundingService`

- service file：`IP_Web.Domain.School/ServiceLayer/StatLibaryBookInforMationFundingService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW.cs
- constructor deps：IStatLibaryBookInforMationFunding, IReportDisplayFormService, StatLibaryBookInforMationFundingDefinitionCollection
- open data interfaces：IStatLibaryBookInforMationFunding
  - `IStatLibaryBookInforMationFunding` -> IP_Web.Domain.School/OpenData/Interface/IStatLibaryBookInforMationFunding.cs
- parameter requests：StatLibaryBookInforMationFundingParameterRequest
  - `StatLibaryBookInforMationFundingParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/StatLibaryBookInforMationFundingParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatLibaryBookInforMationFunding` implementation：`IP_Web.Domain.School/OpenData/StatLibaryBookInforMationFunding.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/StatLibaryBookInforMationFundingViewModel.cs
- `StatLibaryBookInforMationFundingDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/StatLibaryBookInforMationFundingDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
