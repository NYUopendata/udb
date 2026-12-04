# SirdRegularResearchersController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdRegularResearchersController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdRegularResearchersService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdRegularResearchersService.cs

## Service Implementation Paths

- `SirdRegularResearchersService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdRegularResearchersService.cs

## Fourth Layer Chain

### `ISirdRegularResearchersService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdRegularResearchersService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_REGULAR_RESEARCHERS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_REGULAR_RESEARCHERS_REPORT_VIEW.cs
- constructor deps：未解析
- parameter requests：SirdRegularResearchersParameterRequest
  - `SirdRegularResearchersParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdRegularResearchersParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdRegularResearchersViewModel.cs
- definition collection：未顯示

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
