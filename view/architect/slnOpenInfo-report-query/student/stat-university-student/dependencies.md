# StatUniversityStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatUniversityStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatUniversityStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityStudentService.cs

## Service Implementation Paths

- `StatUniversityStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatUniversityStudentService.cs

## Fourth Layer Chain

### `IStatUniversityStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatUniversityStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatUniversityStudent, IReportDisplayFormService, StatUniversityStudentDefinitionCollection
- open data interfaces：IStatUniversityStudent
  - `IStatUniversityStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatUniversityStudent.cs
- parameter requests：StatUniversityStudentParameterRequest
  - `StatUniversityStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatUniversityStudentParameterRequest.cs
- card models：StatStudentCardModel
  - `StatStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityStudent` implementation：`IP_Web.Domain.Student/OpenData/StatUniversityStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversityStudentViewModel.cs
- `StatUniversityStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
