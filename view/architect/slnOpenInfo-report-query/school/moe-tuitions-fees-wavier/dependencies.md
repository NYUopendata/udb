# MoeTuitionsFeesWavierController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/MoeTuitionsFeesWavierController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `IMoeTuitionsFeesWavierService` -> IP_Web.Domain.School/ServiceLayer/Interface/IMoeTuitionsFeesWavierService.cs

## Service Implementation Paths

- `MoeTuitionsFeesWavierService` -> IP_Web.Domain.School/ServiceLayer/MoeTuitionsFeesWavierService.cs

## Fourth Layer Chain

### `IMoeTuitionsFeesWavierService`

- service file：`IP_Web.Domain.School/ServiceLayer/MoeTuitionsFeesWavierService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW.cs
- constructor deps：IMoeTuitionsFeesWavier, IReportDisplayFormService, MoeTuitionsFeesWavierDefinitionCollection
- open data interfaces：IMoeTuitionsFeesWavier
  - `IMoeTuitionsFeesWavier` -> IP_Web.Domain.School/OpenData/Interface/IMoeTuitionsFeesWavier.cs
- parameter requests：MoeTuitionsFeesWavierParameterRequest
  - `MoeTuitionsFeesWavierParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/MoeTuitionsFeesWavierParameterRequest.cs
- card models：MoeTuitionsFeesWavierCardModel
  - `MoeTuitionsFeesWavierCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/MoeTuitionsFeesWavierCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IMoeTuitionsFeesWavier` implementation：`IP_Web.Domain.School/OpenData/MoeTuitionsFeesWavier.cs`
    - repository base：`RepositoryBase<OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/MoeTuitionsFeesWavierViewModel.cs
- `MoeTuitionsFeesWavierDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/MoeTuitionsFeesWavierDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
