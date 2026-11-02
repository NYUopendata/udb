# SirdIndustryCooperativeResearchProjectRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdIndustryCooperativeResearchProjectRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdIndustryCooperativeResearchProjectRatioService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIndustryCooperativeResearchProjectRatioService.cs

## Service Implementation Paths

- `SirdIndustryCooperativeResearchProjectRatioService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectRatioService.cs

## Fourth Layer Chain

### `ISirdIndustryCooperativeResearchProjectRatioService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW.cs
- constructor deps：ISirdIndustryCooperativeResearchProjectRatio, IReportDisplayFormService, SirdIndustryCooperativeResearchProjectRatioDefinitionCollection
- open data interfaces：ISirdIndustryCooperativeResearchProjectRatio
  - `ISirdIndustryCooperativeResearchProjectRatio` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdIndustryCooperativeResearchProjectRatio.cs
- parameter requests：SirdIndustryCooperativeResearchProjectRatioParameterRequest
  - `SirdIndustryCooperativeResearchProjectRatioParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdIndustryCooperativeResearchProjectRatioParameterRequest.cs
- card models：SirdIndustryCooperativeResearchProjectRatioCardModel
  - `SirdIndustryCooperativeResearchProjectRatioCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdIndustryCooperativeResearchProjectRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdIndustryCooperativeResearchProjectRatio` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdIndustryCooperativeResearchProjectRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdIndustryCooperativeResearchProjectRatioViewModel.cs
- `SirdIndustryCooperativeResearchProjectRatioDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIndustryCooperativeResearchProjectRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
