# StatStudentOverseasHKController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatStudentOverseasHKController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatStudentOverseasHKService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatStudentOverseasHKService.cs

## Service Implementation Paths

- `StatStudentOverseasHKService` -> IP_Web.Domain.Student/ServiceLayer/StatStudentOverseasHKService.cs

## Fourth Layer Chain

### `IStatStudentOverseasHKService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatStudentOverseasHKService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatStudentOverseasHK, IReportDisplayFormService, StatStudentOverseasHKDefinitionCollection
- open data interfaces：IStatStudentOverseasHK
  - `IStatStudentOverseasHK` -> IP_Web.Domain.Student/OpenData/Interface/IStatStudentOverseasHK.cs
- parameter requests：StatStudentOverseasHKParameterRequest
  - `StatStudentOverseasHKParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatStudentOverseasHKParameterRequest.cs
- card models：StatStudentOverseasHKCardModel
  - `StatStudentOverseasHKCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatStudentOverseasHKCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatStudentOverseasHK` implementation：`IP_Web.Domain.Student/OpenData/StatStudentOverseasHK.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatStudentOverseasHKViewModel.cs
- `StatStudentOverseasHKDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatStudentOverseasHKDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
