# SirdUniversityFullTeacherAndForeignExpertAcadExchangeController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdUniversityFullTeacherAndForeignExpertAcadExchangeController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService.cs

## Service Implementation Paths

- `SirdUniversityFullTeacherAndForeignExpertAcadExchangeService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityFullTeacherAndForeignExpertAcadExchangeService.cs

## Fourth Layer Chain

### `ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityFullTeacherAndForeignExpertAcadExchangeService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW.cs
- constructor deps：未解析
- parameter requests：SirdUniversityFullTeacherAndForeignExpertAcadExchangeParameterRequest
  - `SirdUniversityFullTeacherAndForeignExpertAcadExchangeParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdUniversityFullTeacherAndForeignExpertAcadExchangeParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel.cs
- `SirdUniversityFullTeacherAndForeignExpertAcadExchangeDefinitionCollection`：未解析

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
