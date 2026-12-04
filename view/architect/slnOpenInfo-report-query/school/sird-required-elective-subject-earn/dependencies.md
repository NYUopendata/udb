# SirdRequiredElectiveSubjectEarnController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdRequiredElectiveSubjectEarnController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdRequiredElectiveSubjectEarnService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdRequiredElectiveSubjectEarnService.cs

## Service Implementation Paths

- `SirdRequiredElectiveSubjectEarnService` -> IP_Web.Domain.School/ServiceLayer/SirdRequiredElectiveSubjectEarnService.cs

## Fourth Layer Chain

### `ISirdRequiredElectiveSubjectEarnService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdRequiredElectiveSubjectEarnService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW.cs
- constructor deps：ISirdRequiredElectiveSubjectEarn, IReportDisplayFormService, SirdRequiredElectiveSubjectEarnDefinitionCollection
- open data interfaces：ISirdRequiredElectiveSubjectEarn
  - `ISirdRequiredElectiveSubjectEarn` -> IP_Web.Domain.School/OpenData/Interface/ISirdRequiredElectiveSubjectEarn.cs
- parameter requests：SirdRequiredElectiveSubjectEarnParameterRequest
  - `SirdRequiredElectiveSubjectEarnParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdRequiredElectiveSubjectEarnParameterRequest.cs
- card models：SirdRequiredElectiveSubjectEarnCardModel
  - `SirdRequiredElectiveSubjectEarnCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdRequiredElectiveSubjectEarnCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdRequiredElectiveSubjectEarn` implementation：`IP_Web.Domain.School/OpenData/SirdRequiredElectiveSubjectEarn.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdRequiredElectiveSubjectEarnViewModel.cs
- `SirdRequiredElectiveSubjectEarnDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdRequiredElectiveSubjectEarnDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
