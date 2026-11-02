# SirdUniversityPartTimeTeacherEmploymentSituationController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityPartTimeTeacherEmploymentSituationController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityPartTimeTeacherEmploymentSituationService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityPartTimeTeacherEmploymentSituationService.cs

## Service Implementation Paths

- `SirdUniversityPartTimeTeacherEmploymentSituationService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityPartTimeTeacherEmploymentSituationService.cs

## Fourth Layer Chain

### `ISirdUniversityPartTimeTeacherEmploymentSituationService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityPartTimeTeacherEmploymentSituationService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW.cs
- constructor deps：ISirdUniversityPartTimeTeacherEmploymentSituation, IReportDisplayFormService, SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection
- open data interfaces：ISirdUniversityPartTimeTeacherEmploymentSituation
  - `ISirdUniversityPartTimeTeacherEmploymentSituation` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityPartTimeTeacherEmploymentSituation.cs
- parameter requests：SirdUniversityPartTimeTeacherEmploymentSituationParameterRequest
  - `SirdUniversityPartTimeTeacherEmploymentSituationParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityPartTimeTeacherEmploymentSituationParameterRequest.cs
- card models：SirdUniversityPartTimeTeacherEmploymentSituationCardModel
  - `SirdUniversityPartTimeTeacherEmploymentSituationCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityPartTimeTeacherEmploymentSituationCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityPartTimeTeacherEmploymentSituation` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityPartTimeTeacherEmploymentSituation.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityPartTimeTeacherEmploymentSituationViewModel.cs
- `SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
