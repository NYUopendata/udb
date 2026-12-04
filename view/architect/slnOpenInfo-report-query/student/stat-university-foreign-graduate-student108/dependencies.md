# StatUniversityForeignGraduateStudent108Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatUniversityForeignGraduateStudent108Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatUniversityForeignGraduateStudent108Service` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityForeignGraduateStudent108Service.cs

## Service Implementation Paths

- `StatUniversityForeignGraduateStudent108Service` -> IP_Web.Domain.Student/ServiceLayer/StatUniversityForeignGraduateStudent108Service.cs

## Fourth Layer Chain

### `IStatUniversityForeignGraduateStudent108Service`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatUniversityForeignGraduateStudent108Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatUniversityForeignGraduateStudent108, IReportDisplayFormService, StatUniversityForeignGraduateStudent108DefinitionCollection
- open data interfaces：IStatUniversityForeignGraduateStudent108
  - `IStatUniversityForeignGraduateStudent108` -> 未解析
- parameter requests：StatUniversityForeignGraduateStudentParameterRequest
  - `StatUniversityForeignGraduateStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatUniversityForeignGraduateStudentParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityForeignGraduateStudent108` implementation：`IP_Web.Domain.Student/OpenData/StatUniversityForeignGraduateStudent108.cs`
    - repository base：`RepositoryBase<OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`未解析`
    - interface entity paths：未解析

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversityForeignGraduateStudentViewModel.cs
- `StatUniversityForeignGraduateStudent108DefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityForeignGraduateStudent108DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
