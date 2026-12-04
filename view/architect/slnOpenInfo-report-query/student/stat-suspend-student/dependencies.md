# StatSuspendStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatSuspendStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatSuspendStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatSuspendStudentService.cs

## Service Implementation Paths

- `StatSuspendStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatSuspendStudentService.cs

## Fourth Layer Chain

### `IStatSuspendStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatSuspendStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatSuspendStudent, IReportDisplayFormService, StatSuspendStudentDefinitionCollection
- open data interfaces：IStatSuspendStudent
  - `IStatSuspendStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatSuspendStudent.cs
- parameter requests：StatSuspendStudentParameterRequest
  - `StatSuspendStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatSuspendStudentParameterRequest.cs
- card models：StatSuspendStudentCardModel
  - `StatSuspendStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatSuspendStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatSuspendStudent` implementation：`IP_Web.Domain.Student/OpenData/StatSuspendStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatSuspendStudentViewModel.cs
- `StatSuspendStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatSuspendStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
