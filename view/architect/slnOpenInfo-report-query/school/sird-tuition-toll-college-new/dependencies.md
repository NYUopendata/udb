# SirdTuitionTollCollege_NewController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdTuitionTollCollege_NewController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdTuitionTollCollege_NewService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdTuitionTollCollege_NewService.cs

## Service Implementation Paths

- `SirdTuitionTollCollege_NewService` -> IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollege_NewService.cs

## Fourth Layer Chain

### `ISirdTuitionTollCollege_NewService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollege_NewService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.cs
- constructor deps：ISirdTuitionTollCollege_New, IReportDisplayFormService, SirdTuitionTollCollege_NewDefinitionCollection
- open data interfaces：ISirdTuitionTollCollege_New
  - `ISirdTuitionTollCollege_New` -> IP_Web.Domain.School/OpenData/Interface/ISirdTuitionTollCollege_New.cs
- parameter requests：SirdTuitionTollCollege_NewParameterRequest
  - `SirdTuitionTollCollege_NewParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdTuitionTollCollege_NewParameterRequest.cs
- card models：SirdTuitionTollCollege_NewCardModel
  - `SirdTuitionTollCollege_NewCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdTuitionTollCollege_NewCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdTuitionTollCollege_New` implementation：`IP_Web.Domain.School/OpenData/SirdTuitionTollCollege_New.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdTuitionTollCollege_NewViewModel.cs
- `SirdTuitionTollCollege_NewDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdTuitionTollCollege_NewDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
