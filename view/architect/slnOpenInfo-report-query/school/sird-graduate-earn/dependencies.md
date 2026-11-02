# SirdGraduateEarnController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdGraduateEarnController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdGraduateEarnService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdGraduateEarnService.cs

## Service Implementation Paths

- `SirdGraduateEarnService` -> IP_Web.Domain.School/ServiceLayer/SirdGraduateEarnService.cs

## Fourth Layer Chain

### `ISirdGraduateEarnService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdGraduateEarnService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW.cs
- constructor deps：ISirdGraduateEarn, IReportDisplayFormService, SirdGraduateEarnDefinitionCollection
- open data interfaces：ISirdGraduateEarn
  - `ISirdGraduateEarn` -> IP_Web.Domain.School/OpenData/Interface/ISirdGraduateEarn.cs
- parameter requests：SirdGraduateEarnParameterRequest
  - `SirdGraduateEarnParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdGraduateEarnParameterRequest.cs
- card models：SirdGraduateEarnCardModel
  - `SirdGraduateEarnCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdGraduateEarnCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdGraduateEarn` implementation：`IP_Web.Domain.School/OpenData/SirdGraduateEarn.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdGraduateEarnViewModel.cs
- `SirdGraduateEarnDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdGraduateEarnDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
