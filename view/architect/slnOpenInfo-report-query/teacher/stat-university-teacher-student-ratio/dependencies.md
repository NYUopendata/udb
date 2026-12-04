# StatUniversityTeacherStudentRatioController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/StatUniversityTeacherStudentRatioController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IStatUniversityTeacherStudentRatioService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityTeacherStudentRatioService.cs

## Service Implementation Paths

- `StatUniversityTeacherStudentRatioService` -> IP_Web.Domain.Teacher/ServiceLayer/StatUniversityTeacherStudentRatioService.cs

## Fourth Layer Chain

### `IStatUniversityTeacherStudentRatioService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/StatUniversityTeacherStudentRatioService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW.cs
- constructor deps：IStatUniversityTeacherStudentRatio, IReportDisplayFormService, StatUniversityTeacherStudentRatioDefinitionCollection
- open data interfaces：IStatUniversityTeacherStudentRatio
  - `IStatUniversityTeacherStudentRatio` -> IP_Web.Domain.Teacher/OpenData/Interface/IStatUniversityTeacherStudentRatio.cs
- parameter requests：StatUniversityTeacherStudentRatioParameterRequest
  - `StatUniversityTeacherStudentRatioParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/StatUniversityTeacherStudentRatioParameterRequest.cs
- card models：StatUniversityTeacherStudentRatioCardModel
  - `StatUniversityTeacherStudentRatioCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/StatUniversityTeacherStudentRatioCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityTeacherStudentRatio` implementation：`IP_Web.Domain.Teacher/OpenData/StatUniversityTeacherStudentRatio.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/StatUniversityTeacherStudentRatioViewModel.cs
- `StatUniversityTeacherStudentRatioDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityTeacherStudentRatioDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
