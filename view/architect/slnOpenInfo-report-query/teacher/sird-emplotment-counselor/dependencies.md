# SirdEmplotmentCounselorController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdEmplotmentCounselorController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdEmplotmentCounselorService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdEmplotmentCounselorService.cs

## Service Implementation Paths

- `SirdEmplotmentCounselorService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdEmplotmentCounselorService.cs

## Fourth Layer Chain

### `ISirdEmplotmentCounselorService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdEmplotmentCounselorService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW.cs
- constructor deps：ISirdEmplotmentCounselor, IReportDisplayFormService, SirdEmplotmentCounselorDefinitionCollection
- open data interfaces：ISirdEmplotmentCounselor
  - `ISirdEmplotmentCounselor` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdEmplotmentCounselor.cs
- parameter requests：SirdEmplotmentCounselorParameterRequest
  - `SirdEmplotmentCounselorParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdEmplotmentCounselorParameterRequest.cs
- card models：SirdEmplotmentCounselorCardModel
  - `SirdEmplotmentCounselorCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdEmplotmentCounselorCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdEmplotmentCounselor` implementation：`IP_Web.Domain.Teacher/OpenData/SirdEmplotmentCounselor.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdEmplotmentCounselorViewModel.cs
- `SirdEmplotmentCounselorDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdEmplotmentCounselorDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
