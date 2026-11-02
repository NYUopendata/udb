# StatForeignGraduateStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatForeignGraduateStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatForeignGraduateStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatForeignGraduateStudentService.cs

## Service Implementation Paths

- `StatForeignGraduateStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatForeignGraduateStudentService.cs

## Fourth Layer Chain

### `IStatForeignGraduateStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatForeignGraduateStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatForeignGraduateStudent, IReportDisplayFormService, StatForeignGraduateStudentDefinitionCollection
- open data interfaces：IStatForeignGraduateStudent
  - `IStatForeignGraduateStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatForeignGraduateStudent.cs
- parameter requests：StatForeignGraduateStudentParameterRequest
  - `StatForeignGraduateStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatForeignGraduateStudentParameterRequest.cs
- card models：StatForeignGraduateStudentCardModel
  - `StatForeignGraduateStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatForeignGraduateStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatForeignGraduateStudent` implementation：`IP_Web.Domain.Student/OpenData/StatForeignGraduateStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatForeignGraduateStudentViewModel.cs
- `StatForeignGraduateStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatForeignGraduateStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
