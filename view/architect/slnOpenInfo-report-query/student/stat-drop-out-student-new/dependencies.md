# StatDropOutStudent_NewController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatDropOutStudent_NewController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatDropOutStudent_NewService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatDropOutStudent_NewService.cs

## Service Implementation Paths

- `StatDropOutStudent_NewService` -> IP_Web.Domain.Student/ServiceLayer/StatDropOutStudent_NewService.cs

## Fourth Layer Chain

### `IStatDropOutStudent_NewService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatDropOutStudent_NewService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatDropOutStudent_New, IReportDisplayFormService, StatDropOutStudent_NewDefinitionCollection
- open data interfaces：IStatDropOutStudent_New
  - `IStatDropOutStudent_New` -> IP_Web.Domain.Student/OpenData/Interface/IStatDropOutStudent_New.cs
- parameter requests：StatDropOutStudent_NewParameterRequest
  - `StatDropOutStudent_NewParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatDropOutStudent_NewParameterRequest.cs
- card models：StatDropOutStudent_NewCardModel
  - `StatDropOutStudent_NewCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatDropOutStudent_NewCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatDropOutStudent_New` implementation：`IP_Web.Domain.Student/OpenData/StatDropOutStudent_New.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatDropOutStudent_NewViewModel.cs
- `StatDropOutStudent_NewDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatDropOutStudent_NewDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
