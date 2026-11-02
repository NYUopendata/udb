# SirdInternshipSituationController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdInternshipSituationController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdInternshipSituationService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdInternshipSituationService.cs

## Service Implementation Paths

- `SirdInternshipSituationService` -> IP_Web.Domain.Student/ServiceLayer/SirdInternshipSituationService.cs

## Fourth Layer Chain

### `ISirdInternshipSituationService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdInternshipSituationService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW.cs
- constructor deps：ISirdInternshipSituation, IReportDisplayFormService, SirdInternshipSituationDefinitionCollection
- open data interfaces：ISirdInternshipSituation
  - `ISirdInternshipSituation` -> IP_Web.Domain.Student/OpenData/Interface/ISirdInternshipSituation.cs
- parameter requests：SirdInternshipSituationParameterRequest
  - `SirdInternshipSituationParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdInternshipSituationParameterRequest.cs
- card models：SirdInternshipSituationCardModel
  - `SirdInternshipSituationCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdInternshipSituationCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdInternshipSituation` implementation：`IP_Web.Domain.Student/OpenData/SirdInternshipSituation.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdInternshipSituationViewModel.cs
- `SirdInternshipSituationDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdInternshipSituationDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
