# SirdIntellectualPropertyUseController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdIntellectualPropertyUseController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdIntellectualPropertyUseService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIntellectualPropertyUseService.cs

## Service Implementation Paths

- `SirdIntellectualPropertyUseService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIntellectualPropertyUseService.cs

## Fourth Layer Chain

### `ISirdIntellectualPropertyUseService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIntellectualPropertyUseService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW.cs
- constructor deps：ISirdIntellectualPropertyUse, IReportDisplayFormService, SirdIntellectualPropertyUseDefinitionCollection
- open data interfaces：ISirdIntellectualPropertyUse
  - `ISirdIntellectualPropertyUse` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdIntellectualPropertyUse.cs
- parameter requests：SirdIntellectualPropertyUseParameterRequest
  - `SirdIntellectualPropertyUseParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdIntellectualPropertyUseParameterRequest.cs
- card models：SirdIntellectualPropertyUseCardModel
  - `SirdIntellectualPropertyUseCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdIntellectualPropertyUseCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdIntellectualPropertyUse` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdIntellectualPropertyUse.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdIntellectualPropertyUseViewModel.cs
- `SirdIntellectualPropertyUseDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIntellectualPropertyUseDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
