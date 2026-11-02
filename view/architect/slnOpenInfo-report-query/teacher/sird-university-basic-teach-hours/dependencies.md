# SirdUniversityBasicTeachHoursController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityBasicTeachHoursController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityBasicTeachHoursService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityBasicTeachHoursService.cs

## Service Implementation Paths

- `SirdUniversityBasicTeachHoursService` -> 未解析

## Fourth Layer Chain

- 無可展開的第四層 service chain
## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityBasicTeachHoursViewModel.cs
- `SirdUniversityBasicTeachHoursDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityBasicTeachHoursDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
