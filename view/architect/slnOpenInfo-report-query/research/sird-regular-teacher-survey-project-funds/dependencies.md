# SirdRegularTeacherSurveyProjectFundsController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdRegularTeacherSurveyProjectFundsController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdRegularTeacherSurveyProjectFundsService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdRegularTeacherSurveyProjectFundsService.cs

## Service Implementation Paths

- `SirdRegularTeacherSurveyProjectFundsService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdRegularTeacherSurveyProjectFundsService.cs

## Fourth Layer Chain

### `ISirdRegularTeacherSurveyProjectFundsService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdRegularTeacherSurveyProjectFundsService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW.cs
- constructor deps：ISirdRegularTeacherSurveyProjectFunds, IReportDisplayFormService, SirdRegularTeacherSurveyProjectFundsDefinitionCollection
- open data interfaces：ISirdRegularTeacherSurveyProjectFunds
  - `ISirdRegularTeacherSurveyProjectFunds` -> Service/Research/IP_Web.Domain.Research/OpenData/Interface/ISirdRegularTeacherSurveyProjectFunds.cs
- parameter requests：SirdRegularTeacherSurveyProjectFundsParameterRequest
  - `SirdRegularTeacherSurveyProjectFundsParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdRegularTeacherSurveyProjectFundsParameterRequest.cs
- card models：SirdRegularTeacherSurveyProjectFundsCardModel
  - `SirdRegularTeacherSurveyProjectFundsCardModel` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/ToruCard/SirdRegularTeacherSurveyProjectFundsCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdRegularTeacherSurveyProjectFunds` implementation：`Service/Research/IP_Web.Domain.Research/OpenData/SirdRegularTeacherSurveyProjectFunds.cs`
    - repository base：`RepositoryBase<OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdRegularTeacherSurveyProjectFundsViewModel.cs
- `SirdRegularTeacherSurveyProjectFundsDefinitionCollection`：Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdRegularTeacherSurveyProjectFundsDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
