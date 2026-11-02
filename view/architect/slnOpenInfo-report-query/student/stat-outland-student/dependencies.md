# StatOutlandStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatOutlandStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatOutlandStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatOutlandStudentService.cs

## Service Implementation Paths

- `StatOutlandStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatOutlandStudentService.cs

## Fourth Layer Chain

### `IStatOutlandStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatOutlandStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatOutlandStudent, IReportDisplayFormService, StatOutlandStudentDefinitionCollection
- open data interfaces：IStatOutlandStudent
  - `IStatOutlandStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatOutlandStudent.cs
- parameter requests：StatOutlandStudentParameterRequest
  - `StatOutlandStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatOutlandStudentParameterRequest.cs
- card models：StatOutlandStudentCardModel
  - `StatOutlandStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatOutlandStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatOutlandStudent` implementation：`IP_Web.Domain.Student/OpenData/StatOutlandStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatOutlandStudentViewModel.cs
- `StatOutlandStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatOutlandStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
