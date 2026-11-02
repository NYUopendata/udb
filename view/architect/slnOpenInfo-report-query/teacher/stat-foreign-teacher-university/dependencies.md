# StatForeignTeacherUniversityController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatForeignTeacherUniversityController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatForeignTeacherUniversityService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatForeignTeacherUniversityService.cs

## Service Implementation Paths

- `StatForeignTeacherUniversityService` -> IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherUniversityService.cs

## Fourth Layer Chain

### `IStatForeignTeacherUniversityService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherUniversityService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatForeignTeacherUniversity, IReportDisplayFormService, StatForeignTeacherUniversityDefinitionCollection
- open data interfaces：IStatForeignTeacherUniversity
  - `IStatForeignTeacherUniversity` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatForeignTeacherUniversity.cs
- parameter requests：StatForeignTeacherUniversityParameterRequest
  - `StatForeignTeacherUniversityParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatForeignTeacherUniversityParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatForeignTeacherUniversity` -> 未解析實作

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatForeignTeacherUniversityViewModel.cs
- `StatForeignTeacherUniversityDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatForeignTeacherUniversityDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
