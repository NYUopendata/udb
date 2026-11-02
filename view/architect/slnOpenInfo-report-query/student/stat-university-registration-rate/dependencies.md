# StatUniversityRegistrationRateController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatUniversityRegistrationRateController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatUniversityRegistrationRateService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityRegistrationRateService.cs

## Service Implementation Paths

- `StatUniversityRegistrationRateService` -> IP_Web.Domain.Student/ServiceLayer/StatUniversityRegistrationRateService.cs

## Fourth Layer Chain

### `IStatUniversityRegistrationRateService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatUniversityRegistrationRateService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatUniversityRegistrationRate, IReportDisplayFormService, StatUniversityRegistrationRateDefinitionCollection
- open data interfaces：IStatUniversityRegistrationRate
  - `IStatUniversityRegistrationRate` -> IP_Web.Domain.Student/OpenData/Interface/IStatUniversityRegistrationRate.cs
- parameter requests：StatUniversityRegistrationRateParameterRequest
  - `StatUniversityRegistrationRateParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatUniversityRegistrationRateParameterRequest.cs
- card models：StatUniversityRegistrationRateCardModel
  - `StatUniversityRegistrationRateCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatUniversityRegistrationRateCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityRegistrationRate` implementation：`IP_Web.Domain.Student/OpenData/StatUniversityRegistrationRate.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversityRegistrationRateViewModel.cs
- `StatUniversityRegistrationRateDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityRegistrationRateDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
