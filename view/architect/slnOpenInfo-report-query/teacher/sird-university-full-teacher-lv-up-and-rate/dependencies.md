# SirdUniversityFullTeacherLvUpAndRateController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityFullTeacherLvUpAndRateController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityFullTeacherLvUpAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityFullTeacherLvUpAndRateService.cs

## Service Implementation Paths

- `SirdUniversityFullTeacherLvUpAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityFullTeacherLvUpAndRateService.cs

## Fourth Layer Chain

### `ISirdUniversityFullTeacherLvUpAndRateService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityFullTeacherLvUpAndRateService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW.cs
- constructor deps：ISirdUniversityFullTeacherLvUpAndRate, IReportDisplayFormService, SirdUniversityFullTeacherLvUpAndRateDefinitionCollection
- open data interfaces：ISirdUniversityFullTeacherLvUpAndRate
  - `ISirdUniversityFullTeacherLvUpAndRate` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityFullTeacherLvUpAndRate.cs
- parameter requests：SirdUniversityFullTeacherLvUpAndRateParameterRequest
  - `SirdUniversityFullTeacherLvUpAndRateParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityFullTeacherLvUpAndRateParameterRequest.cs
- card models：SirdUniversityFullTeacherLvUpAndRateCardModel
  - `SirdUniversityFullTeacherLvUpAndRateCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityFullTeacherLvUpAndRateCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityFullTeacherLvUpAndRate` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityFullTeacherLvUpAndRate.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityFullTeacherLvUpAndRateViewModel.cs
- `SirdUniversityFullTeacherLvUpAndRateDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityFullTeacherLvUpAndRateDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
