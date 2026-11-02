# SirdRegularAdjunctTeacherRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdRegularAdjunctTeacherRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdRegularAdjunctTeacherRatioService` -> 未解析

## Service Implementation Paths

- `SirdRegularAdjunctTeacherRatioService` -> IP_Web.Domain.School/ServiceLayer/Interface/SirdRegularAdjunctTeacherRatioService.cs, IP_Web.Domain.School/ServiceLayer/SirdRegularAdjunctTeacherRatioService.cs

## Fourth Layer Chain

### `ISirdRegularAdjunctTeacherRatioService`

- service file：`IP_Web.Domain.School/ServiceLayer/Interface/SirdRegularAdjunctTeacherRatioService.cs`
- base class：`None`
- base entity：`未解析`
- base entity paths：未解析
- constructor deps：未解析
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs

- service file：`IP_Web.Domain.School/ServiceLayer/SirdRegularAdjunctTeacherRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW.cs
- constructor deps：ISirdRegularAdjunctTeacherRatio, IReportDisplayFormService, SirdRegularAdjunctTeacherRatioDefinitionCollection
- open data interfaces：ISirdRegularAdjunctTeacherRatio
  - `ISirdRegularAdjunctTeacherRatio` -> IP_Web.Domain.School/OpenData/Interface/ISirdRegularAdjunctTeacherRatio.cs
- parameter requests：SirdRegularAdjunctTeacherRatioParameterRequest
  - `SirdRegularAdjunctTeacherRatioParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdRegularAdjunctTeacherRatioParameterRequest.cs
- card models：SirdRegularAdjunctTeacherRatioCardModel
  - `SirdRegularAdjunctTeacherRatioCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdRegularAdjunctTeacherRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdRegularAdjunctTeacherRatio` implementation：`IP_Web.Domain.School/OpenData/SirdRegularAdjunctTeacherRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdRegularAdjunctTeacherRatioViewModel.cs
- `SirdRegularAdjunctTeacherRatioDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdRegularAdjunctTeacherRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
