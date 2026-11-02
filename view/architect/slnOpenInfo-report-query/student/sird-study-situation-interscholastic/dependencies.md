# SirdStudySituationInterscholasticController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdStudySituationInterscholasticController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdStudySituationInterscholasticService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudySituationInterscholasticService.cs

## Service Implementation Paths

- `SirdStudySituationInterscholasticService` -> IP_Web.Domain.Student/ServiceLayer/SirdStudySituationInterscholasticService.cs

## Fourth Layer Chain

### `ISirdStudySituationInterscholasticService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdStudySituationInterscholasticService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW.cs
- constructor deps：ISirdStudySituationInterscholastic, IReportDisplayFormService, SirdStudySituationInterscholasticDefinitionCollection
- open data interfaces：ISirdStudySituationInterscholastic
  - `ISirdStudySituationInterscholastic` -> IP_Web.Domain.Student/OpenData/Interface/ISirdStudySituationInterscholastic.cs
- parameter requests：SirdStudySituationInterscholasticParameterRequest
  - `SirdStudySituationInterscholasticParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdStudySituationInterscholasticParameterRequest.cs
- card models：SirdStudySituationInterscholasticCardModel
  - `SirdStudySituationInterscholasticCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdStudySituationInterscholasticCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdStudySituationInterscholastic` implementation：`IP_Web.Domain.Student/OpenData/SirdStudySituationInterscholastic.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdStudySituationInterscholasticViewModel.cs
- `SirdStudySituationInterscholasticDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdStudySituationInterscholasticDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
