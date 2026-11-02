# SirdRegularTeacherClassHourController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdRegularTeacherClassHourController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdRegularTeacherClassHourService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdRegularTeacherClassHourService.cs

## Service Implementation Paths

- `SirdRegularTeacherClassHourService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdRegularTeacherClassHourService.cs

## Fourth Layer Chain

### `ISirdRegularTeacherClassHourService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdRegularTeacherClassHourService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW.cs
- constructor deps：ISirdRegularTeacherClassHour, IReportDisplayFormService, SirdRegularTeacherClassHourDefinitionCollection
- open data interfaces：ISirdRegularTeacherClassHour
  - `ISirdRegularTeacherClassHour` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdRegularTeacherClassHour.cs
- parameter requests：SirdRegularTeacherClassHourParameterRequest
  - `SirdRegularTeacherClassHourParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdRegularTeacherClassHourParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdRegularTeacherClassHour` implementation：`IP_Web.Domain.Teacher/OpenData/SirdRegularTeacherClassHour.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdRegularTeacherClassHourViewModel.cs
- `SirdRegularTeacherClassHourDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdRegularTeacherClassHourDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
