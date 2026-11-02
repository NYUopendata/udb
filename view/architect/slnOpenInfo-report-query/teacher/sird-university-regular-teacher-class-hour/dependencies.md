# SirdUniversityRegularTeacherClassHourController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityRegularTeacherClassHourController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityRegularTeacherClassHourService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityRegularTeacherClassHourService.cs

## Service Implementation Paths

- `SirdUniversityRegularTeacherClassHourService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRegularTeacherClassHourService.cs

## Fourth Layer Chain

### `ISirdUniversityRegularTeacherClassHourService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRegularTeacherClassHourService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW.cs
- constructor deps：ISirdUniversityRegularTeacherClassHour, IReportDisplayFormService, SirdUniversityRegularTeacherClassHourDefinitionCollection
- open data interfaces：ISirdUniversityRegularTeacherClassHour
  - `ISirdUniversityRegularTeacherClassHour` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityRegularTeacherClassHour.cs
- parameter requests：SirdRegularTeacherClassHourParameterRequest
  - `SirdRegularTeacherClassHourParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdRegularTeacherClassHourParameterRequest.cs
- card models：UniversityRegularTeacherClassHourCardModel
  - `UniversityRegularTeacherClassHourCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/UniversityRegularTeacherClassHourCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityRegularTeacherClassHour` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityRegularTeacherClassHour.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityRegularTeacherClassHourViewModel.cs
- `SirdUniversityRegularTeacherClassHourDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityRegularTeacherClassHourDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
