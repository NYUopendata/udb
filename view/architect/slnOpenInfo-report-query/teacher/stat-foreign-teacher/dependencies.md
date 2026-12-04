# StatForeignTeacherController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatForeignTeacherController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatForeignTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatForeignTeacherService.cs

## Service Implementation Paths

- `StatForeignTeacherService` -> IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherService.cs

## Fourth Layer Chain

### `IStatForeignTeacherService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatForeignTeacher, IReportDisplayFormService, StatForeignTeacherDefinitionCollection
- open data interfaces：IStatForeignTeacher
  - `IStatForeignTeacher` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatForeignTeacher.cs
- parameter requests：StatForeignTeacherParameterRequest
  - `StatForeignTeacherParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatForeignTeacherParameterRequest.cs
- card models：StatForeignTeacherCardModel
  - `StatForeignTeacherCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/StatForeignTeacherCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatForeignTeacher` -> 未解析實作

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatForeignTeacherViewModel.cs
- `StatForeignTeacherDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatForeignTeacherDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
