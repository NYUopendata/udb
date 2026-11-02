# SirdCoursesAndRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdCoursesAndRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdCoursesAndRatioService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdCoursesAndRatioService.cs

## Service Implementation Paths

- `SirdCoursesAndRatioService` -> IP_Web.Domain.School/ServiceLayer/SirdCoursesAndRatioService.cs

## Fourth Layer Chain

### `ISirdCoursesAndRatioService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdCoursesAndRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW.cs
- constructor deps：ISirdCoursesAndRatio, IReportDisplayFormService, SirdCoursesAndRatioDefinitionCollection
- open data interfaces：ISirdCoursesAndRatio
  - `ISirdCoursesAndRatio` -> IP_Web.Domain.School/OpenData/Interface/ISirdCoursesAndRatio.cs
- parameter requests：SirdCoursesAndRatioParameterRequest
  - `SirdCoursesAndRatioParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdCoursesAndRatioParameterRequest.cs
- card models：SirdCoursesAndRatioCardModel
  - `SirdCoursesAndRatioCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdCoursesAndRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdCoursesAndRatio` implementation：`IP_Web.Domain.School/OpenData/SirdCoursesAndRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdCoursesAndRatioViewModel.cs
- `SirdCoursesAndRatioDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdCoursesAndRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
