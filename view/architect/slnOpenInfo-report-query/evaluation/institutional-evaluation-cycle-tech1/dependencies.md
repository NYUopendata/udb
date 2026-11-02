# InstitutionalEvaluationCycleTech1Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Evaluation/InstitutionalEvaluationCycleTech1Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Evaluation/IP_Web.Domain.Evaluation.csproj`

## Service Interface Paths

- `IInstitutionalEvaluationCycleTech1Service` -> IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycleTech1Service.cs

## Service Implementation Paths

- `InstitutionalEvaluationCycleTech1Service` -> IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech1Service.cs

## Fourth Layer Chain

### `IInstitutionalEvaluationCycleTech1Service`

- service file：`IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech1Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW.cs
- constructor deps：IInstitutionalEvaluationCycleTech1, IReportDisplayFormService, InstitutionalEvaluationCycleTech1DefinitionCollection
- open data interfaces：IInstitutionalEvaluationCycleTech1
  - `IInstitutionalEvaluationCycleTech1` -> IP_Web.Domain.Evaluation/OpenData/Interface/IInstitutionalEvaluationCycleTech1.cs
- parameter requests：InstitutionalEvaluationCycleTech1ParameterRequest
  - `InstitutionalEvaluationCycleTech1ParameterRequest` -> IP_Web.Domain.Evaluation/ServiceLayer/PageParameter/InstitutionalEvaluationCycleTech1ParameterRequest.cs
- card models：InstitutionalEvaluationCycleTech1CardModel
  - `InstitutionalEvaluationCycleTech1CardModel` -> IP_Web.Domain.Evaluation/ServiceLayer/ToruCard/InstitutionalEvaluationCycleTech1CardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IInstitutionalEvaluationCycleTech1` implementation：`IP_Web.Domain.Evaluation/OpenData/InstitutionalEvaluationCycleTech1.cs`
    - repository base：`RepositoryBase<OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Evaluation/ServiceLayer/ViewModel/InstitutionalEvaluationCycleTech1ViewModel.cs
- `InstitutionalEvaluationCycleTech1DefinitionCollection`：IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycleTech1DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/evaluation/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
