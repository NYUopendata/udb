# SirdTuitionTollCollegeController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdTuitionTollCollegeController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdTuitionTollCollegeService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdTuitionTollCollegeService.cs

## Service Implementation Paths

- `SirdTuitionTollCollegeService` -> IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollegeService.cs

## Fourth Layer Chain

### `ISirdTuitionTollCollegeService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollegeService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.cs
- constructor deps：ISirdTuitionTollCollege, IReportDisplayFormService, SirdTuitionTollCollegeDefinitionCollection
- open data interfaces：ISirdTuitionTollCollege
  - `ISirdTuitionTollCollege` -> IP_Web.Domain.School/OpenData/Interface/ISirdTuitionTollCollege.cs
- parameter requests：SirdTuitionTollCollegeParameterRequest
  - `SirdTuitionTollCollegeParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdTuitionTollCollegeParameterRequest.cs
- card models：SirdTuitionTollCollegeCardModel
  - `SirdTuitionTollCollegeCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdTuitionTollCollegeCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdTuitionTollCollege` implementation：`IP_Web.Domain.School/OpenData/SirdTuitionTollCollege.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdTuitionTollCollegeViewModel.cs
- `SirdTuitionTollCollegeDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdTuitionTollCollegeDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
