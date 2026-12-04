# SirdUniversityOutsideTeacherAndRate_NewController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityOutsideTeacherAndRate_NewController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityOutsideTeacherAndRate_NewService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityOutsideTeacherAndRate_NewService.cs

## Service Implementation Paths

- `SirdUniversityOutsideTeacherAndRate_NewService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityOutsideTeacherAndRate_NewService.cs

## Fourth Layer Chain

### `ISirdUniversityOutsideTeacherAndRate_NewService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityOutsideTeacherAndRate_NewService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW.cs
- constructor deps：ISirdUniversityOutsideTeacherAndRate_New, IReportDisplayFormService, SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection
- open data interfaces：ISirdUniversityOutsideTeacherAndRate_New
  - `ISirdUniversityOutsideTeacherAndRate_New` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityOutsideTeacherAndRate_New.cs
- parameter requests：SirdUniversityOutsideTeacherAndRate_NewParameterRequest
  - `SirdUniversityOutsideTeacherAndRate_NewParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityOutsideTeacherAndRate_NewParameterRequest.cs
- card models：SirdUniversityOutsideTeacherAndRate_NewCardModel
  - `SirdUniversityOutsideTeacherAndRate_NewCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityOutsideTeacherAndRate_NewCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityOutsideTeacherAndRate_New` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityOutsideTeacherAndRate_New.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityOutsideTeacherAndRate_NewViewModel.cs
- `SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
