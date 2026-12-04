# SirdUniversityActualTeachingMoreThanBasicTeachHoursController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityActualTeachingMoreThanBasicTeachHoursController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityActualTeachingMoreThanBasicTeachHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityActualTeachingMoreThanBasicTeachHoursService.cs

## Service Implementation Paths

- `SirdUniversityActualTeachingMoreThanBasicTeachHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityActualTeachingMoreThanBasicTeachHoursService.cs

## Fourth Layer Chain

### `ISirdUniversityActualTeachingMoreThanBasicTeachHoursService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityActualTeachingMoreThanBasicTeachHoursService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW.cs
- constructor deps：ISirdUniversityActualTeachingMoreThanBasicTeachHours, IReportDisplayFormService, SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection
- open data interfaces：ISirdUniversityActualTeachingMoreThanBasicTeachHours
  - `ISirdUniversityActualTeachingMoreThanBasicTeachHours` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityActualTeachingMoreThanBasicTeachHours.cs
- parameter requests：SirdUniversityActualTeachingMoreThanBasicTeachHoursParameterRequest
  - `SirdUniversityActualTeachingMoreThanBasicTeachHoursParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityActualTeachingMoreThanBasicTeachHoursParameterRequest.cs
- card models：SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel
  - `SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityActualTeachingMoreThanBasicTeachHours` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityActualTeachingMoreThanBasicTeachHours.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel.cs
- `SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
