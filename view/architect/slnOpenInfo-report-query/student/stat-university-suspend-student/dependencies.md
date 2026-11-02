# StatUniversitySuspendStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatUniversitySuspendStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatUniversitySuspendStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversitySuspendStudentService.cs

## Service Implementation Paths

- `StatUniversitySuspendStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatUniversitySuspendStudentService.cs

## Fourth Layer Chain

### `IStatUniversitySuspendStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatUniversitySuspendStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatUniversitySuspendStudent, IReportDisplayFormService, StatUniversitySuspendStudentDefinitionCollection
- open data interfaces：IStatUniversitySuspendStudent
  - `IStatUniversitySuspendStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatUniversitySuspendStudent.cs
- parameter requests：StatUniversitySuspendStudentParameterRequest
  - `StatUniversitySuspendStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatUniversitySuspendStudentParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversitySuspendStudent` implementation：`IP_Web.Domain.Student/OpenData/StatUniversitySuspendStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversitySuspendStudentViewModel.cs
- `StatUniversitySuspendStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversitySuspendStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
