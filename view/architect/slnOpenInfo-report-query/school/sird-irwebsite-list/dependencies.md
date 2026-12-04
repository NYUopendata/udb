# SirdIRWebsiteListController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdIRWebsiteListController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdIRWebsiteListService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdIRWebsiteListService.cs

## Service Implementation Paths

- `SirdIRWebsiteListService` -> IP_Web.Domain.School/ServiceLayer/SirdIRWebsiteListService.cs

## Fourth Layer Chain

### `ISirdIRWebsiteListService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdIRWebsiteListService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW.cs
- constructor deps：ISirdIRWebsiteList, IReportDisplayFormService, SirdIRWebsiteListDefinitionCollection
- open data interfaces：ISirdIRWebsiteList
  - `ISirdIRWebsiteList` -> IP_Web.Domain.School/OpenData/Interface/ISirdIRWebsiteList.cs
- parameter requests：SirdIRWebsiteListParameterRequest
  - `SirdIRWebsiteListParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdIRWebsiteListParameterRequest.cs
- card models：SirdIRWebsiteListCardModel
  - `SirdIRWebsiteListCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdIRWebsiteListCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdIRWebsiteList` implementation：`IP_Web.Domain.School/OpenData/SirdIRWebsiteList.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdIRWebsiteListViewModel.cs
- `SirdIRWebsiteListDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdIRWebsiteListDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
