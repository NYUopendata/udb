# SirdIndustryCooperativeResearchProjectController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdIndustryCooperativeResearchProjectController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdIndustryCooperativeResearchProjectService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIndustryCooperativeResearchProjectService.cs
- `IUniversityMtlService` -> IP_Web.Service.System/Interface/IUniversityMtlService.cs

## Service Implementation Paths

- `SirdIndustryCooperativeResearchProjectService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectService.cs
- `UniversityMtlService` -> IP_Web.Service.System/UniversityMtlService.cs

## Fourth Layer Chain

### `ISirdIndustryCooperativeResearchProjectService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW.cs
- constructor deps：ISirdIndustryCooperativeResearchProject, IReportDisplayFormService, SirdIndustryCooperativeResearchProjectDefinitionCollection
- open data interfaces：ISirdIndustryCooperativeResearchProject
  - `ISirdIndustryCooperativeResearchProject` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdIndustryCooperativeResearchProject.cs
- parameter requests：SirdIndustryCooperativeResearchProjectParameterRequest
  - `SirdIndustryCooperativeResearchProjectParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdIndustryCooperativeResearchProjectParameterRequest.cs
- card models：SirdIndustryCooperativeResearchProjectCardModel
  - `SirdIndustryCooperativeResearchProjectCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdIndustryCooperativeResearchProjectCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdIndustryCooperativeResearchProject` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdIndustryCooperativeResearchProject.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW.cs

### `IUniversityMtlService`

- service file：`IP_Web.Service.System/UniversityMtlService.cs`
- base class：`ServiceBase`
- base entity：`SBRD_UNIVERSITY_MTL, UniversityMtl, SBRD_UNIVERSITY_MTL_LOG`
- base entity paths：未解析
- constructor deps：UniversityMtlLog
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdIndustryCooperativeResearchProjectViewModel.cs
- `SirdIndustryCooperativeResearchProjectDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIndustryCooperativeResearchProjectDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
