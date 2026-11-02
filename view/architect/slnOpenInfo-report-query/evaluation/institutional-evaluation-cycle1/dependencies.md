# InstitutionalEvaluationCycle1Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Evaluation/InstitutionalEvaluationCycle1Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Evaluation/IP_Web.Domain.Evaluation.csproj`

## Service Interface Paths

- `IInstitutionalEvaluationCycle1Service` -> IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycle1Service.cs

## Service Implementation Paths

- `InstitutionalEvaluationCycle1Service` -> IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycle1Service.cs

## Fourth Layer Chain

### `IInstitutionalEvaluationCycle1Service`

- service file：`IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycle1Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW.cs
- constructor deps：IInstitutionalEvaluationCycle1, IReportDisplayFormService, InstitutionalEvaluationCycle1DefinitionCollection
- open data interfaces：IInstitutionalEvaluationCycle1
  - `IInstitutionalEvaluationCycle1` -> IP_Web.Domain.Evaluation/OpenData/Interface/IInstitutionalEvaluationCycle1.cs
- parameter requests：InstitutionalEvaluationCycle1ParameterRequest
  - `InstitutionalEvaluationCycle1ParameterRequest` -> IP_Web.Domain.Evaluation/ServiceLayer/PageParameter/InstitutionalEvaluationCycle1ParameterRequest.cs
- card models：InstitutionalEvaluationCycle1CardModel
  - `InstitutionalEvaluationCycle1CardModel` -> IP_Web.Domain.Evaluation/ServiceLayer/ToruCard/InstitutionalEvaluationCycle1CardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IInstitutionalEvaluationCycle1` implementation：`IP_Web.Domain.Evaluation/OpenData/InstitutionalEvaluationCycle1.cs`
    - repository base：`RepositoryBase<OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Evaluation/ServiceLayer/ViewModel/InstitutionalEvaluationCycle1ViewModel.cs
- `InstitutionalEvaluationCycle1DefinitionCollection`：IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycle1DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/evaluation/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
