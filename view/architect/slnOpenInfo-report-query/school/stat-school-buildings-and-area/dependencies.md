# StatSchoolBuildingsAndAreaController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/StatSchoolBuildingsAndAreaController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `IStatSchoolBuildingsAndAreaService` -> IP_Web.Domain.School/ServiceLayer/Interface/IStatSchoolBuildingsAndAreaService.cs

## Service Implementation Paths

- `StatSchoolBuildingsAndAreaService` -> IP_Web.Domain.School/ServiceLayer/StatSchoolBuildingsAndAreaService.cs

## Fourth Layer Chain

### `IStatSchoolBuildingsAndAreaService`

- service file：`IP_Web.Domain.School/ServiceLayer/StatSchoolBuildingsAndAreaService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW.cs
- constructor deps：IStatSchoolBuildingsAndArea, IReportDisplayFormService, StatSchoolBuildingsAndAreaDefinitionCollection
- open data interfaces：IStatSchoolBuildingsAndArea
  - `IStatSchoolBuildingsAndArea` -> IP_Web.Domain.School/OpenData/Interface/IStatSchoolBuildingsAndArea.cs
- parameter requests：StatSchoolBuildingsAndAreaParameterRequest
  - `StatSchoolBuildingsAndAreaParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/StatSchoolBuildingsAndAreaParameterRequest.cs
- card models：StatSchoolBuildingsAndAreaCardModel
  - `StatSchoolBuildingsAndAreaCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/StatSchoolBuildingsAndAreaCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatSchoolBuildingsAndArea` implementation：`IP_Web.Domain.School/OpenData/StatSchoolBuildingsAndArea.cs`
    - repository base：`RepositoryBase<OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/StatSchoolBuildingsAndAreaViewModel.cs
- `StatSchoolBuildingsAndAreaDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/StatSchoolBuildingsAndAreaDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
