# SirdActualTeachingMoreThanBasicTeachHoursController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdActualTeachingMoreThanBasicTeachHoursController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdActualTeachingMoreThanBasicTeachHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdActualTeachingMoreThanBasicTeachHoursService.cs

## Service Implementation Paths

- `SirdActualTeachingMoreThanBasicTeachHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdActualTeachingMoreThanBasicTeachHoursService.cs

## Fourth Layer Chain

### `ISirdActualTeachingMoreThanBasicTeachHoursService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdActualTeachingMoreThanBasicTeachHoursService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW.cs
- constructor deps：ISirdActualTeachingMoreThanBasicTeachHours, IReportDisplayFormService, SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection
- open data interfaces：ISirdActualTeachingMoreThanBasicTeachHours
  - `ISirdActualTeachingMoreThanBasicTeachHours` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdActualTeachingMoreThanBasicTeachHours.cs
- parameter requests：SirdActualTeachingMoreThanBasicTeachHoursParameterRequest
  - `SirdActualTeachingMoreThanBasicTeachHoursParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdActualTeachingMoreThanBasicTeachHoursParameterRequest.cs
- card models：SirdActualTeachingMoreThanBasicTeachHoursCardModel
  - `SirdActualTeachingMoreThanBasicTeachHoursCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdActualTeachingMoreThanBasicTeachHoursCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdActualTeachingMoreThanBasicTeachHours` implementation：`IP_Web.Domain.Teacher/OpenData/SirdActualTeachingMoreThanBasicTeachHours.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdActualTeachingMoreThanBasicTeachHoursViewModel.cs
- `SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
