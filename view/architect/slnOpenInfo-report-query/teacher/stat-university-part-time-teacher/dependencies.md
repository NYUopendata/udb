# StatUniversityPartTimeTeacherController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatUniversityPartTimeTeacherController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatUniversityPartTimeTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityPartTimeTeacherService.cs

## Service Implementation Paths

- `StatUniversityPartTimeTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherService.cs

## Fourth Layer Chain

### `IStatUniversityPartTimeTeacherService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatUniversityPartTimeTeacher, IReportDisplayFormService, StatUniversityPartTimeTeacherDefinitionCollection
- open data interfaces：IStatUniversityPartTimeTeacher
  - `IStatUniversityPartTimeTeacher` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatUniversityPartTimeTeacher.cs
- parameter requests：StatUniversityPartTimeTeacherParameterRequest
  - `StatUniversityPartTimeTeacherParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatUniversityPartTimeTeacherParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityPartTimeTeacher` implementation：`IP_Web.Domain.Teacher/OpenData/StatUniversityPartTimeTeacher.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatUniversityPartTimeTeacherViewModel.cs
- `StatUniversityPartTimeTeacherDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityPartTimeTeacherDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
