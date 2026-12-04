# SirdSpinOutAndCooperativeEmployeesController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdSpinOutAndCooperativeEmployeesController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdSpinOutAndCooperativeEmployeesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdSpinOutAndCooperativeEmployeesService.cs

## Service Implementation Paths

- `SirdSpinOutAndCooperativeEmployeesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdSpinOutAndCooperativeEmployeesService.cs

## Fourth Layer Chain

### `ISirdSpinOutAndCooperativeEmployeesService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdSpinOutAndCooperativeEmployeesService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW.cs
- constructor deps：ISirdSpinOutAndCooperativeEmployees, IReportDisplayFormService, SirdSpinOutAndCooperativeEmployeesDefinitionCollection
- open data interfaces：ISirdSpinOutAndCooperativeEmployees
  - `ISirdSpinOutAndCooperativeEmployees` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdSpinOutAndCooperativeEmployees.cs
- parameter requests：SirdSpinOutAndCooperativeEmployeesParameterRequest
  - `SirdSpinOutAndCooperativeEmployeesParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdSpinOutAndCooperativeEmployeesParameterRequest.cs
- card models：SirdSpinOutAndCooperativeEmployeesCardModel
  - `SirdSpinOutAndCooperativeEmployeesCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdSpinOutAndCooperativeEmployeesCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdSpinOutAndCooperativeEmployees` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdSpinOutAndCooperativeEmployees.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdSpinOutAndCooperativeEmployeesViewModel.cs
- `SirdSpinOutAndCooperativeEmployeesDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdSpinOutAndCooperativeEmployeesDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
