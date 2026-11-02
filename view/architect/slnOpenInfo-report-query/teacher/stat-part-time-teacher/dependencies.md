# StatPartTimeTeacherController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatPartTimeTeacherController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatPartTimeTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatPartTimeTeacherService.cs

## Service Implementation Paths

- `StatPartTimeTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/StatPartTimeTeacherService.cs

## Fourth Layer Chain

### `IStatPartTimeTeacherService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatPartTimeTeacherService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatPartTimeTeacher, IReportDisplayFormService, StatPartTimeTeacherDefinitionCollection
- open data interfaces：IStatPartTimeTeacher
  - `IStatPartTimeTeacher` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatPartTimeTeacher.cs
- parameter requests：StatPartTimeTeacherParameterRequest
  - `StatPartTimeTeacherParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatPartTimeTeacherParameterRequest.cs
- card models：StatPartTimeTeacherCardModel
  - `StatPartTimeTeacherCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/StatPartTimeTeacherCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatPartTimeTeacher` implementation：`IP_Web.Domain.Teacher/OpenData/StatPartTimeTeacher.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatPartTimeTeacherViewModel.cs
- `StatPartTimeTeacherDefinitionCollection`：未解析

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
