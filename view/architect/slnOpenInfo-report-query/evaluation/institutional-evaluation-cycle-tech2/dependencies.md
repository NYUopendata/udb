# InstitutionalEvaluationCycleTech2Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Evaluation/InstitutionalEvaluationCycleTech2Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Evaluation/IP_Web.Domain.Evaluation.csproj`

## Service Interface Paths

- `IInstitutionalEvaluationCycleTech2Service` -> IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycleTech2Service.cs

## Service Implementation Paths

- `InstitutionalEvaluationCycleTech2Service` -> IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech2Service.cs

## Fourth Layer Chain

### `IInstitutionalEvaluationCycleTech2Service`

- service file：`IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech2Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW.cs
- constructor deps：IInstitutionalEvaluationCycleTech2, IReportDisplayFormService, InstitutionalEvaluationCycleTech2DefinitionCollection
- open data interfaces：IInstitutionalEvaluationCycleTech2
  - `IInstitutionalEvaluationCycleTech2` -> IP_Web.Domain.Evaluation/OpenData/Interface/IInstitutionalEvaluationCycleTech2.cs
- parameter requests：InstitutionalEvaluationCycleTech2ParameterRequest
  - `InstitutionalEvaluationCycleTech2ParameterRequest` -> IP_Web.Domain.Evaluation/ServiceLayer/PageParameter/InstitutionalEvaluationCycleTech2ParameterRequest.cs
- card models：InstitutionalEvaluationCycleTech2CardModel
  - `InstitutionalEvaluationCycleTech2CardModel` -> IP_Web.Domain.Evaluation/ServiceLayer/ToruCard/InstitutionalEvaluationCycleTech2CardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IInstitutionalEvaluationCycleTech2` implementation：`IP_Web.Domain.Evaluation/OpenData/InstitutionalEvaluationCycleTech2.cs`
    - repository base：`RepositoryBase<OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Evaluation/ServiceLayer/ViewModel/InstitutionalEvaluationCycleTech2ViewModel.cs
- `InstitutionalEvaluationCycleTech2DefinitionCollection`：IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycleTech2DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/evaluation/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
