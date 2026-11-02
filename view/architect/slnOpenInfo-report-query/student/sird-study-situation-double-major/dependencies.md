# SirdStudySituationDoubleMajorController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdStudySituationDoubleMajorController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdStudySituationDoubleMajorService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudySituationDoubleMajorService.cs

## Service Implementation Paths

- `SirdStudySituationDoubleMajorService` -> IP_Web.Domain.Student/ServiceLayer/SirdStudySituationDoubleMajorService.cs

## Fourth Layer Chain

### `ISirdStudySituationDoubleMajorService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdStudySituationDoubleMajorService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW.cs
- constructor deps：ISirdStudySituationDoubleMajor, IReportDisplayFormService, SirdStudySituationDoubleMajorDefinitionCollection
- open data interfaces：ISirdStudySituationDoubleMajor
  - `ISirdStudySituationDoubleMajor` -> IP_Web.Domain.Student/OpenData/Interface/ISirdStudySituationDoubleMajor.cs
- parameter requests：SirdStudySituationDoubleMajorParameterRequest
  - `SirdStudySituationDoubleMajorParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdStudySituationDoubleMajorParameterRequest.cs
- card models：SirdStudySituationDoubleMajorCardModel
  - `SirdStudySituationDoubleMajorCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdStudySituationDoubleMajorCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdStudySituationDoubleMajor` implementation：`IP_Web.Domain.Student/OpenData/SirdStudySituationDoubleMajor.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdStudySituationDoubleMajorViewModel.cs
- `SirdStudySituationDoubleMajorDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdStudySituationDoubleMajorDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
