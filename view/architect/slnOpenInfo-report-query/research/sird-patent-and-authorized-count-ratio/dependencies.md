# SirdPatentAndAuthorizedCountRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdPatentAndAuthorizedCountRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdPatentAndAuthorizedCountRatioService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdPatentAndAuthorizedCountRatioService.cs

## Service Implementation Paths

- `SirdPatentAndAuthorizedCountRatioService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdPatentAndAuthorizedCountRatioService.cs

## Fourth Layer Chain

### `ISirdPatentAndAuthorizedCountRatioService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdPatentAndAuthorizedCountRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW.cs
- constructor deps：ISirdPatentAndAuthorizedCountRatio, IReportDisplayFormService, SirdPatentAndAuthorizedCountRatioDefinitionCollection
- open data interfaces：ISirdPatentAndAuthorizedCountRatio
  - `ISirdPatentAndAuthorizedCountRatio` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdPatentAndAuthorizedCountRatio.cs
- parameter requests：SirdPatentAndAuthorizedCountRatioParameterRequest
  - `SirdPatentAndAuthorizedCountRatioParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdPatentAndAuthorizedCountRatioParameterRequest.cs
- card models：SirdPatentAndAuthorizedCountRatioCardModel
  - `SirdPatentAndAuthorizedCountRatioCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdPatentAndAuthorizedCountRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdPatentAndAuthorizedCountRatio` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdPatentAndAuthorizedCountRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdPatentAndAuthorizedCountRatioViewModel.cs
- `SirdPatentAndAuthorizedCountRatioDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdPatentAndAuthorizedCountRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
