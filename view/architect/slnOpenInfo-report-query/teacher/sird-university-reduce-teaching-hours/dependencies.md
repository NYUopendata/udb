# SirdUniversityReduceTeachingHoursController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityReduceTeachingHoursController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityReduceTeachingHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityReduceTeachingHoursService.cs

## Service Implementation Paths

- `SirdUniversityReduceTeachingHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityReduceTeachingHoursService.cs

## Fourth Layer Chain

### `ISirdUniversityReduceTeachingHoursService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityReduceTeachingHoursService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW.cs
- constructor deps：ISirdUniversityReduceTeachingHours, IReportDisplayFormService, SirdUniversityReduceTeachingHoursDefinitionCollection
- open data interfaces：ISirdUniversityReduceTeachingHours
  - `ISirdUniversityReduceTeachingHours` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityReduceTeachingHours.cs
- parameter requests：SirdUniversityReduceTeachingHoursParameterRequest
  - `SirdUniversityReduceTeachingHoursParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityReduceTeachingHoursParameterRequest.cs
- card models：SirdUniversityReduceTeachingHoursCardModel
  - `SirdUniversityReduceTeachingHoursCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityReduceTeachingHoursCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityReduceTeachingHours` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityReduceTeachingHours.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityReduceTeachingHoursViewModel.cs
- `SirdUniversityReduceTeachingHoursDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityReduceTeachingHoursDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
