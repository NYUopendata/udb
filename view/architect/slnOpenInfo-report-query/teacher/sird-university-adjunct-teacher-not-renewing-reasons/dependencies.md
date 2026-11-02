# SirdUniversityAdjunctTeacherNotRenewingReasonsController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityAdjunctTeacherNotRenewingReasonsController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatRegularTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatRegularTeacherService.cs

## Service Implementation Paths

- `StatRegularTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/StatRegularTeacherService.cs

## Fourth Layer Chain

### `IStatRegularTeacherService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatRegularTeacherService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatRegularTeacher, IReportDisplayFormService, StatRegularTeacherDefinitionCollection
- open data interfaces：IStatRegularTeacher
  - `IStatRegularTeacher` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatRegularTeacher.cs
- parameter requests：StatRegularTeacherParameterRequest
  - `StatRegularTeacherParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatRegularTeacherParameterRequest.cs
- card models：StatRegularTeacherCardModel
  - `StatRegularTeacherCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/StatRegularTeacherCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatRegularTeacher` implementation：`IP_Web.Domain.Teacher/OpenData/StatRegularTeacher.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel.cs
- `SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
