# SirdDerivativesController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdDerivativesController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdDerivativesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdDerivativesService.cs

## Service Implementation Paths

- `SirdDerivativesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdDerivativesService.cs

## Fourth Layer Chain

### `ISirdDerivativesService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdDerivativesService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW.cs
- constructor deps：ISirdDerivatives, IReportDisplayFormService, SirdDerivativesDefinitionCollection
- open data interfaces：ISirdDerivatives
  - `ISirdDerivatives` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdDerivatives.cs
- parameter requests：SirdDerivativesParameterRequest
  - `SirdDerivativesParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdDerivativesParameterRequest.cs
- card models：SirdDerivativesCardModel
  - `SirdDerivativesCardModel` -> 未解析
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdDerivatives` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdDerivatives.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdDerivativesViewModel.cs
- `SirdDerivativesDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdDerivativesDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
