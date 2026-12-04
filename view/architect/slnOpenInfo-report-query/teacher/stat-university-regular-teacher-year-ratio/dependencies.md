# StatUniversityRegularTeacherYearRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatUniversityRegularTeacherYearRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatUniversityRegularTeacherYearRatioService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherYearRatioService.cs

## Service Implementation Paths

- `StatUniversityRegularTeacherYearRatioService` -> IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherYearRatioService.cs

## Fourth Layer Chain

### `IStatUniversityRegularTeacherYearRatioService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherYearRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW.cs
- constructor deps：IStatUniversityRegularTeacherYearRatio, IReportDisplayFormService, StatUniversityRegularTeacherYearRatioDefinitionCollection
- open data interfaces：IStatUniversityRegularTeacherYearRatio
  - `IStatUniversityRegularTeacherYearRatio` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatUniversityRegularTeacherYearRatio.cs
- parameter requests：StatUniversityRegularTeacherYearRatioParameterRequest
  - `StatUniversityRegularTeacherYearRatioParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatUniversityRegularTeacherYearRatioParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityRegularTeacherYearRatio` implementation：`IP_Web.Domain.Teacher/OpenData/StatUniversityRegularTeacherYearRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatUniversityRegularTeacherYearRatioViewModel.cs
- `StatUniversityRegularTeacherYearRatioDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherYearRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
