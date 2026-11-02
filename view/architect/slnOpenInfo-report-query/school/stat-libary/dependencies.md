# StatLibaryController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/StatLibaryController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `IStatLibaryService` -> IP_Web.Domain.School/ServiceLayer/Interface/IStatLibaryService.cs

## Service Implementation Paths

- `StatLibaryService` -> IP_Web.Domain.School/ServiceLayer/StatLibaryService.cs

## Fourth Layer Chain

### `IStatLibaryService`

- service file：`IP_Web.Domain.School/ServiceLayer/StatLibaryService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatLibary, IReportDisplayFormService, StatLibaryDefinitionCollection
- open data interfaces：IStatLibary
  - `IStatLibary` -> IP_Web.Domain.School/OpenData/Interface/IStatLibary.cs
- parameter requests：StatLibaryParameterRequest
  - `StatLibaryParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/StatLibaryParameterRequest.cs
- card models：StatLibaryCardModel
  - `StatLibaryCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/StatLibaryCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatLibary` implementation：`IP_Web.Domain.School/OpenData/StatLibary.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/StatLibaryViewModel.cs
- `StatLibaryDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/StatLibaryDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
