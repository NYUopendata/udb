# StatUniversityPartTimeTeacherHourlyFeeController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatUniversityPartTimeTeacherHourlyFeeController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatUniversityPartTimeTeacherHourlyFeeService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityPartTimeTeacherHourlyFeeService.cs

## Service Implementation Paths

- `StatUniversityPartTimeTeacherHourlyFeeService` -> IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherHourlyFeeService.cs

## Fourth Layer Chain

### `IStatUniversityPartTimeTeacherHourlyFeeService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherHourlyFeeService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW.cs
- constructor deps：IStatUniversityPartTimeTeacherHourlyFee, IReportDisplayFormService, StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection
- open data interfaces：IStatUniversityPartTimeTeacherHourlyFee
  - `IStatUniversityPartTimeTeacherHourlyFee` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatUniversityPartTimeTeacherHourlyFee.cs
- parameter requests：StatUniversityPartTimeTeacherHourlyFeeParameterRequest
  - `StatUniversityPartTimeTeacherHourlyFeeParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatUniversityPartTimeTeacherHourlyFeeParameterRequest.cs
- card models：StatUniversityPartTimeTeacherHourlyFeeCardModel
  - `StatUniversityPartTimeTeacherHourlyFeeCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/StatUniversityPartTimeTeacherHourlyFeeCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityPartTimeTeacherHourlyFee` implementation：`IP_Web.Domain.Teacher/OpenData/StatUniversityPartTimeTeacherHourlyFee.cs`
    - repository base：`RepositoryBase<OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatUniversityPartTimeTeacherHourlyFeeViewModel.cs
- `StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
