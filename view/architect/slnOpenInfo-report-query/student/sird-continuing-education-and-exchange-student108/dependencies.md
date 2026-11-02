# SirdContinuingEducationAndExchangeStudent108Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdContinuingEducationAndExchangeStudent108Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdContinuingEducationAndExchangeStudent108Service` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdContinuingEducationAndExchangeStudent108Service.cs

## Service Implementation Paths

- `SirdContinuingEducationAndExchangeStudent108Service` -> IP_Web.Domain.Student/ServiceLayer/SirdContinuingEducationAndExchangeStudent108Service.cs

## Fourth Layer Chain

### `ISirdContinuingEducationAndExchangeStudent108Service`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdContinuingEducationAndExchangeStudent108Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW.cs
- constructor deps：ISirdContinuingEducationAndExchangeStudent108, IReportDisplayFormService, SirdContinuingEducationAndExchangeStudent108DefinitionCollection
- open data interfaces：ISirdContinuingEducationAndExchangeStudent108
  - `ISirdContinuingEducationAndExchangeStudent108` -> IP_Web.Domain.Student/OpenData/Interface/ISirdContinuingEducationAndExchangeStudent108.cs
- parameter requests：SirdContinuingEducationAndExchangeStudentParameterRequest
  - `SirdContinuingEducationAndExchangeStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdContinuingEducationAndExchangeStudentParameterRequest.cs
- card models：SirdContinuingEducationAndExchangeStudentCardModel
  - `SirdContinuingEducationAndExchangeStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdContinuingEducationAndExchangeStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdContinuingEducationAndExchangeStudent108` implementation：`IP_Web.Domain.Student/OpenData/SirdContinuingEducationAndExchangeStudent108.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdContinuingEducationAndExchangeStudentViewModel.cs
- `SirdContinuingEducationAndExchangeStudent108DefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdContinuingEducationAndExchangeStudent108DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
