# StudbChineseDegreeDropOutStatusController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StudbChineseDegreeDropOutStatusController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStudbChineseDegreeDropOutStatusService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStudbChineseDegreeDropOutStatusService.cs

## Service Implementation Paths

- `StudbChineseDegreeDropOutStatusService` -> IP_Web.Domain.Student/ServiceLayer/StudbChineseDegreeDropOutStatusService.cs

## Fourth Layer Chain

### `IStudbChineseDegreeDropOutStatusService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StudbChineseDegreeDropOutStatusService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW.cs
- constructor deps：IStudbChineseDegreeDropOutStatus, IReportDisplayFormService, StudbChineseDegreeDropOutStatusDefinitionCollection
- open data interfaces：IStudbChineseDegreeDropOutStatus
  - `IStudbChineseDegreeDropOutStatus` -> IP_Web.Domain.Student/OpenData/Interface/IStudbChineseDegreeDropOutStatus.cs
- parameter requests：StudbChineseDegreeDropOutStatusParameterRequest
  - `StudbChineseDegreeDropOutStatusParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StudbChineseDegreeDropOutStatusParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStudbChineseDegreeDropOutStatus` implementation：`IP_Web.Domain.Student/OpenData/StudbChineseDegreeDropOutStatus.cs`
    - repository base：`RepositoryBase<OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StudbChineseDegreeDropOutStatusViewModel.cs
- `StudbChineseDegreeDropOutStatusDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StudbChineseDegreeDropOutStatusDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
